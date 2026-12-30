-- טבלת העבודות של צוות 3 (תחזית עבודה).
-- להריץ בבסיס הנתונים המשותף רק אחרי תיאום עם טניה.
-- אחרי שהטבלה קיימת: "Forecast": { "UseDatabase": true } ב-appsettings.json.
CREATE TABLE TEAM3_WORK_ITEMS (
    ID           VARCHAR2(32)        NOT NULL PRIMARY KEY,
    WORKTYPE     VARCHAR2(20)        NOT NULL,
    CUSTOMERNAME NVARCHAR2(100),
    PHONE        VARCHAR2(20),
    CITY         NVARCHAR2(100),
    ACMODEL      NVARCHAR2(100),
    UNITS        NUMBER(3) DEFAULT 1 NOT NULL,
    WORKDATE     TIMESTAMP,
    SOURCETEXT   NVARCHAR2(1000),
    CREATEDAT    TIMESTAMP           NOT NULL
);
