// דף הניהול של אלון: כניסה, רשימת חלוקה לפי עיר וסימון "סופק".

const TOKEN_KEY = "oilAdminToken";

const loginScreen = document.getElementById("login-screen");
const loginForm = document.getElementById("login-form");
const loginError = document.getElementById("login-error");
const loginButton = document.getElementById("login-button");
const listScreen = document.getElementById("list-screen");
const listError = document.getElementById("list-error");
const listMessage = document.getElementById("list-message");
const citiesBox = document.getElementById("cities");
const showDelivered = document.getElementById("show-delivered");
const logoutButton = document.getElementById("logout");

let orders = [];
let loadNumber = 0; // מספר הטעינה האחרונה, כדי להתעלם מתשובות ישנות

// ---------- מעבר בין המסכים ----------

function showLogin(message) {
    // מוחקים את האסימון ואת פרטי הלקוחות מהדף
    sessionStorage.removeItem(TOKEN_KEY);
    loadNumber++;
    orders = [];
    citiesBox.replaceChildren();
    showDelivered.checked = false;

    listScreen.hidden = true;
    logoutButton.hidden = true;
    loginScreen.hidden = false;
    showError(loginError, message);
    loginForm.username.focus();
}

function showList() {
    loginScreen.hidden = true;
    listScreen.hidden = false;
    logoutButton.hidden = false;
    document.getElementById("list-title").focus();
    loadOrders();
}

// בלי הודעה, השגיאה מוסתרת
function showError(element, message) {
    element.textContent = message || "";
    element.hidden = !message;
}

// ---------- כניסה ----------

async function login(event) {
    event.preventDefault();
    showError(loginError, "");

    const username = loginForm.username.value.trim();
    const password = loginForm.password.value;
    if (!username || !password) {
        showError(loginError, "יש להזין שם משתמש וסיסמה");
        return;
    }

    loginButton.disabled = true;
    try {
        const response = await fetch("/api/admin/login", {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ username, password })
        });

        if (response.status === 400 || response.status === 401) {
            // לא מגלים איזה מהשדות שגוי
            showError(loginError, "שם המשתמש או הסיסמה שגויים");
            return;
        }
        if (!response.ok) {
            throw new Error("login request failed");
        }

        const body = await response.json();
        sessionStorage.setItem(TOKEN_KEY, body.token);
        loginForm.reset();
        showList();
    } catch {
        showError(loginError, "לא הצלחנו להתחבר לשרת. נסו שוב.");
    } finally {
        loginButton.disabled = false;
    }
}

// ---------- בקשות לשרת אחרי הכניסה ----------

// שולח את האסימון בכל בקשה. מחזיר null אם ההתחברות כבר לא בתוקף.
async function adminFetch(url, options = {}) {
    const token = sessionStorage.getItem(TOKEN_KEY);
    const response = await fetch(url, {
        ...options,
        headers: { ...options.headers, Authorization: `Bearer ${token}` }
    });

    if (response.status === 401) {
        // אולי בינתיים כבר נכנסו מחדש, ואז התשובה שייכת להתחברות הישנה
        if (token === sessionStorage.getItem(TOKEN_KEY)) {
            showLogin("ההתחברות הסתיימה. יש להיכנס שוב.");
        }
        return null;
    }
    if (!response.ok) {
        throw new Error("admin request failed");
    }
    return response;
}

async function loadOrders() {
    loadNumber++;
    const thisLoad = loadNumber;
    showError(listError, "");
    if (orders.length === 0) {
        listMessage.textContent = "טוען הזמנות...";
        listMessage.hidden = false;
    }

    try {
        const query = showDelivered.checked ? "?includeDelivered=true" : "";
        const response = await adminFetch("/api/admin/deliveries" + query);
        const newOrders = response ? await response.json() : null;

        // יצאו מהמערכת או שהתחילה טעינה חדשה יותר
        if (!newOrders || thisLoad !== loadNumber) {
            return;
        }
        orders = newOrders;
        renderList();
    } catch {
        if (thisLoad === loadNumber) {
            listMessage.hidden = true;
            showError(listError, "לא הצלחנו לטעון את ההזמנות. לחצו על רענון ונסו שוב.");
        }
    }
}

// "סופק", ולחיצה נוספת מבטלת
async function toggleDelivered(order, button) {
    const newStatus = isDelivered(order) ? "new" : "delivered";
    button.disabled = true;
    showError(listError, "");

    try {
        const response = await adminFetch(`/api/admin/orders/${order.orderId}`, {
            method: "PATCH",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ status: newStatus })
        });
        if (!response) {
            return;
        }

        // מחפשים שוב, כי אולי הרשימה נטענה מחדש בינתיים.
        // ההזמנה נשארת על המסך עד הרענון הבא, כדי שאפשר יהיה לבטל.
        const current = orders.find((o) => o.orderId === order.orderId);
        if (current) {
            current.status = newStatus;
            renderList();
            document.getElementById(`toggle-${order.orderId}`).focus({ preventScroll: true });
        }
    } catch {
        button.disabled = false;
        showError(listError, `הסימון של ההזמנה של ${order.fullName} לא נשמר. נסו שוב.`);
        listError.scrollIntoView({ block: "center" });
    }
}

// ---------- ציור הרשימה ----------

function isDelivered(order) {
    return order.status === "delivered";
}

function countTins(list) {
    return list.reduce((sum, order) => sum + order.tinQuantity, 0);
}

function tinsText(count) {
    return count === 1 ? "פח אחד" : `${count} פחים`;
}

function renderList() {
    // הסיכומים סופרים רק מה שעוד לא סופק
    const open = orders.filter((order) => !isDelivered(order));
    document.getElementById("sum-orders").textContent = open.length;
    document.getElementById("sum-tins").textContent = countTins(open);
    document.getElementById("sum-cities").textContent = new Set(open.map((order) => order.cityName)).size;

    listMessage.textContent = "אין הזמנות לחלוקה כרגע";
    listMessage.hidden = orders.length > 0;

    // השרת כבר מיין לפי סדר הנסיעה ולפי רחוב. כאן רק מקבצים לפי עיר.
    const cities = new Map();
    for (const order of orders) {
        if (!cities.has(order.cityName)) {
            cities.set(order.cityName, []);
        }
        cities.get(order.cityName).push(order);
    }

    citiesBox.replaceChildren();
    for (const [cityName, cityOrders] of cities) {
        citiesBox.append(createCity(cityName, cityOrders));
    }
}

function createCity(cityName, cityOrders) {
    const section = document.createElement("section");
    const title = document.createElement("h2");
    const total = document.createElement("small");

    title.className = "admin-city";
    title.textContent = cityName;
    total.textContent = tinsText(countTins(cityOrders.filter((order) => !isDelivered(order))));
    title.append(total);

    section.append(title, ...cityOrders.map(createOrder));
    return section;
}

function createOrder(order) {
    const card = document.getElementById("order-template").content.firstElementChild.cloneNode(true);
    const find = (selector) => card.querySelector(selector);
    const address = `${order.street} ${order.houseNumber}, ${order.cityName}`;
    const encodedAddress = encodeURIComponent(address);

    // textContent ולא innerHTML: מה שהלקוח כתב מוצג כטקסט ולא רץ כקוד
    find(".order-name").textContent = order.fullName;
    find(".order-tins").textContent = tinsText(order.tinQuantity);
    find(".order-address").textContent = address;
    find(".order-notes").textContent = order.deliveryNotes || "";
    find(".order-notes").hidden = !order.deliveryNotes;
    find(".order-phone").textContent = order.phone;
    find(".order-phone").href = `tel:${order.phone}`;
    find(".order-maps").href = `https://www.google.com/maps/dir/?api=1&destination=${encodedAddress}`;
    find(".order-waze").href = `https://waze.com/ul?q=${encodedAddress}&navigate=yes`;

    const toggle = find(".order-toggle");
    toggle.id = `toggle-${order.orderId}`;
    toggle.textContent = isDelivered(order) ? "ביטול סימון" : "סופק ✓";
    toggle.addEventListener("click", () => toggleDelivered(order, toggle));
    card.classList.toggle("delivered", isDelivered(order));

    return card;
}

// ---------- חיבור הכפתורים והפעלה ----------

loginForm.addEventListener("submit", login);
logoutButton.addEventListener("click", () => showLogin());
showDelivered.addEventListener("change", loadOrders);
document.getElementById("refresh").addEventListener("click", loadOrders);

if (sessionStorage.getItem(TOKEN_KEY)) {
    showList();
} else {
    showLogin();
}
