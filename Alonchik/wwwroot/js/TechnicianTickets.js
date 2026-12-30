const toast = document.getElementById("toast");

function showToast(msg) {
    toast.textContent = msg;
    toast.style.display = "block";
    setTimeout(() => (toast.style.display = "none"), 3000);
}

// 1. עדכון סטטוס והגעה עם GPS
document.getElementById("arrivedBtn").addEventListener("click", () => {
    const badge = document.getElementById("statusBadge");
    const gpsInfo = document.getElementById("gpsInfo");

    const update = (lat = null, lng = null) => {
        badge.textContent = "סטטוס: InProgress";
        badge.className = "pill pill-olive";
        if (lat && lng) {
            gpsInfo.textContent = `מיקום GPS נשמר: ${lat.toFixed(5)}, ${lng.toFixed(5)}`;
        }
        showToast("הסטטוס עודכן ל-InProgress");
    };

    if (navigator.geolocation) {
        navigator.geolocation.getCurrentPosition(
            pos => update(pos.coords.latitude, pos.coords.longitude),
            () => update()
        );
    } else {
        update();
    }
});

// 2. שמירת דוח אבחון
document.getElementById("saveReportBtn").addEventListener("click", () => {
    const checklist = {};
    document.querySelectorAll(".chk").forEach(c => (checklist[c.value] = c.checked));
    const notes = document.getElementById("techNotes").value;
    console.log("Saving diagnostic report:", { checklist, notes });
    showToast("דוח האבחון והצ'ק-ליסט נשמרו בהצלחה");
});

// 3. הוספת חלקי חילוף
document.getElementById("addPartBtn").addEventListener("click", () => {
    const sel = document.getElementById("partSelect");
    const opt = sel.options[sel.selectedIndex];
    const qty = document.getElementById("partQty").value;
    const sourceSelect = document.getElementById("partSource");
    const source = sourceSelect.options[sourceSelect.selectedIndex].text;

    const tr = document.createElement("tr");
    tr.innerHTML = `<td>${opt.dataset.name}</td><td>${qty}</td><td>${source}</td><td>${opt.dataset.price} ₪</td>`;
    document.querySelector("#partsTable tbody").appendChild(tr);
    showToast(`נוסף חלק: ${opt.dataset.name}`);
});

// 4. חתימה על Canvas
const canvas = document.getElementById("signatureCanvas");
const ctx = canvas.getContext("2d");
ctx.strokeStyle = "#23312b";
ctx.lineWidth = 2.2;
let drawing = false;
let hasSig = false;

const getPos = e => {
    const rect = canvas.getBoundingClientRect();
    const cx = e.touches ? e.touches[0].clientX : e.clientX;
    const cy = e.touches ? e.touches[0].clientY : e.clientY;
    return {
        x: (cx - rect.left) * (canvas.width / rect.width),
        y: (cy - rect.top) * (canvas.height / rect.height)
    };
};

canvas.addEventListener("mousedown", e => {
    drawing = true;
    hasSig = true;
    const p = getPos(e);
    ctx.beginPath();
    ctx.moveTo(p.x, p.y);
});

canvas.addEventListener("mousemove", e => {
    if (!drawing) return;
    const p = getPos(e);
    ctx.lineTo(p.x, p.y);
    ctx.stroke();
});

window.addEventListener("mouseup", () => (drawing = false));

canvas.addEventListener("touchstart", e => {
    e.preventDefault();
    drawing = true;
    hasSig = true;
    const p = getPos(e);
    ctx.beginPath();
    ctx.moveTo(p.x, p.y);
}, { passive: false });

canvas.addEventListener("touchmove", e => {
    e.preventDefault();
    if (!drawing) return;
    const p = getPos(e);
    ctx.lineTo(p.x, p.y);
    ctx.stroke();
}, { passive: false });

canvas.addEventListener("touchend", () => (drawing = false));

document.getElementById("clearSigBtn").addEventListener("click", () => {
    ctx.clearRect(0, 0, canvas.width, canvas.height);
    hasSig = false;
});

// 5. סגירת קריאה
document.getElementById("closeTicketBtn").addEventListener("click", () => {
    if (!hasSig) {
        alert("יש להחתים את הלקוח לפני סגירת הקריאה.");
        return;
    }
    const badge = document.getElementById("statusBadge");
    badge.textContent = "סטטוס: Closed";
    badge.className = "pill pill-olive";
    document.getElementById("closeTicketBtn").disabled = true;
    document.getElementById("arrivedBtn").disabled = true;
    showToast("הקריאה נסגרה בהצלחה!");
});
