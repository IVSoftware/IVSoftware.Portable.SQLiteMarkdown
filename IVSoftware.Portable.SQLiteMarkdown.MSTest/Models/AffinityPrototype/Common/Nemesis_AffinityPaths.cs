namespace IVSoftware.Portable.SQLiteMarkdown.Common;

/// <summary>
/// Nemesis fixture support for the archived materialized path convention.
/// </summary>
internal static class Nemesis_AffinityPaths
{
    public static string LintCombinedSegments(this string? root, params string[] segments)
        => string.Join("\\", segments.Prepend(root).SelectMany(part =>
            (part ?? "").Split(new[] { '\\', '/' }, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)));
}
