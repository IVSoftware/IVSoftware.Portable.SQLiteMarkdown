using IVSoftware.Portable.SQLiteMarkdown.Collections;
using IVSoftware.Portable.Xml.Linq.XBoundObject;

namespace SQLiteMarkdown.V2.RC.ModelIntegration.Tests;

/// <summary>
/// Formats standalone query-source state for the preserved handwritten witness.
/// </summary>
/// <remarks>
/// - Authorship: Nemesis; test-host scaffolding alongside the handwritten checks.
/// - Reads public query state without requiring an XML modeled collection.
/// </remarks>
internal static class Nemesis_QuerySourceStateReport
{
    public static string StateReport<T>(this ObservableQueryFilterSource<T> source)
        where T : new()
    {
        return $"[IME Len: {source.InputText.Length}, IsFiltering: {source.IsFiltering}], " +
            $"[Net: {source.Count}, CC: {source.CanonicalCount}, PMC: {source.PredicateMatchCount}], " +
            $"[{source.QueryFilterConfig}: {source.SearchEntryState.ToFullKey()}, {source.FilteringState.ToFullKey()}]";
    }
}
