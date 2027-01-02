# SQLiteMarkdown — filter-only compatibility handoff

Local HEAD 4614bd7 identifies the checkout at inspection, not a clean-tree guarantee.
Start with [the partition decisions](RC-DECISIONS.md), [release scope](../rc/ESSENTIAL-IP.md)
and the [XML Collections evidence](D:/Codex/IVSoftware/Xml.Linq/IVSoftware.Portable.Xml.Linq.Collections/verification/beta0-20261218/FILTER-ONLY-HANDOFF.md).

The [release README](../../README.md) describes 2.0.0-rc as excluding experimental
XML-modeled collections. The [current project](../../IVSoftware.Portable.SQLiteMarkdown/IVSoftware.Portable.SQLiteMarkdown.csproj)
explicitly compiles ObservableQueryFilterCollection and references XML Collections.
Verify the actual package and source arrangement before attributing the failure
to a shipped version.

### Code to compare

- [Preserved MarkdownContext](../rc/pre-integration/MarkdownContext.cs#L2103)
  documents the historical filter-only expectation and uses a stored flag.
- [Current MarkdownContext](../../IVSoftware.Portable.SQLiteMarkdown/MarkdownContext.cs#L1533)
  normalizes the state. See the getter near line 1601 and the adjacent Clear logic.
- [Modeled adapter](../../IVSoftware.Portable.SQLiteMarkdown/Collections/ObservableQueryFilterCollection.cs#L88)
  exposes IsFiltering and uses it for query and presentation decisions.
- [Standalone source](../../IVSoftware.Portable.SQLiteMarkdown/Collections/ObservableQueryFilterSource.cs)
  provides the second branch. The original witness is hosted in XML Collections.
  Review the [method manifest](method-manifest.json) before interpreting coverage.

## Decision on 2026-12-23

Pause the investigation. SQLiteMarkdown has a long-published behavioral contract.
The size of a getter change says little about its compatibility impact. No fix,
test-limit change, exclusion, dependency switch or publication was approved here.
The proposal to special-case Filter in IsFiltering remains an untested hypothesis.
Keep the historical witness intact until the maintainer resolves the contract.

## What the witness actually proves

On ASTRALIS the December 18 integration run failed at the first assertion in
`Test_Detect_QueryENB_or_QueryEN_when_IsFiltering`, line 81 of
`SQLiteMarkdown.ModelIntegration.Handwritten.Tests/Test_Detect_QueryENB.Handwritten.cs`
in XML Collections. The call order is OQFC followed by OQFS, despite the order
of the local function definitions. The failing setup is just

```csharp
var oqfc = new ObservableQueryFilterCollection<SelectableQFModel>
{
    QueryFilterConfig = QueryFilterConfig.Filter
};
```

| Before any input or records | Preserved expectation | Observed |
| --- | --- | --- |
| IsFiltering | true | false |
| FilteringState | Armed | Armed |
| SearchEntryState | QueryCompleteNoResults | QueryCompleteNoResults |
| Input length and counts | zero | zero |

The first assertion stops the method. Typing `a`, awaiting settlement and clearing
on the modeled adapter, and all three steps on the standalone source remain
unverified in that run. The test expects true and Armed throughout the empty
projection. A historical passing bridge README and this later failure describe
different verification points. No new integration run was made for this handoff.

## Why the difference matters

The adapter delegates IsFiltering to MarkdownContext. Filter-only configuration
coerces Ineligible to Armed. The current getter reports true when Active, or
when Armed immediately after Active. Initial Armed therefore reports false.
That latch preserves intent across clears in QueryAndFilter. The preserved
pre-integration source documents filter-only as true even before text is entered.
Configuration, eligibility, active filtering and a latched UI mode are distinct.
A false value can affect Search versus Filter placeholder text, query submission
eligibility, SQL parsing mode and text-filter application. No unintended query,
data loss or platform regression was demonstrated by this single assertion.

## Reopening the investigation

1. Identify the exact published SQLiteMarkdown version and consuming configuration.
   Compare its public behavior with the preserved source and current checkout.
   Establish which APIs shipped, especially whether the modeled adapter was included.
2. Characterize Filter, Query and QueryAndFilter independently. Cover empty and
   populated projections, first input, active filtering, first and second clear,
   explicit full clear and transitions between modes. Await settling. Record state,
   IsFiltering, notifications, placeholder, submitted queries and visible results.
   Distinguish concrete search-state Clear from interface-based collection clearing.
3. Compare the standalone source with the modeled adapter. Decide whether the
   difference belongs to provider semantics, adapter translation or the witness.
   Obtain agreement before changing production behavior or handwritten limits.
4. Run the preserved witness and affected provider and collection suites with
   the direct local test runners. Report each branch reached and any remaining
   failures separately. Keep published-package and source evidence distinct.

## Why OnePage no longer depends on this decision

Brisk prompted this investigation. Portable.Collections owns its dictionary family
and consumes XML Collections for shared preview contracts. The dependency goes
from Portable.Collections to XML Collections. The SQLiteMarkdown integration
host is a separate consumer. Keep the packages independently maintained.

For the immediate OnePage case, a deck host can own a
`Dictionary<Enum, IOnePageDeck>`. Resolve Interface OPDeckId keys 42 and 7,
then look up Settings in the selected deck's own DKL. The two results are
distinct nodes. OPIDs are keys regardless of physical order. This avoids a
framework-wide registry, duplicated child paths and a Brisk release prerequisite.
It does not settle the SQLiteMarkdown question.
