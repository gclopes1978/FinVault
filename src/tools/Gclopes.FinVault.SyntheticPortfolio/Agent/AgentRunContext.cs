using Gclopes.FinVault.SyntheticPortfolio.Models;

namespace Gclopes.FinVault.SyntheticPortfolio.Agent;

/// <summary>
/// Describes a document to the model using only an opaque id, never a path
/// or file name.
/// </summary>
public sealed record AgentDocumentStatus(string Id, string Type, string Status);

/// <summary>
/// Per-run state shared by the agent tools. Extracted data stays here, so
/// real financial content never travels through the LLM.
/// </summary>
public sealed class AgentRunContext
{
    private readonly List<string> _ids = [];
    private readonly Dictionary<string, InputDocument> _documents = new(StringComparer.Ordinal);
    private readonly Dictionary<string, string?> _extractions = new(StringComparer.Ordinal);
    private readonly HashSet<string> _seeded = new(StringComparer.Ordinal);

    public int DocumentCount => _ids.Count;

    public int HandledRecordCount { get; private set; }

    public IReadOnlyList<string> PendingDocumentIds =>
        [.. _ids.Where(id => !_seeded.Contains(id))];

    /// <summary>
    /// Registers discovered documents. Already known files keep their id.
    /// </summary>
    public void Register(IEnumerable<InputDocument> documents)
    {
        ArgumentNullException.ThrowIfNull(documents);

        foreach (var document in documents)
        {
            var known = _documents.Values.Any(existing => string.Equals(
                existing.FilePath,
                document.FilePath,
                StringComparison.OrdinalIgnoreCase));

            if (known)
            {
                continue;
            }

            var id = $"doc-{_ids.Count + 1}";
            _ids.Add(id);
            _documents[id] = document;
        }
    }

    public IReadOnlyList<AgentDocumentStatus> GetStatuses() =>
        [.. _ids.Select(id => new AgentDocumentStatus(
            id,
            _documents[id].DocumentType.ToString(),
            GetStatus(id)))];

    public InputDocument GetDocument(string id) =>
        _documents.TryGetValue(id, out var document)
            ? document
            : throw new ToolExecutionException(
                "Unknown document_id. Use an id returned by list_input_documents.");

    public void StoreExtraction(string id, string? extractedDataJson) =>
        _extractions[id] = extractedDataJson;

    public string? GetExtraction(string id) =>
        _extractions.GetValueOrDefault(id);

    public bool IsSeeded(string id) => _seeded.Contains(id);

    public void MarkSeeded(string id, int handledRecords)
    {
        if (_seeded.Add(id))
        {
            HandledRecordCount += handledRecords;
        }
    }

    private string GetStatus(string id)
    {
        if (_seeded.Contains(id))
            return "seeded";

        if (_extractions.ContainsKey(id))
            return "extracted";

        return "pending";
    }
}
