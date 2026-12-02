# Qualification

Dependencies: [runtime](../docs/LIMITS.md#dependencies). Native tests write only to disposable drawings under `output/native`.

## Matched guides in separate blocks: 2026-11-25

- Native `-BLOCK` reproduction confirmed that the replacement guide retained its partner reference while the partner still referenced the erased original. The event bridge now uses native clone mappings to redirect references for erased originals during `BLOCK`/`-BLOCK`; ordinary copies are excluded.
- Native event checks passed 84 assertions, including reciprocal links and stable IDs through separate source/target block creation, Undo/Redo, normal generation in each definition and partial-copy independence. Report: `output/native/events-c548fc2e01.txt`. Two save/reopen assertions initially selected the deliberately independent copy; correcting the fixture lookup made both pass in `output/native/block-reopen-final.txt`. The earlier complete event run passed in `output/native/events-32cffef889.txt`.
- All 24 plugin suites passed 1646 assertions after the fix. Report: `output/native/suites-12983cc49a.txt`. Catalog validation passed with 730 stable IDs; the event bridge compiled as version 1.4.0.0 and the distributed DLL was replaced.
- Tests used a disposable drawing, standalone matched lines, nonzero block base points and the native command-line block operation. Block-editor workflows, nested palette picking, exploding blocks and recovery of already-lost links are not qualified by these checks. The user's working drawing was not modified or saved.
- Earlier test runs exposed missing test delimiters, an extra command newline and the fixture lookup above; each was corrected. BricsCAD retained its old loaded assembly, so native tests used the final event source under a distinct test assembly name. Restart BricsCAD to load the distributed DLL normally.

## Automatic fitting within Start/End: 2026-11-16

- All 23 native suites passed 2,146 checks. Report: `output/native/automatic-fitting-20261116-suites.txt`. Catalog validation passed with 694 stable IDs.
- Save/reopen passed five checks for Start/End attachments, current output, exact output fingerprints, absence of retired settings and repeatable regeneration. Report: `output/native/automatic-fitting-20261116-reopen.txt`.
- Focused checks passed 40 assertions across automatic geometry, CAD lifecycle, landmark correspondence and palette workflows. Report: `output/native/automatic-fitting-20261116-focused.txt`. Old stretch settings require no repair, old output is marked stale and regeneration removes retired settings.
- Native edits and Undo/Redo passed 70 checks. Report: `output/native/events-60d6d5cb6e.txt`.
- The previously extracted ST-68 coordinates generated with no mode setting, two round corner holes, unchanged corner neighbours and valid gap bounds. Report: `output/native/automatic-fitting-20261116-reproduction.txt`. Only the disposable test drawing was written.
- The rebuilt palette was visually inspected. The separate continuous controls are absent and Start/End remain in the normal flow.
- Eight affected catalog variants passed numerical checks: A05 tangent continuation and J07 explicit corner construction. The gallery driver loads the network fitter and keeps J07 as an explicit corner test; NET separately qualifies its connected guides. Report: `output/native/automatic-fitting-20261116-catalog.txt`. Artwork was not regenerated.
- Initial runs exposed an infeasible test extent, unnecessary network dispatch for redundant straight subdivision, two assertions for superseded smooth-join behavior and an incorrectly written migration fixture. These were corrected. A desktop capture initially failed with an invalid handle; the desktop-access retry succeeded.

## Continuous stitching corner protection: 2026-11-16

- Read-only extraction of ST-68 from the reported Redraw drawing reproduced WholeGuide bypassing both 90-degree corners. With the fix, WholeGuide and two picked curve stretches both solve with two round corner holes. Report: `output/native/continuous-corners-20261116-reproduction.txt`.
- Focused geometry passed 20 checks. New assertions cover curved sides feeding protected corners, unchanged corner holes and neighbours with free-span adjustment, protection within picked stretches, the 30-degree grouping boundary and floating-point errors at picked limits. A closed square now retains all four corners.
- All 23 native suites passed 2,143 checks in `output/native/Autostitch-corner-20261116.dwg`. Report: `output/native/continuous-corners-20261116-suites.txt`. Catalog validation passed with 691 stable IDs.
- Native events, save/reopen and visual checks were not repeated for this solver-only fix. The user's working drawing was not edited, regenerated or saved. Existing generated output needs regeneration after reloading the plugin.

## Continuous polyline stitching: 2026-11-16

- All 23 native suites passed 2,138 checks, including 27 new continuous geometry, lifecycle and palette checks. Report: `output/native/continuous-20261116-suites.txt`. Coverage includes short facets, tangent line/arc joins, join-spanning landmarks, closure, retained corners, half-pitch branch neighbours crossing facets, reversed straight continuations, matching, removal, Undo/Redo, rollback and the optional guide layer.
- Native events passed 70 checks, including zero guide reads, marker updates and output scans for an unrelated MOVE. Report: `output/native/events-dd4efe5fbc.txt`. The final solver-only continuation change was covered by the subsequent full suite; the native event bridge was unchanged.
- Scripted Clear/AddStretch saved both picked limits, marked output stale and regenerated 41 holes on an 80-facet curved guide. Report: `output/native/continuous-20261116-picks.txt`. The first end pick excluded the last vertex and correctly retained an infeasible short corner; the revised pick included it. The rebuilt palette and generated curve were visually inspected.
- Save/reopen passed five checks for picked limits, current output, regeneration and whole-guide settings without output. Report: `output/native/continuous-20261116-reopen.txt`. The initial exact comparison differed after decimal serialization in continuous coordinates and lean; all settings agree within the existing $10^{-8}\,\mathrm{mm}$ geometry comparison tolerance (lean uses the same numerical tolerance in radians).
- Catalog validation passed with 683 stable IDs. The independent analytic fit oracle passed 8,215 comparisons; it does not qualify the new mixed-segment numerical search. Palette and event assets rebuilt successfully.
- Early numerical probes exposed AutoLISP list-handling errors and infeasible landmark/branch fixture lengths; these were corrected before the passing runs. Native test drawing: `output/native/Autostitch-continuous-20261116.dwg`. The user's working drawing was not edited or saved.

## Remove generated stitches: 2026-11-16

- Targeted removal and palette checks passed 15 assertions covering Undo/Redo, regeneration, stable IDs, static copies, locked output, rollback, pending connections and matched-copy ownership. Report: `output/native/remove-stitches-20261116-targeted.txt`.
- All 20 native suites passed 2,111 checks. Report: `output/native/remove-stitches-20261116-suites.txt`. Native event checks were not rerun; the event bridge is unchanged from the preceding qualification.
- The palette rebuilt and its new removal control was visually checked. For connected guides it says "Remove connected stitches"; after removal it is disabled and Generate remains available.
- Removal clears the selected stitch line's complete output. Suppressing stitches on an individual connected branch is not implemented. Group highlighting and active-guide selection remain separate outstanding work.

## Targeted native edit updates: 2026-11-16

- All 19 native suites passed 2,096 checks, including the palette, connected guides and matched guides. Report: `output/native/edit-tracking-20261116-suites.txt`.
- Native events passed 70 checks. With 1,000 unrelated lines, an unrelated MOVE performed zero guide reads, marker updates and stitch-content scans. Connected members were read and refreshed once each, junctions resolved once, and edited shared block content fingerprinted once. Report: `output/native/events-657b657304.txt`.
- Moving a connected stitch line to the optional `AUTOSTITCH_GUIDES` layer preserved its output ownership; Undo/Redo restored both source layers. Tracking continued on the dedicated layer. The new palette control was visually checked.
- The palette and event DLL rebuilt. BricsCAD retained its previously loaded DLL, so native validation used the same event source compiled under a separate test assembly name. Restart BricsCAD to load the distributed DLL normally.
- Earlier runs exposed a missing LISP delimiter and a test fixture that did not issue native command events; both were corrected. Another run's Undo encountered wheel-zoom operations instead of ERASE. The final uninterrupted event run passed. Timings in a user's complex pattern drawing were not measured.

## Denser banner quilt: 2026-11-10

- Crossings are 13.5 mm apart; the 6 mm text perimeter is unchanged. Background: 42 guides, 11 blocks, 432 openings and 36 shared junctions; no adjusted gaps.
- Empty-drawing generation and `ast:banner-check` after save/reopen passed, including combined clearance, letter exclusion and frame containment. The 600 by 750 px native export was visually inspected.
- Evidence: `output/native/quilt-density-20261110-build.txt` and `output/native/quilt-density-20261110-reopen.txt`. Production plugin code is unchanged; full plugin suites were not rerun.

## Obverse/reverse stitch lean: 2026-11-10

- All 19 native suites passed 2,096 checks. Coverage includes independent stitch lean, face and travel choices; matched-copy inheritance; input Undo/Redo; legacy defaults; and atomic connected-output migration. Report: `output/native/pitch-method-suites.txt`.
- Reverse-stitch T, five-arm and curved junction checks preserve half-pitch reservations. Older connected output is marked stale until successful regeneration records the junction rule version.
- Save/reopen passed eight matching checks, including reverse lean on both material faces. Report: `output/native/pitch-method-reopen-check.txt`.
- Native edit events passed 61 checks in a fresh drawing, including STRETCH Undo/Redo and callback rollback: `output/native/events-eddb66803a.txt`. An earlier run in the populated full-suite drawing failed STRETCH Undo: `output/native/events-7cd64484de.txt`. The failure did not recur in the fresh drawing; its cause remains unconfirmed.
- A disposable copy of the canonical emblem regenerated all 24 blocks with 1,076 unchanged openings. Three connected blocks required migration. Report: `output/native/pitch-method-emblem.txt`. The 600 px native export and rebuilt palette were visually inspected.
- The first palette run failed because OpenDCL retained the older control layout. Versioned loading now replaces that cached palette; the complete suite passed afterward. Initial report: `output/native/pitch-method-first-suites.txt`.
- Catalog validation passed with 630 stable IDs; the independent fit oracle passed 8,215 comparisons. The palette rebuilt. The normal build could not overwrite the loaded, unchanged event DLL; compilation to scratch passed.

## Half-pitch branching: 2026-11-10

- All 19 native suites passed 2,046 checks; native editing events and Undo/Redo passed 61 checks.
- Every arm at a branching junction reserves a half-pitch chord neighbour. Straight and curved shared-midpoint cases, mixed pitches, selection order, short-span rejection and clearance pass. Exact tangent endpoints are retained without widening the join tolerance; outside-tolerance near misses stay disconnected.
- Emblem, banner and fill drawings regenerated, saved and reopened. Every saved opening matches a fresh solution from the final solver: 1,076 emblem openings across 24 blocks, 1,220 banner openings across 133 blocks and 979 fill openings across 36 blocks. Separate decorative dots are excluded from these block comparisons.
- Emblem: 580 lettering openings, 496 ring openings and one dot. Banner: 612 lettering openings, 404 flow openings, 204 background openings and one dot. Quilt: 352 openings; maze: 82, including seven shared holes. Circle and flow specimens retain 220 and 325 openings.
- Short artwork approaches and connected fill free ends were adjusted to fit the new reservations. All required clear bands and nominal fill spacing pass. Canonical previews were inspected at their published sizes.
- Diagram, counter-example and emblem storyboard checks pass. The independent fit oracle passes 8,215 cases; the catalog validates 609 stable IDs. Obsolete junction alternatives and the replaced model scene were removed; post-cleanup link and build-lifecycle checks pass.
- Earlier runs exposed stale fixture lengths/counts and the tangent endpoint defect, now corrected. Marker snap checks failed while BricsCAD was minimized and passed with its viewport restored. Final native report: `output/native/half-pitch-suites.txt`; event report: `output/native/events-e413759c56.txt`.
- Saved-output comparisons: `output/native/half-pitch-{emblem,banner,fills}-fidelity.txt`. Reopen checks use the same prefix with `-reopen.txt`. Canonical drawings and reproduction commands: [demo.md](../examples/demo.md).

## Stitched banner: 2026-11-08

- `ASTBANNERDEMO`: 19 lettering guides in 16 blocks, 604 lettering openings; 104 fill guides with 404 openings; one round question-mark dot. Page: $160\times256\,\mathrm{mm}$.
- The diamond background adds 41 guides in 15 blocks, 467 openings and 26 shared junctions. Fifteen background gaps are adjusted. Text-to-background clearance is at least $6\,\mathrm{mm}$; all background holes stay inside the frame and outside letter interiors.
- Both script rows share a scale. The two a bowls are full circles with radius $10.08\,\mathrm{mm}$; no lettering stroke intersects them. The e spine follows the script slant; l loops start at their junctions, without low entry strokes. The can artwork is unchanged (231 exported elements match).
- All guides use $2.7\,\mathrm{mm}$ pitch. Fill gaps remain nominal; every fragment belongs to the shared arc field with $3\,\mathrm{mm}$ row spacing. Short complete stitches fill the tapered Y arms; O's counter stays empty.
- Combined clearance and a $3\,\mathrm{mm}$ hole-to-hole clear band pass. Fill clipping uses a $3.75\,\mathrm{mm}$ inset to allow for outline slit footprints.
- Native generation and save/reopen checked; actual output inspected at $600\times960$ px. Evidence: `output/native/banner-diamond-check.txt` and `banner-diamond-reopen.txt`.
- Core solver unchanged; full plugin suites were not rerun.

## Stitched emblem: 2026-11-08

- `ASTEMBLEMDEMO` reproduces the finished drawing from an empty DWG. The existing lettering shapes fit without their obsolete circle landmarks.
- Fifteen lettering guides and 11 circle arcs produce 23 stitch blocks: 521 lettering openings, 444 circle openings and one separate round dot.
- Circle fragments use nominal pitch. Three short remnants are omitted; retained arcs have at least three nominal gaps.
- Combined clearance and a $6\,\mathrm{mm}$ clear band between circle holes and lettering holes pass. Closed letter interiors are excluded from the circular stitching.
- Actual CAD output inspected at $600\times600$ px. Save/reopen retains current output and zero landmarks. Evidence: `output/native/emblem-reproduction.txt` and `emblem-reopen-check.txt`.
- Core solver unchanged; the full plugin suite was not rerun.

## Compact fills: 2026-11-08

- Eighteen focused native fill checks pass: concentric circles, quilt, branching maze and flow, including clearance, gap bounds and expected failures.
- Maze: $36\times30\,\mathrm{mm}$, $6\,\mathrm{mm}$ corridors, 77 openings, seven shared junction holes, no adjusted gaps. Independent source audit confirms that all 30 passage cells remain connected.
- Saved fill drawing reopened with 58 guides, 36 output blocks, no read failures and no stale output; all four named views remain.
- Concentric circles: five closed guides, $9\,\mathrm{mm}$ inner radius, $6\,\mathrm{mm}$ radial spacing, 220 openings and ten diameter landmarks; adjusted gaps match across opposite halves.
- Flow: 25 rows, 325 openings and 300 nominal gaps; free ends trimmed equally. Quilt geometry is unchanged.
- Evidence: `output/native/circle-landmarks-build.txt`, `maze-simple-build.txt`, `maze-simple-connectivity.json`, `circle-landmarks-reopen-check.txt`. Actual stitched previews and canonical drawings: [demo.md](../examples/demo.md).
- Catalog validation passes with 572 stable IDs. Use the saved drawing for routine review.
- Production plugin code is unchanged. Native recipe checks exercise the production solver; the full plugin suite was not rerun for these artwork changes.

## Matched guides and lettering specimen: 2026-11-07

- Focused native suites: 52 palette, 31 matching lifecycle and seven connected matching checks passed (90 total).
- New checks cover stale pitch drafts on children, restoring displaced child output from the source, and keeping the source selectable when a child leaves the drawing plane.
- Catalog: 548 stable IDs validated. The full suite was not rerun for this change.

## Spacing labels and linked IDs: 2026-11-07

- All 18 native suites passed 2,014 checks. Matching save/reopen passed seven checks.
- Display checks cover smaller text centred on straight and curved guides, two decimal places, reversal and inch drawings.
- Naming checks cover letter rollover, matching block/boxed IDs, migration, collision avoidance and stable sibling names after unlinking.
- Catalog: 542 stable IDs validated. Four matching assertions failed in an earlier session; they passed after restart, in an isolated diagnostic, the original test sequence and the complete suite. The initial cause remains unconfirmed.

## Matching pieces and face views: 2026-11-07

- All 18 native suites passed 2,007 checks, including 488 exact-mapping checks, 31 matching lifecycle/connected-piece checks and 47 palette checks.
- Matching save/reopen passed seven checks: stable IDs, both faces, regeneration and missing-copy repair.
- Native MOVE, STRETCH, ERASE, callback rollback and Undo/Redo passed 61 checks.
- Inspected the palette and adjusted-spacing labels in BricsCAD. The example drawing includes straight and curved matching pieces and a connected corner with a landmark.
- Catalog: 535 stable IDs validated. Mapping uses the existing solver unchanged; the gallery and arithmetic oracle were not rerun.
- An initial closed-loop comparison failed on floating-point error when reconstructing slit lengths from DWG endpoints. The CAD comparison now allows $10^{-7}\,\mathrm{mm}$ in position and $10^{-8}\,\mathrm{mm}$ in slit length; production geometry tolerances are unchanged.

## Shallow junction boundaries: 2026-11-07

- Geometry: 1,135 checks passed, including 91 new shallow-curve and boundary checks.
- Connected geometry: 62 checks passed, including 16 new mixed-corner and T/X checks.
- Visual gallery: 104 fixtures, 112 native solver runs and 1,702 checks passed. J07–J10 include independently calculated expectations.
- Catalog: 432 stable IDs validated. Production code is unchanged; CAD lifecycle and palette suites were not rerun for this test-only change.

## Guide connections and corner allowance: 2026-11-07

- All 15 native suites passed 1,348 checks, including 19 deferred-connection checks and the reported shallow corner at a $3\,\mathrm{mm}$ pitch.
- Save/reopen passed 12 checks for pending connections, retained output, shared IDs and deleted-primary repair.
- Native MOVE, STRETCH, ERASE, callback rollback and Undo/Redo passed 61 checks.
- The geometry gallery passed all 88 fixtures: 96 solver runs and 1,284 checks.
- The canonical catalog validates with 409 stable IDs. `GUIDE-REOPEN` describes the saved-drawing check.

## Three output layers: 2026-11-07

- The 13 non-display native suites passed 1,273 checks. The display suite passed all 42 checks after correcting its new plot-flag assertion.
- A legacy-drawing merge passed eight checks: geometry/style preservation, removal of both old layers, nonprinting UI, Undo/Redo and regeneration.
- The canonical catalog validates with 376 stable IDs.

## Stitch IDs and palette: 2026-11-07

- All 14 native suites passed: 1,313 checks. After the final connected-label refresh, the seven affected suites passed again: 159 checks, including the added migration case.
- Native edit events and Undo/Redo passed 61 checks after that final change.
- Checked the pitch field and equal-width Set start / Set end / Reverse buttons in BricsCAD. The test catalog validates with 375 stable IDs.

## Cleanup verification: 2026-11-07

Rerun after the runtime cleanup and test-catalog migration in `Autostitch-cleanup-tests.dwg`.

| Check | Passed |
| --- | ---: |
| Geometry: routes, straight/curved corners, reversal, transforms, closure, ranges and clearance | 1,035 |
| Connected geometry: corners, T/X, roots and normalization | 43 |
| DWG generation, rollback, lifecycle, attachments and ranges | 59 |
| Connected-set merge/split, copies and missing sources | 39 |
| Markers, shared boxed IDs, snaps and rollback | 54 |
| Native COPY and model/paper-space ownership | 5 |
| Drawing style, thread, `I` marks, fills and virtual slits | 41 |
| Palette, endpoints, IDs, pitch, landmarks and output restore | 21 |
| Native edit events and Undo/Redo | 61 |
| Independent native-fit oracle | 540 |

The first seven rows total 1,276 checks across 12 native suites. Palette and events bring the native total to 1,358. Oracle comparisons are separate.

The [axiom audit](AXIOM_AUDIT.md) maps rules to checks and describes the 88 gallery cases. The independent selector also passed 8,215 exhaustive count/block comparisons.

## Earlier manual and saved-drawing checks

Retained evidence from the preceding implementation; these were not repeated for this behavior-preserving cleanup.

- Palette selection, endpoint and landmark snaps, cancellation and snap-setting restoration.
- Set start / Set end / Reverse direction; closed-loop start and disabled end.
- ConnectAll, T/circle-line junctions, disconnect and missing-source repair.
- Generate saves pitch/output in one Undo step and restores displaced output.
- Switching drawings cannot apply another drawing's displayed inputs.
- Save/reopen, complete-set copies, deleted-primary recovery and standalone package loading.
- Fourteen demo blocks from 19 guides: all current, with one boxed ID per block. Marker update preserved guide geometry, settings and landmarks.
- The 18-control palette and curved-guide boxed label were inspected in BricsCAD.

## Run

Choose checks using [the testing rules](../AGENTS.md#process). The commands below include full-suite runs; they are not required for every change. Use scripts for native checks and read their completed reports.

Emblem and "can you really?" are excluded from routine and release plugin testing. Their earlier checks above are historical evidence, not requirements to repeat. Check those artworks only when changing them or explicitly asked.

Catalog and independent arithmetic:

```powershell
node tests/validate-cases.mjs
node tests/fit-oracle.mjs
node tests/build-native-oracle.mjs
```

With a saved disposable `output/native/Autostitch-native.dwg` open in the existing BricsCAD process, keep the window restored for viewport-dependent snap checks:

```powershell
./tests/run-suites.ps1 -IncludeUi
./tests/run-events.ps1
./tests/run-native.ps1 -ScriptPath ./output/native/geometry-oracle.lsp
Get-Content ./output/native/geometry-oracle.txt
```

Use `-Suite` to select catalog IDs; palette suites load their UI automatically:

```powershell
./tests/run-suites.ps1 -List
./tests/run-suites.ps1 -Suite GEO,NET,CONTINUOUS
./tests/run-suites.ps1 -Suite MAP,MATCH,MATCHNET
./tests/run-suites.ps1 -Suite UI
```

Choose by changed behavior:

| Change | Starting selection | Expand when |
| --- | --- | --- |
| Fitting, range or pitch | GEO; NET/CONTINUOUS if their shared path changes | CAD inputs/output behavior also changes |
| Matching transforms | MAP | MATCH/MATCHNET for persistence or family generation |
| Palette input | UI | Relevant geometry suite if input semantics change |
| Drawing ownership or rollback | Relevant CAD/lifecycle suite | Full suite for shared persistence/transaction changes |
| Display/markers | DISPLAY or MARK | UI if picking or selection changes |
| Fill recipes | FILL-NATIVE | Shared solver changes |
| Native edit bridge | Separate event runner | Shared persistence changes |
| Documentation only | References and consistency | No CAD run |

Omit `-Suite` for all non-palette suites; add `-IncludeUi` for a full run. Release validation also uses the separate event and reopen workflows. Run the [gallery checks](AXIOM_AUDIT.md#reproduce) only for affected exported geometry or display. Arithmetic checks are relevant to fitter changes, not every GUI edit.

The runner prints the selected suites and report path. Detailed assertions stay in a uniquely named report. A suite must report a positive executed count, no failures and a successful result. Counts describe execution volume, not confidence or independent coverage.

Use one native runner at a time. The harness refuses drawings outside `output/native`; inspect its completed report as well as the process exit status. Test identities and descriptions belong in [cases.json](cases.json). Geometric limits belong in [limits](../docs/LIMITS.md).
