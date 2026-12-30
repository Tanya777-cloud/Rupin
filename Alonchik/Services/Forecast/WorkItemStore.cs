using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using WebApplication1.DAL;
using WebApplication1.Models;

namespace WebApplication1.Services.Forecast;

public interface IWorkItemStore
{
    Task<IReadOnlyList<WorkItem>> GetAllAsync();
    Task AddAsync(IEnumerable<WorkItem> items);
    Task DeleteAsync(string id);
}

/// <summary>
/// שמירה לקובץ במחשב, עד שהטבלה TEAM3_WORK_ITEMS תיווצר בבסיס הנתונים המשותף.
/// הקובץ מכיל פרטי לקוחות, ולכן התיקייה App_Data לא נכנסת ל-git.
/// </summary>
public class FileWorkItemStore(string path) : IWorkItemStore
{
    private readonly SemaphoreSlim _lock = new(1, 1);

    public async Task<IReadOnlyList<WorkItem>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try { return await ReadAsync(); }
        finally { _lock.Release(); }
    }

    public Task AddAsync(IEnumerable<WorkItem> items) => ChangeAsync(all => all.AddRange(items));

    public Task DeleteAsync(string id) => ChangeAsync(all => all.RemoveAll(i => i.Id == id));

    private async Task ChangeAsync(Action<List<WorkItem>> change)
    {
        await _lock.WaitAsync();
        try
        {
            var all = await ReadAsync();
            change(all);
            Directory.CreateDirectory(Path.GetDirectoryName(path)!);
            await File.WriteAllTextAsync(path + ".tmp", JsonSerializer.Serialize(all));
            File.Move(path + ".tmp", path, overwrite: true);
        }
        finally { _lock.Release(); }
    }

    private async Task<List<WorkItem>> ReadAsync() =>
        File.Exists(path)
            ? JsonSerializer.Deserialize<List<WorkItem>>(await File.ReadAllTextAsync(path)) ?? []
            : [];
}

/// <summary>שמירה בבסיס הנתונים. מופעלת ב-Forecast:UseDatabase, אחרי שהטבלה קיימת.</summary>
public class EfWorkItemStore(AppDbContext context) : IWorkItemStore
{
    public async Task<IReadOnlyList<WorkItem>> GetAllAsync() =>
        await context.WorkItems.AsNoTracking().ToListAsync();

    public async Task AddAsync(IEnumerable<WorkItem> items)
    {
        context.WorkItems.AddRange(items);
        await context.SaveChangesAsync();
    }

    public async Task DeleteAsync(string id) =>
        await context.WorkItems.Where(i => i.Id == id).ExecuteDeleteAsync();
}
