// דף הזמנת שמן זית: טוען ערים, בודק את הטופס, שולח הזמנה ומציג אישור.

const MIN_TINS = 1;
const MAX_TINS = 10;
const LITERS_PER_TIN = 2;

const form = document.getElementById("order-form");
const citySelect = document.getElementById("cityId");
const formError = document.getElementById("form-error");
const submitButton = document.getElementById("submit");
const orderScreen = document.getElementById("order-screen");
const confirmScreen = document.getElementById("confirm-screen");

let tins = MIN_TINS;
let citiesFailed = false; // האם טעינת הערים נכשלה

// ---------- ערים ----------

// מבקש מהשרת את הערים וממלא את הדרופדאון
async function loadCities() {
    try {
        const response = await fetch("/api/cities");
        if (!response.ok) {
            throw new Error("cities request failed");
        }

        const cities = await response.json();
        citySelect.replaceChildren(new Option("בחרו עיר", ""));
        for (const city of cities) {
            citySelect.add(new Option(city.cityName, city.cityId));
        }
    } catch {
        citiesFailed = true;
        citySelect.replaceChildren(new Option("לא הצלחנו לטעון את הערים", ""));
        showFormError("לא הצלחנו לטעון את רשימת הערים. רעננו את הדף ונסו שוב.");
    }
}

// ---------- כמות פחים ----------

function changeTins(newValue) {
    tins = Math.min(MAX_TINS, Math.max(MIN_TINS, newValue));
    document.getElementById("tinQuantity").textContent = tins;
    document.getElementById("liters").textContent = tins * LITERS_PER_TIN;
    document.getElementById("minus").disabled = tins === MIN_TINS;
    document.getElementById("plus").disabled = tins === MAX_TINS;
}

// ---------- קריאת הטופס ובדיקה ----------

// השמות כאן חייבים להיות זהים לשמות שהשרת מצפה להם
function readForm() {
    return {
        fullName: form.fullName.value.trim(),
        phone: form.phone.value.replace(/[\s-]/g, ""), // 050-123 4567 הופך ל-0501234567
        cityId: Number(citySelect.value),              // מספר, לא טקסט
        street: form.street.value.trim(),
        houseNumber: form.houseNumber.value.trim(),
        deliveryNotes: form.deliveryNotes.value.trim(),
        tinQuantity: tins
    };
}

// בדיקה ראשונה בדפדפן. השרת בודק הכול שוב.
function validate(order) {
    const errors = {};

    if (!order.fullName) errors.fullName = "יש להזין שם מלא";
    if (!/^05[0-9]{8}$/.test(order.phone)) errors.phone = "מספר הטלפון צריך להכיל 10 ספרות ולהתחיל ב-05";
    if (citiesFailed) {
        errors.cityId = "רשימת הערים לא נטענה. רעננו את הדף ונסו שוב.";
    } else if (!order.cityId) {
        errors.cityId = "יש לבחור עיר";
    }
    if (!order.street) errors.street = "יש להזין רחוב";
    if (!order.houseNumber) errors.houseNumber = "יש להזין מספר בית";

    return errors;
}

// ---------- הצגת שגיאות ----------

function setFieldError(field, message) {
    field.classList.toggle("invalid", Boolean(message));
    field.querySelector(".oil-error").textContent = message || "";

    const input = field.querySelector("input, select, textarea");
    if (input) {
        input.setAttribute("aria-invalid", String(Boolean(message)));
    }
}

// errors נראה כך: { phone: "הודעה", street: "הודעה" }
function showErrors(errors) {
    for (const field of form.querySelectorAll("[data-field]")) {
        setFieldError(field, errors[field.dataset.field]);
    }

    // שגיאה כללית מהשרת, שלא שייכת לשדה מסוים
    if (errors.general) {
        showFormError(errors.general);
    }

    // עוברים לשדה השגוי הראשון
    form.querySelector(".invalid input, .invalid select, .invalid textarea")?.focus();
}

function showFormError(message) {
    formError.textContent = message;
    formError.hidden = false;
}

// ---------- שליחה ----------

async function sendOrder(event) {
    event.preventDefault();
    formError.hidden = true;

    const order = readForm();
    const errors = validate(order);
    showErrors(errors);
    if (Object.keys(errors).length > 0) {
        return;
    }

    // נועלים את הכפתור, כדי שלחיצה כפולה לא תשלח שתי הזמנות
    submitButton.disabled = true;
    submitButton.textContent = "שולח...";

    try {
        const response = await fetch("/api/orders", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(order)
        });

        if (response.status === 201) {
            showConfirmation(await response.json());
        } else if (response.status === 400) {
            const body = await response.json();
            showErrors(body.errors);
        } else {
            throw new Error("order request failed");
        }
    } catch {
        showFormError("לא קיבלנו אישור מהשרת. בדקו את החיבור לאינטרנט ונסו שוב.");
    } finally {
        submitButton.disabled = false;
        submitButton.textContent = "שליחת הזמנה";
    }
}

// ---------- מסך האישור ----------

function showConfirmation(savedOrder) {
    const count = savedOrder.tinQuantity;
    const tinsText = count === 1 ? "פח אחד" : `${count} פחים`;

    document.getElementById("confirm-id").textContent = savedOrder.orderId;
    document.getElementById("confirm-tins").textContent = `${tinsText} (${count * LITERS_PER_TIN} ליטר)`;
    document.getElementById("confirm-address").textContent = savedOrder.address;

    orderScreen.hidden = true;
    confirmScreen.hidden = false;
    window.scrollTo(0, 0);
    document.getElementById("confirm-title").focus();
}

// הזמנה נוספת: הפרטים והכתובת נשארים, והכמות חוזרת ל-1
function startAnotherOrder() {
    changeTins(MIN_TINS);
    confirmScreen.hidden = true;
    orderScreen.hidden = false;
    form.fullName.focus();
}

// ---------- חיבור הכפתורים והפעלה ----------

document.getElementById("plus").addEventListener("click", () => changeTins(tins + 1));
document.getElementById("minus").addEventListener("click", () => changeTins(tins - 1));
document.getElementById("again").addEventListener("click", startAnotherOrder);
form.addEventListener("submit", sendOrder);

// כשמתקנים שדה, השגיאה שלו נעלמת
form.addEventListener("input", (event) => {
    const field = event.target.closest("[data-field]");
    if (field) {
        setFieldError(field, "");
    }
});

changeTins(MIN_TINS);
loadCities();
