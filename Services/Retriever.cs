namespace Services;

public class Retriever
{
    private readonly OpenAiClient _openai;
    private readonly VectorStore _store;

    public Retriever(OpenAiClient openai, VectorStore store)
    {
        _openai = openai;
        _store = store;
    }

    public List<string> Retrieve(string query, int k = 3)
    {
        // get embedding
        var emb = _openai.GetEmbeddingAsync(query).GetAwaiter().GetResult();
        // search
        return _store.Search(emb, k);
    }
}
