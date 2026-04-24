using SQLite;

namespace SampleAppV2;

// ═══════════════════════════════════════════════════════════════
//  SQLite TABLE MODEL
// ═══════════════════════════════════════════════════════════════

[Table("Posts")]
public class PostRecord
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }

    public string Author { get; set; } = string.Empty;
    public string Caption { get; set; } = string.Empty;
    public string PublishedDateTime { get; set; } = string.Empty;
    public bool IsPublic { get; set; } = true;
    public string PostEmoji { get; set; } = "🖼️";
    public string PostColor { get; set; } = "#F0F0F0";
    public string AvatarEmoji { get; set; } = "👤";
    public string AvatarColor { get; set; } = "#E8E8E8";
    public int LikeCount { get; set; } = 0;
}

// ═══════════════════════════════════════════════════════════════
//  DATABASE SERVICE
// ═══════════════════════════════════════════════════════════════

public class DatabaseService
{
    private SQLiteAsyncConnection? _db;

    private static string DbPath =>
        Path.Combine(FileSystem.AppDataDirectory, "instajodes.db3");

    private async Task InitAsync()
    {
        if (_db is not null) return;
        _db = new SQLiteAsyncConnection(DbPath);
        await _db.CreateTableAsync<PostRecord>();
    }

    public async Task<int> SavePostAsync(PostRecord post)
    {
        await InitAsync();
        return await _db!.InsertAsync(post);
    }

    public async Task<List<PostRecord>> GetAllPostsAsync()
    {
        await InitAsync();
        var posts = await _db!.Table<PostRecord>().ToListAsync();
        return posts.OrderByDescending(p => p.Id).ToList();
    }

    public async Task DeletePostAsync(int id)
    {
        await InitAsync();
        await _db!.DeleteAsync<PostRecord>(id);
    }
}