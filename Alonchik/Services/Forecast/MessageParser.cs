using System.Globalization;
using System.Text.RegularExpressions;
using WebApplication1.Models;

namespace WebApplication1.Services.Forecast;

/// <summary>
/// מזהה בטקסט חופשי בעברית את פרטי העבודה, לפי מילים ותבניות.
/// הכול קורה בשרת של האתר, ושום טקסט לא נשלח לגורם חיצוני.
/// מה שלא זוהה נשאר ריק, ואלון משלים אותו במסך האישור.
/// </summary>
public static partial class MessageParser
{
    public const int MaxMessages = 100;

    private static readonly (string Written, string City)[] Cities =
    [
        ("קריית אונו", "קריית אונו"), ("קרית אונו", "קריית אונו"),
        ("גני תקווה", "גני תקווה"), ("גני תקוה", "גני תקווה"),
        ("פתח תקווה", "פתח תקווה"), ("פתח תקוה", "פתח תקווה"),
        ("אור יהודה", "אור יהודה"), ("גבעת שמואל", "גבעת שמואל"),
        ("רמת גן", "רמת גן"), ("סביון", "סביון"), ("יהוד", "יהוד"),
        ("גבעתיים", "גבעתיים"), ("תל אביב", "תל אביב"), ("בני ברק", "בני ברק"),
        ("ראשון לציון", "ראשון לציון"), ("ראש העין", "ראש העין")
    ];

    private static readonly string[] Brands =
    [
        "תדיראן", "אלקטרה", "טורנדו", "סמסונג", "מיצובישי", "דייקין", "פוג'יטסו",
        "Tadiran", "Electra", "Tornado", "LG", "Samsung", "Mitsubishi", "Daikin", "Fujitsu"
    ];

    // מילים שבאות אחרי "זה" או "זו" ואינן שם
    private static readonly HashSet<string> NotNames =
    [
        "לא", "על", "רק", "דחוף", "מה", "המזגן", "מזגן", "מאוד", "בקשר", "לגבי", "היום", "מחר",
        "עם", "עבור", "כבר", "שוב", "אני", "איש", "הלקוח", "הלקוחה", "השכן", "השכנה", "בסדר", "מספיק", "טוב", "נכון"
    ];

    private static readonly string[] Weekdays = ["ראשון", "שני", "שלישי", "רביעי", "חמישי", "שישי", "שבת"];

    public static IReadOnlyList<WorkDraft> Parse(string text, DateOnly today) =>
        SplitMessages(text)
            .Take(MaxMessages)
            .Select(m => ParseMessage(m.Text, m.Sender, m.Sent ?? today))
            .ToList();

    private record Message(string Text, string? Sender, DateOnly? Sent);

    private static IEnumerable<Message> SplitMessages(string text)
    {
        // וואטסאפ מוסיף תווי כיוון בלתי נראים
        var lines = Invisible().Replace(text, "").Replace("\r", "").Split('\n');

        string? sender = null;
        DateOnly? sent = null;
        var body = new List<string>();
        var result = new List<Message>();

        void Flush()
        {
            if (body.Count == 0) return;
            // כמה שורות שבכל אחת בקשה נפרדת, למשל רשימה של אלון
            if (sender is null && body.Count > 1 && body.All(IsWholeRequest))
                result.AddRange(body.Select(l => new Message(l, null, sent)));
            else
                result.Add(new Message(string.Join(" ", body), sender, sent));
            body.Clear();
        }

        foreach (var raw in lines)
        {
            var line = raw.Trim();
            var header = WhatsAppHeader().Match(line);
            if (header.Success)
            {
                Flush();
                sender = header.Groups["sender"].Value.Trim();
                sent = ToDate(header.Groups["d"].Value, header.Groups["m"].Value, header.Groups["y"].Value, null);
                line = header.Groups["text"].Value.Trim();
            }
            else if (line.Length == 0)
            {
                Flush();
                sender = null;
                sent = null;
                continue;
            }

            if (line.Length > 0) body.Add(line);
        }

        Flush();
        return result;
    }

    // שורה שיש בה גם סוג עבודה וגם יישוב או טלפון היא בקשה שעומדת בפני עצמה
    private static bool IsWholeRequest(string line) =>
        DetectType(line) is not null && (DetectCity(line) is not null || Phone().IsMatch(line));

    private static string? DetectCity(string text) =>
        Cities.FirstOrDefault(c => Regex.IsMatch(text, $@"(?<![א-ת])ו?[מבל]?{c.Written}(?![א-ת])")).City;

    private static WorkDraft ParseMessage(string text, string? sender, DateOnly sent)
    {
        var phone = Phone().Match(text);
        var type = DetectType(text);
        return new WorkDraft
        {
            Type = type,
            // הודעה בלי סוג עבודה היא כנראה לא בקשה, ולכן לא מסומנת לשמירה
            Include = type is not null,
            CustomerName = DetectName(text, sender),
            Phone = phone.Success ? phone.Value : null,
            City = DetectCity(text),
            AcModel = DetectModel(text),
            Units = DetectUnits(text),
            Date = DetectDate(text, sent),
            SourceText = text.Length > 1000 ? text[..1000] : text
        };
    }

    private static WorkType? DetectType(string text)
    {
        // "להתקין" היא בקשה להתקנה. "התקנתם" היא התקנה שכבר הייתה, ולכן לרוב מדובר בתקלה.
        if (InstallRequest().IsMatch(text)) return WorkType.Installation;
        if (RepairWords().IsMatch(text)) return WorkType.Repair;
        if (MaintenanceWords().IsMatch(text)) return WorkType.Maintenance;
        return null;
    }

    private static string? DetectName(string text, string? sender)
    {
        var intro = NameIntro().Match(text);
        if (intro.Success && !NotNames.Contains(intro.Groups["name"].Value)) return intro.Groups["name"].Value;

        // הודעה שהועברה מאלון עצמו, או ממספר שלא שמור, לא נותנת שם לקוח
        return sender is null || sender.StartsWith("אלון") || sender.Any(char.IsDigit) ? null : sender;
    }

    private static string? DetectModel(string text)
    {
        foreach (var brand in Brands)
        {
            var match = Regex.Match(text, $@"(?<![A-Za-z]){Regex.Escape(brand)}(?![A-Za-z])( [A-Za-z0-9\-]+){{0,2}}", RegexOptions.IgnoreCase);
            if (match.Success) return match.Value;
        }

        return null;
    }

    private static int DetectUnits(string text)
    {
        var digits = UnitDigits().Match(text);
        if (digits.Success) return Math.Clamp(int.Parse(digits.Groups[1].Value), 1, 50);

        var word = UnitWords().Match(text);
        return !word.Success ? 1 : word.Groups[1].Value switch
        {
            "שני" => 2, "שלושה" => 3, "ארבעה" => 4, "חמישה" => 5, _ => 1
        };
    }

    private static DateOnly? DetectDate(string text, DateOnly sent)
    {
        foreach (Match match in NumericDate().Matches(text))
        {
            if (ToDate(match.Groups["d"].Value, match.Groups["m"].Value, match.Groups["y"].Value, sent) is { } date)
                return date;
        }

        if (text.Contains("מחרתיים")) return sent.AddDays(2);
        if (Tomorrow().IsMatch(text)) return sent.AddDays(1);
        if (Today().IsMatch(text)) return sent;

        var weekday = Weekday().Match(text);
        if (!weekday.Success) return null;

        var target = Array.IndexOf(Weekdays, weekday.Groups[1].Value);
        var ahead = (target - (int)sent.DayOfWeek + 7) % 7;
        return sent.AddDays(ahead == 0 ? 7 : ahead);
    }

    /// <summary>בלי שנה, בוחרים את המועד הקרוב ביחס להודעה: 3.1 בסוף דצמבר הוא בשנה הבאה.</summary>
    private static DateOnly? ToDate(string day, string month, string year, DateOnly? reference)
    {
        var d = int.Parse(day, CultureInfo.InvariantCulture);
        var m = int.Parse(month, CultureInfo.InvariantCulture);
        var y = year.Length == 0 ? reference?.Year ?? DateTime.Today.Year : int.Parse(year, CultureInfo.InvariantCulture);
        if (y < 100) y += 2000;

        if (m is < 1 or > 12 || y is < 2000 or > 2100 || d < 1 || d > DateTime.DaysInMonth(y, m)) return null;

        var date = new DateOnly(y, m, d);
        return year.Length == 0 && reference is { } from && date < from.AddDays(-30) ? date.AddYears(1) : date;
    }

    [GeneratedRegex(@"[\u200e\u200f\u202a-\u202e\u2066-\u2069]")]
    private static partial Regex Invisible();

    // "[30/12/2026, 10:15] שם: טקסט", "[10:15, 30.12.2026] שם: טקסט" או "30.12.2026, 10:15 - שם: טקסט"
    [GeneratedRegex(@"^\[?(?:\d{1,2}:\d{2}(?::\d{2})?,\s*)?(?<d>\d{1,2})[./](?<m>\d{1,2})[./](?<y>\d{2,4})(?:,?\s*\d{1,2}:\d{2}(?::\d{2})?)?(?:\]|\s+-)\s*(?<sender>[^:]{1,40}):\s*(?<text>.*)$")]
    private static partial Regex WhatsAppHeader();

    [GeneratedRegex(@"(?<!\d)05\d[- ]?\d{3}[- ]?\d{4}(?!\d)")]
    private static partial Regex Phone();

    [GeneratedRegex(@"להתקין|(?<![א-ת])ל?התקנה(?![א-ת])|(?<![א-ת])התקנת(?!ם)|מזגן חדש|מזגנים חדשים|לקנות מזגן")]
    private static partial Regex InstallRequest();

    [GeneratedRegex(@"תקלה|תיקון|לתקן|לא מקרר|לא מחמם|לא מקררת|לא מחממת|מטפט|נוזל|דולף|דליפה|רעש|מרעיש|לא נדלק|לא עובד|לא פועל|ריח|התקלקל|מקולקל")]
    private static partial Regex RepairWords();

    [GeneratedRegex(@"ניקוי|לנקות|תחזוקה|טיפול שנתי|טיפול תקופתי|שירות שנתי|טיפול למזגן")]
    private static partial Regex MaintenanceWords();

    [GeneratedRegex(@"(?<![א-ת])(?:זה|זו|זאת|שמי|קוראים לי|מדבר|מדברת|לקוח:|לקוחה:|שם:)\s+(?<name>[א-ת]{2,})")]
    private static partial Regex NameIntro();

    [GeneratedRegex(@"(?<![\d.])(\d{1,2})\s*(?:מזגנים|יחידות)")]
    private static partial Regex UnitDigits();

    [GeneratedRegex(@"(?<![א-ת])(שני|שלושה|ארבעה|חמישה)\s+(?:מזגנים|יחידות)")]
    private static partial Regex UnitWords();

    [GeneratedRegex(@"(?<![\d./])(?<d>\d{1,2})[./](?<m>\d{1,2})(?:[./](?<y>\d{4}|\d{2}))?(?![\d./])(?!\s*(?:כ""ס|כ״ס|כוח|טון|אחוז|%))")]
    private static partial Regex NumericDate();

    [GeneratedRegex(@"(?<![א-ת])ו?מחר(?![א-ת])")]
    private static partial Regex Tomorrow();

    [GeneratedRegex(@"(?<![א-ת])ו?היום(?![א-ת])")]
    private static partial Regex Today();

    // רק אחרי "יום": "ראשון לציון" היא עיר, ו"שני מזגנים" הם לא יום בשבוע
    [GeneratedRegex(@"(?<![א-ת])(?:ב|ו|וב|ל)?יום\s+(ראשון|שני|שלישי|רביעי|חמישי|שישי|שבת)(?![א-ת])")]
    private static partial Regex Weekday();
}
