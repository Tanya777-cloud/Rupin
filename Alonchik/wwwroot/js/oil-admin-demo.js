// נתוני דוגמה לדף הניהול, עד שהשרת של רוני יהיה מוכן.
// פועל רק בכתובת /admin?demo. כל השמות והטלפונים מומצאים.
// כשהשרת מוכן: מוחקים את הקובץ הזה ואת השורות שטוענות אותו ב-Index.cshtml.

if (new URLSearchParams(location.search).has("demo")) {
    const demoOrders = [
        { orderId: 1, fullName: "דנה כהן", phone: "0500000001", cityName: "קריית אונו", street: "הרצל", houseNumber: "12", deliveryNotes: "קומה 3, קוד 1234", tinQuantity: 2, status: "new" },
        { orderId: 2, fullName: "יוסי לוי", phone: "0500000002", cityName: "קריית אונו", street: "ירושלים", houseNumber: "4א", deliveryNotes: "", tinQuantity: 1, status: "new" },
        { orderId: 3, fullName: "מיכל אברהם", phone: "0500000003", cityName: "פתח תקווה", street: "רוטשילד", houseNumber: "101", deliveryNotes: "להשאיר ליד הדלת", tinQuantity: 4, status: "new" },
        { orderId: 4, fullName: "אורי שמש", phone: "0500000004", cityName: "רמת גן", street: "ביאליק", houseNumber: "55", deliveryNotes: "", tinQuantity: 3, status: "new" },
        { orderId: 5, fullName: "נועה פרץ", phone: "0500000005", cityName: "רמת גן", street: "ז'בוטינסקי", houseNumber: "8", deliveryNotes: "", tinQuantity: 2, status: "delivered" }
    ];

    const reply = (status, body) => new Response(JSON.stringify(body), { status });

    // מחליף את השרת: עונה לשלוש הבקשות של דף הניהול
    window.fetch = async (url, options = {}) => {
        const body = options.body ? JSON.parse(options.body) : null;

        if (url === "/api/admin/login") {
            const correct = body.username === "alon" && body.password === "demo";
            return correct ? reply(200, { token: "demo" }) : reply(401, {});
        }
        if (options.headers?.Authorization !== "Bearer demo") {
            return reply(401, {});
        }
        if (url.startsWith("/api/admin/deliveries")) {
            const all = url.includes("includeDelivered=true");
            return reply(200, demoOrders.filter((order) => all || order.status === "new"));
        }

        const order = demoOrders.find((o) => url === `/api/admin/orders/${o.orderId}`);
        if (!order) {
            return reply(404, {});
        }
        order.status = body.status;
        return reply(200, {});
    };

    const note = document.createElement("p");
    note.className = "oil-form-error";
    note.style.margin = "0 0 18px";
    note.textContent = "נתוני דוגמה בלבד. כניסה: alon, סיסמה: demo";
    document.querySelector(".admin-page").prepend(note);
}
