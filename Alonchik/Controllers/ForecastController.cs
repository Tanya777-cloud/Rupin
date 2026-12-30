using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Services.Forecast;

namespace WebApplication1.Controllers;

// "תחזית עבודה": מהודעות ומסמכים של אלון לכמות העבודה ולכוח האדם בימים הקרובים.
public class ForecastController(IWorkItemStore store, IConfiguration configuration) : Controller
{
    private const long MaxFileBytes = 1024 * 1024;
    private const int MaxTextLength = 50_000;

    public async Task<IActionResult> Index() => View(await BuildAsync());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Read(string? text, IFormFile? document)
    {
        if (document is { Length: > 0 })
        {
            if (document.Length > MaxFileBytes || !document.FileName.EndsWith(".docx", StringComparison.OrdinalIgnoreCase))
                return await ErrorAsync("אפשר להעלות רק קובץ Word מסוג docx, עד 1MB.");

            try
            {
                using var stream = document.OpenReadStream();
                text = $"{text}\n\n{DocxReader.ReadText(stream)}";
            }
            catch (Exception ex) when (ex is InvalidDataException or System.Xml.XmlException)
            {
                return await ErrorAsync("לא הצלחתי לקרוא את הקובץ. כדאי לשמור אותו מחדש ב-Word כ-docx.");
            }
        }

        if (string.IsNullOrWhiteSpace(text))
            return await ErrorAsync("צריך להדביק הודעה או לבחור קובץ.");
        if (text.Length > MaxTextLength)
            return await ErrorAsync("הטקסט ארוך מדי. כדאי לחלק אותו לכמה חלקים.");

        var drafts = MessageParser.Parse(text, Today()).ToList();
        return View("Confirm", drafts);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Save(List<WorkDraft> items)
    {
        var chosen = items.Where(i => i.Include).ToList();
        if (chosen.Any(i => i.Type is null))
            ModelState.AddModelError("", "לכל עבודה שמסומנת לשמירה צריך לבחור סוג.");
        if (chosen.Count == 0)
            ModelState.AddModelError("", "לא סומנה אף עבודה לשמירה.");
        if (!ModelState.IsValid)
            return View("Confirm", items);

        await store.AddAsync(chosen.Select(i => new WorkItem
        {
            Type = i.Type!.Value,
            CustomerName = i.CustomerName,
            Phone = i.Phone,
            City = i.City,
            AcModel = i.AcModel,
            Units = i.Units,
            WorkDate = i.Date?.ToDateTime(TimeOnly.MinValue),
            SourceText = i.SourceText
        }));

        TempData["Saved"] = chosen.Count;
        return RedirectToAction(nameof(Index));
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(string id)
    {
        await store.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task<IActionResult> ErrorAsync(string message)
    {
        ModelState.AddModelError("", message);
        return View(nameof(Index), await BuildAsync());
    }

    private async Task<ForecastViewModel> BuildAsync()
    {
        var today = Today();
        var hours = configuration.GetSection("Forecast:Hours").Get<WorkHours>() ?? new WorkHours();
        var items = await store.GetAllAsync();
        var end = today.AddDays(WorkForecast.DaysAhead).ToDateTime(TimeOnly.MinValue);
        var start = today.ToDateTime(TimeOnly.MinValue);

        return new ForecastViewModel
        {
            Days = WorkForecast.Days(items, today, hours),
            Upcoming = items.Where(i => i.WorkDate >= start).OrderBy(i => i.WorkDate).ToList(),
            Unscheduled = items.Where(i => i.WorkDate is null).OrderBy(i => i.CreatedAt).ToList(),
            WeeklyAverage = WorkForecast.WeeklyAverage(items, today),
            Hours = hours,
            SampleText = Sample(today)
        };
    }

    private static DateOnly Today() => DateOnly.FromDateTime(DateTime.Now);

    // הודעות מומצאות להתנסות
    private static string Sample(DateOnly today) =>
        $"""
        היי אלון, זו רונית מגני תקווה. המזגן בסלון לא מקרר, אפשר מחר? 050-0000001

        שלום, זה דוד מקריית אונו. רוצים להתקין 2 מזגנים תדיראן בתאריך {today.AddDays(3):d.M}

        אלון מדבר יוסי מסביון, צריך ניקוי למזגן. מתי אתה פנוי?
        """;
}
