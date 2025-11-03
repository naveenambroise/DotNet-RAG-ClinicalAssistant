using Microsoft.Data.Sqlite;
using Newtonsoft.Json;

namespace Services;

public class VectorStore
{
    private readonly string _dbPath;

    public VectorStore(IConfiguration config)
    {
        _dbPath = config["VECTOR_DB"] ?? "rag_vectors.db";
        Initialize();
    }

    private void Initialize()
    {
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = @"CREATE TABLE IF NOT EXISTS documents (
            id TEXT PRIMARY KEY,
            text TEXT,
            embedding TEXT
        );";
        cmd.ExecuteNonQuery();
    }

    public void Add(string id, string text, float[] embedding)
    {
        var embJson = JsonConvert.SerializeObject(embedding);
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "INSERT OR REPLACE INTO documents (id, text, embedding) VALUES ($id, $text, $emb)";
        cmd.Parameters.AddWithValue("$id", id);
        cmd.Parameters.AddWithValue("$text", text);
        cmd.Parameters.AddWithValue("$emb", embJson);
        cmd.ExecuteNonQuery();
    }

    public List<(string id, string text, float[] embedding)> All()
    {
        var outList = new List<(string, string, float[])>();
        using var conn = new SqliteConnection($"Data Source={_dbPath}");
        conn.Open();
        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT id, text, embedding FROM documents";
        using var rdr = cmd.ExecuteReader();
        while (rdr.Read())
        {
            var id = rdr.GetString(0);
            var text = rdr.GetString(1);
            var emb = JsonConvert.DeserializeObject<float[]>(rdr.GetString(2))!;
            outList.Add((id, text, emb));
        }
        return outList;
    }

    public List<string> Search(float[] queryEmbedding, int k = 5)
    {
        var all = All();
        var scored = all.Select(a => new { a.text, score = CosineSim(queryEmbedding, a.embedding) });
        return scored.OrderByDescending(s => s.score).Take(k).Select(s => s.text).ToList();
    }

    private static float CosineSim(float[] a, float[] b)
    {
        var dot = 0f;
        var na = 0f; var nb = 0f;
        for (int i = 0; i < Math.Min(a.Length, b.Length); i++) { dot += a[i] * b[i]; na += a[i] * a[i]; nb += b[i] * b[i]; }
        if (na == 0 || nb == 0) return 0f;
        return dot / (float)(Math.Sqrt(na) * Math.Sqrt(nb));
    }
}
