# SQLiteMarkdown V2 RC model integration

Open `SQLiteMarkdown.RC.slnx` or `IVSoftware.Portable.SQLiteMarkdown.sln`.
The project consumes SQLiteMarkdown through a project reference. The solution
expects sibling checkouts beneath `SQLite/` and `Xml.Linq/` in the IVSoftware
workspace. The XML Collections repository supplies shared test helpers and
retains the interactive query lab.

`Test_Detect_QueryENB.Handwritten.cs` retains the original OQFC and OQFS subtests
and their shared partial fixture namespace. The project name, assembly and root
namespace identify the V2 RC suite. The Nemesis file provides diagnostic
formatting only. The assertions compare actual and expected state directly.
Clipboard output helps a developer author expected snapshots.

The previous run stopped at the first OQFC assertion. Reconcile that expectation
during SQLiteMarkdown RC verification. The two `.cs.reference` files preserve
the later demo and state-machine scenarios for review. They are outside the
executable count.

See the [original partition manifest](../verification/handwritten-partition/method-manifest.json)
for source and method hashes. Its destination labels record historical ownership.
