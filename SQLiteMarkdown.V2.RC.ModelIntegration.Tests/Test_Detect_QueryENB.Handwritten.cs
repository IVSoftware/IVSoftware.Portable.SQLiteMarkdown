// Handwritten verification view; source provenance is in the adjacent manifest.
using IVSoftware.Portable.Collections;
using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using IVSoftware.Portable.Disposable;
using IVSoftware.Portable.SQLiteMarkdown.Collections;
using IVSoftware.Portable.SQLiteMarkdown.Common;
using IVSoftware.Portable.SQLiteMarkdown.MSTest.Models;
using IVSoftware.Portable.Xml.Linq.XBoundObject;
using IVSoftware.WinOS.MSTest.Extensions;
using Newtonsoft.Json;
using SQLite;
using System.ComponentModel;
using System.Diagnostics;
using System.Reflection;
using IgnoreAttribute = Microsoft.VisualStudio.TestTools.UnitTesting.IgnoreAttribute;

namespace IVSoftware.Portable.SQLiteMarkdown.MSTest
{

public partial class TestClass_TestClass_SQLiteMarkdown
{
[TestMethod]
        public async Task Test_Detect_QueryENB_or_QueryEN_when_IsFiltering()
        {
            string actual, expected;

            await subtest_OQFC();
            await subtest_OQFS();

            #region S U B T E S T S
            async Task subtest_OQFS()
            {
                ObservableQueryFilterSource<SelectableQFModel> oqfs = new()
                {
                    QueryFilterConfig = QueryFilterConfig.Filter
                };

                actual = oqfs.StateReport();
                actual.ToClipboardExpected();
                { }
                expected = @" 
[IME Len: 0, IsFiltering: True], [Net: 0, CC: 0, PMC: 0], [Filter: SearchEntryState.QueryCompleteNoResults, FilteringState.Armed]"
                ;
                Assert.AreEqual(expected.NormalizeResult(), actual.NormalizeResult(), "Expecting StateReport to match.");

                oqfs.InputText = "a";
                await oqfs; // YBYA you need this in filter mode.

                actual = oqfs.StateReport();
                expected = @" 
[IME Len: 1, IsFiltering: True], [Net: 0, CC: 0, PMC: 0], [Filter: SearchEntryState.QueryCompleteNoResults, FilteringState.Armed]"
                ;
                Assert.AreEqual(expected.NormalizeResult(), actual.NormalizeResult(), "STILL ARMED due to NO ITEMS IN PROJECTION");

                // Reset to empty IME. Do not violate minimum SES.
                oqfs.Clear();

                actual = oqfs.StateReport();
                actual.ToClipboardExpected();
                { }

                expected = @" 
[IME Len: 0, IsFiltering: True], [Net: 0, CC: 0, PMC: 0], [Filter: SearchEntryState.QueryCompleteNoResults, FilteringState.Armed]"
                ;
                Assert.AreEqual(expected.NormalizeResult(), actual.NormalizeResult(), "Expecting StateReport to match.");
            }
            async Task subtest_OQFC()
            {
                ObservableQueryFilterCollection<SelectableQFModel> oqfc = new()
                {
                    QueryFilterConfig = QueryFilterConfig.Filter
                };

                actual = oqfc.StateReport();
                actual.ToClipboardExpected();
                { }
                expected = @" 
[IME Len: 0, IsFiltering: True], [Net: 0, CC: 0, PMC: 0], [Filter: SearchEntryState.QueryCompleteNoResults, FilteringState.Armed]"
                ;
                Assert.AreEqual(expected.NormalizeResult(), actual.NormalizeResult(), "Expecting StateReport to match.");

                oqfc.InputText = "a";
                await oqfc; // YBYA you need this in filter mode.

                actual = oqfc.StateReport();
                expected = @" 
[IME Len: 1, IsFiltering: True], [Net: 0, CC: 0, PMC: 0], [Filter: SearchEntryState.QueryCompleteNoResults, FilteringState.Armed]"
                ;
                Assert.AreEqual(expected.NormalizeResult(), actual.NormalizeResult(), "STILL ARMED due to NO ITEMS IN PROJECTION");

                // Reset to empty IME. Do not violate minimum SES.
                oqfc.Clear();

                actual = oqfc.StateReport();
                actual.ToClipboardExpected();
                { }

                expected = @" 
[IME Len: 0, IsFiltering: True], [Net: 0, CC: 0, PMC: 0], [Filter: SearchEntryState.QueryCompleteNoResults, FilteringState.Armed]"
                ;
                Assert.AreEqual(expected.NormalizeResult(), actual.NormalizeResult(), "Expecting StateReport to match.");
            }
            #endregion S U B T E S T S
        }
}
}
