using System;
using System.Collections.Generic;
using System.Text;

namespace IVSoftware.Portable.SQLiteMarkdown
{
    public enum StdMarkdownContextSetting
    {
        /// <summary>
        /// Enables a fallback that (naively) pluralizes
        /// terms when a query produces no results, 
        /// </summary>
        AllowPluralize,

        /// <summary>
        /// Allows a modeled collection to relax predicates when none of the text matches pass.
        /// </summary>
        UseAdaptiveShowAll,
    }

    /// <summary>
    /// Forward reference for settings dictionary with persistence.
    /// </summary>
    public class MarkdownContextSettings : Dictionary<StdMarkdownContextSetting, object> { }
}
