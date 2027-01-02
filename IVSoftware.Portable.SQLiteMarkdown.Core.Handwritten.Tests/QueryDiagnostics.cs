using IVSoftware.Portable.Xml.Linq;
using System.Collections.Specialized;
using IVSoftware.Portable.Collections;
using IVSoftware.Portable.Collections.Events;
using System.Collections;
using IVSoftware.Portable.SQLiteMarkdown.Collections;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using SQLite;

namespace IVSoftware.Portable.SQLiteMarkdown.MSTest;

/// <summary>
/// Keeps the historical diagnostics in the test hosts without expanding the library API.
/// </summary>
internal static class QueryDiagnostics
{
    public static string StateReport<T>(this ObservableQueryFilterSource<T> source) where T : new()
    {
        return $"[IME Len: {source.InputText.Length}, IsFiltering: {source.IsFiltering}], " +
            $"[Net: {source.Count}, CC: {source.CanonicalCount}, PMC: {source.PredicateMatchCount}], " +
            $"[{source.QueryFilterConfig}: {source.SearchEntryState.ToFullKey()}, {source.FilteringState.ToFullKey()}]";
    }

    public static string[] GetTableNames(this MarkdownContext context)
    {
        if (context is not ITestDatabase fixture)
            throw new InvalidOperationException("Table inspection requires an injected test database.");
        return fixture.FilterQueryDatabase.GetTableNames();
    }

    public static string[] GetTableNames(this SQLiteConnection @this)
    {
        var query = "SELECT name FROM sqlite_master WHERE type ='table' AND name NOT LIKE 'sqlite_%';";
        var preview = @this.QueryScalars<string>(query).ToArray();
        return preview;
    }

    public static string ToStringEx(
        this EventArgs e,
        params object[] _)
    {
        var sb = new System.Text.StringBuilder();
        if (e is NotifyCollectionChangedEventArgs || e is NotifyCollectionChangingEventArgs)
        {
            var (Action, NewItems, NewStartingIndex, OldItems, OldStartingIndex) =
                e is NotifyCollectionChangingEventArgs pre
                    ? (pre.Action.ToString(), pre.NewItems, pre.NewStartingIndex, pre.OldItems, pre.OldStartingIndex)
                    : Completed((NotifyCollectionChangedEventArgs)e);

            static (string, IList?, int, IList?, int) Completed(NotifyCollectionChangedEventArgs post)
                => (post.Action.ToString(), post.NewItems, post.NewStartingIndex, post.OldItems, post.OldStartingIndex);
            sb.Append(Action.ToString().PadRight(8));
            sb.Append($"NewItems={(NewItems?.Count.ToString() ?? "*").PadRight(2)} ");
            sb.Append($"OldItems={(OldItems?.Count.ToString() ?? "*").PadRight(2)} ");
            sb.Append($"NewStartingIndex={NewStartingIndex.ToString().PadRight(2)} ");
            sb.Append($"OldStartingIndex={OldStartingIndex.ToString().PadRight(2)} ");
            sb.Append(e.GetType().Name.PadRight(33));

            switch (e)
            {
                case NotifyCollectionChangingEventArgs ePre:
                    if (ePre.Reason != NotifyCollectionChangeReason.None)
                    {
                        sb.Append($" {ePre.Reason.ToFullKey()}");
                    }
                    break;
            }
        }
        return sb.ToString();
    }

    public static string PadToMaxLength(
        this string @string,
        out bool isMaxLengthExceeded,
        byte maxLength = byte.MaxValue,
        bool padToMaxLength = false)
    {
        isMaxLengthExceeded = @string.Length > maxLength;
        if (isMaxLengthExceeded)
        {
            @string = @string.Substring(0, maxLength);
        }
        else if (padToMaxLength)
        {
            @string = @string.PadRight(maxLength);
        }
        return @string;
    }

    public static string PadToMaxLength(
        this string @string,
        byte maxLength = byte.MaxValue,
        bool padToMaxLength = false)
        => @string.PadToMaxLength(out _, maxLength, padToMaxLength);
}


