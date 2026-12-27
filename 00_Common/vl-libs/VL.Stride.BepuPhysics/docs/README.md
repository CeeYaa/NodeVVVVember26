# VL.Stride.BepuPhysics

[BepuPhysics v2](https://github.com/bepu/bepuphysics2) rigid body physics for [vvvv gamma](https://vvvv.org),
based on [Stride.BepuPhysics](https://github.com/stride3d/stride/tree/master/sources/engine/Stride.BepuPhysics)
and integrated with the VL.Stride entity system: connect a `Body` or `Static` to an Entity
exactly like a ModelComponent, and physics drives the entity's transform.

## Features

- `Body` (dynamic/kinematic) and `Static` components, category `Stride.Physics.Bepu.Components`, with operations such as Teleport, impulses, velocities, Awaken and Sleep (the engine also puts the bodies that touch the body or are constrained to it to sleep)
- Lock Rotation X/Y/Z: optional pins on `Body` that make the body about ten thousand times harder to turn around a local axis, for example to keep a box upright
- `Body2D`: a body that turns only around Z and keeps its center of mass in the plane Z = 0, for 2D scenes; all body operations, constraints and queries work on it, and a Grabber or TargetPose keeps it in its plane
- `Character` component: a walking, jumping physics character (Move / TryJump / CharacterState); CharacterState also outputs the Ground Normal and the collidable the character is Standing On
- `TargetPose`: moves a kinematic body to a target pose, spread evenly over the physics steps of a frame, so it never overshoots and a moving platform carries bodies also at low frame rates
- `Grabber`: picks up a dynamic body on a ray (for example the mouse ray) and carries it with a spring while Grab is true
- Collider shapes: Box, Sphere, Capsule, Cylinder, Triangle, Mesh (from any Model with CPU accessible mesh data), ConvexHull, Empty, plus ConeCollider and PolygonCollider (a polygon in the XY plane, extruded along Z), both baked into a convex hull
- Runtime hull baking: HullFromModel and HullFromPoints produce the ConvexHullCollider's hull data (single hull, the convex envelope; multi hull decomposition only exists in the Stride editor's asset pipeline)
- Async hull baking: HullFromPoints (Async), HullsFromPointGroups (Async) and HullFromModel (Async) reduce point clouds to their convex hull on a background thread, incl. one hull per point group for per glyph text physics with VL.Stride.Text3d (see below)
- All 30 Bepu constraint types (BallSocket, Hinge, motors, servos, limits, Weld, Area, Volume, ...)
- Runtime constraint access: GetConstraints on a body, GetConstraintBodies, ConstraintInfo, SetConstraintEnabled, spring / motor / servo settings operations, applied force readout (ConstraintForce), plus type specific settings operations for all 30 constraint types
- Queries: RayCast, RayCastPenetrating, SweepCast, SweepCastPenetrating (optionally with a rotating shape via the Angular Velocity pin) and Overlap, with a sphere, box, capsule or cylinder as the query shape, plus per collidable RayCast and RayCastPenetrating variants that test a single body or static
- Per-collidable contact events (started / touching / stopped); each ContactInfo carries point, normal, depth, the estimated Impact Force and the indices of the child shapes that touch
- Trigger volumes: overlap detection without collision response (entered / exited)
- SimulationSettings: gravity, fixed timestep, solver iterations, collision matrix, all live, plus an optional Deterministic pin that makes the multithreaded step repeatable on the same machine
- Several simulations: an optional Simulation Index pin (0 to 7) on Body, Body2D, Character, Static, SimulationUpdate and SimulationSettings, which create a missing simulation (at most 8, never removed); GetSimulation reads the simulation of any index and outputs null for a missing one; SimulationReset takes its simulation through an input instead of an index pin; a collidable only meets the collidables of its own simulation
- Collision filtering: per collidable layer (32 layers, pair matrix) plus collision groups for fine grained rules like chain links ignoring their neighbours
- Per step hooks: the SimulationUpdate node reports every physics step (counts and observables) for frame rate independent forces
- Debug view: the ColliderShapes node builds translucent wireframed shape entities for every collider in the simulation, following the raw physics poses, rendered through the normal pipeline (works with the default SceneWindow). An opt in Instanced mode draws all shapes sharing a mesh in one draw call for very large simulations, fill only, wireframe lines are not supported there. The optional Color By State pin colors the shapes by state: awake, sleeping, kinematic, static
- Diagnostics: the BepuInfo node reports configuration and simulation state, body/static counts and, with a component connected, its attachment chain and pose (both debug nodes in category `Stride.Physics.Bepu.Debug`); the SimulationStats node outputs the numbers of awake and sleeping bodies, statics and solver constraints
- Transform interpolation enabled by default for smooth visuals at any frame rate

### Breaking changes in 0.20.0

- `ConstraintForce`: the outputs `Force Squared` and `Impulse Squared` are renamed to `Force` and
  `Impulse`. The values are the same: the engine always returned the plain magnitude. Patches that
  read the old pins must be relinked.
- `ConvexHullCollider`: the `Mass` pin is now the mass of the whole shape, divided over its hulls.
  Before, the engine added it once per hull, so a collider with 42 hulls weighed 42 times its
  `Mass`. A body with a multi hull collider (for example from `HullsFromPointGroups (Async)`) is
  lighter than before at the same pin value. `ColliderSettings` and `SetColliderSettings` read and
  write the mass of the whole shape too.
- For C# users of the library: `ContactInfo` has three more members (`ImpactForce`,
  `SourceChildIndex`, `OtherChildIndex`), so its constructor and its `Deconstruct` changed. A
  compiled assembly that uses `ContactInfo` must be rebuilt, and a deconstruction into five values
  no longer compiles. More generally, operations and the `Update` methods of nodes have new
  parameters (for example `CharacterState`, `ContactInfo.Split`, the `Update` of `Body`, `Static`,
  `Character`, `SimulationSettings`, `SimulationUpdate` and `ColliderShapes`), and the out
  parameters of `ConstraintForce` are renamed, so C# callers must be rebuilt and adapted.
- `SetTargetPose` operation: it now uses the velocities of Stride 4.4.1. It turns the full rotation
  difference in one step (before: about half of it) and takes the shorter arc, so a patch that
  turns a kinematic body with it every frame now turns about twice as far per step.
- `Character`: the engine code of the character now runs before the calls of the SimulationUpdate
  observers before a step, and after their calls after a step. Before, the order depended on which
  component registered first. A patch that writes the velocity of a character in
  `On Simulation Update` can get a different result.

## Installation

Install the package with Packman, the package manager of vvvv gamma 8.0 (Ctrl+F3). vvvv 8.0
has no `nuget install` step any more: when a document that references the package opens, vvvv
restores the package and its dependencies (Stride.BepuPhysics, BepuPhysics, BepuUtilities) into
the global NuGet cache (`%USERPROFILE%\.nuget\packages`). BepuPhysics only exists as a prerelease
package on nuget.org; the package pins the exact version, so it resolves without further steps.

Pick version 0.20.0 or newer in vvvv 8.0. Version 0.12.0 and older are built for vvvv 7.x and do
not load in vvvv 8.0 (see Compatibility).

## Compatibility

The package rides on the Stride version bundled with vvvv, the pinned
`Stride.BepuPhysics` version must match it exactly (check the About dialog in vvvv).
The packages of vvvv 8.0 only ship `net10.0`, so one package cannot serve vvvv 7.x and 8.0.

| vvvv gamma | Stride     | .NET   | VL.Stride.BepuPhysics |
|------------|------------|--------|-----------------------|
| 7.x        | 4.2.1.2487 | net8.0 | 0.2.0 to 0.12.0 (git tag `v0.12.0`) |
| 8.0        | 4.3.0.2507 | net10.0 | 0.20.0 and up        |

When a new vvvv release updates the bundled Stride version, this package needs a
matching release:

1. Check the Stride version of the new vvvv (About dialog).
2. Bump `StrideVersion` (and `VLVersion` if vvvv changed too) in `Directory.Build.props`. It
   holds plain MSBuild properties; do not name it `Directory.Packages.props`, which vvvv 8.0
   reads for central package versions.
3. Update the exact pins in `deployment/VL.Stride.BepuPhysics.nuspec`: the
   `Stride.BepuPhysics` version and the `BepuPhysics` beta it depends on
   (see the dependency list of the Stride.BepuPhysics package on nuget.org).
   If the .NET version changes too, change the `TargetFramework` and `OutputPath` of
   `src/VL.Stride.BepuPhysics.csproj`, the dependency group of the nuspec, the target framework of
   the test project, and the `PlatformDependency` path in `VL.Stride.BepuPhysics.vl`, and delete
   the old `lib/<framework>` folder: the nuspec packs everything under `lib/`.
4. If the new vvvv version has another install folder, change the default vvvv path in
   `tests/VL.Stride.BepuPhysics.Tests/PackageTests.cs` (`VvvvDir`) and in
   `tools/verify-patches.ps1` (`-VvvvExe`), and the paths that the Testing section names.
5. Rebuild, run the tests and the patch verification (see Testing), bump the package version in the
   nuspec, add a row to this table and release.
6. If the release drops an older vvvv, add a version constraint for the new vvvv to
   `package-constraints.txt` in [vvvv/PublicContent](https://github.com/vvvv/PublicContent)
   (a pull request), so that Packman stops offering the old build.

## Quick start

Open `help/Reference Overview Bepu Physics.vl` for a tour of the package, or browse
the `Stride.Physics.Bepu` category in the node browser. Its subcategories: `Components`
(Body, Body2D, Static, Character, TargetPose, Grabber and their operations), `Colliders`,
`Constraints`, `Events` (ContactEvents, Trigger), `Simulation` (settings, reset, stats, per
step hooks and the scene queries) and `Debug`. Every node has a Reference patch in `help/`, organized in the same
way, including one patch per constraint type.

Basics:
1. Create an Entity (any VL.Stride entity node, e.g. `Box` from `Stride.Models`).
2. Create a `Body` node, connect a `BoxCollider` to its `Colliders` pin group.
3. Connect the Body output to the entity's `Components` input.
4. The entity's transform at attach time is the initial pose, or the `TeleportTo` pose when that
   pin is connected; from then on physics owns it.
   Use `Teleport`/`SetTargetPose`/impulse operation nodes or the `TargetPose` node to move bodies.

Notes:
- A collider shape instance must only be used by **one** collidable (Body, Static or
  Character). Sharing is not rejected, but the shape only tracks one owner, so property
  changes and detachment go to the wrong body.
- A component instance can only be attached to **one** Entity.
- Simulation settings (gravity etc.) apply to one simulation via the `SimulationSettings` node:
  simulation 0 unless its Simulation Index pin says otherwise.
- **Do not wire a matrix into a physics-driven entity's `Transformation` pin**, the entity
  node re-applies it every frame and overrides the physics. Use the Body node's `TeleportTo`
  pin instead: it places the body only when the value changes.
- `Body.ResetPose` (bang) re-teleports a single body to its `TeleportTo` pose and zeroes
  its velocities (it does nothing while `TeleportTo` is unconnected); the
  `SimulationReset` node snapshots and
  restores many bodies at once (auto-captures the first frame with matching bodies,
  `Capture` for a new start state, `Reset` to restore). By default it captures **all**
  bodies; the optional Collision Mask and Collision Group Id pins narrow the capture to
  a layer set and/or group. One `SimulationReset` resets one simulation, the one linked into
  its `Simulation` input: for several simulations use one `SimulationReset` each, fed by
  `GetSimulation` with the index (or by the `SimulationSettings` of that index). When the
  input changes to another simulation, Auto Capture captures the new one; until then,
  `Reset` restores the last capture in its own simulation.
- The simulation starts ticking during vvvv startup, before the render window opens,
  use `SimulationSettings.Enabled` to stage a scene frozen, or bang `Reset` once visible.
- Fast bodies (long drops) can tunnel through thin geometry in `Discrete` mode, set the
  Body's `Continuous Detection` pin to `Continuous` for swept collision.

## Async hull baking

`HullFromPoints (Async)`, `HullsFromPointGroups (Async)` and `HullFromModel (Async)`
run the convex hull computation on a background thread (`In Progress` reports
activity; the last completed hull stays active meanwhile, and rapid input changes are
coalesced into one bake). The baked hull carries only the reduced hull vertices,
typically dozens instead of thousands of mesh vertices, so the hull build the engine
unavoidably runs on the main thread when the collider attaches becomes trivial.

`HullsFromPointGroups (Async)` bakes one hull per point group into a single collider,
made for per glyph text physics: the async mesh nodes of
[VL.Stride.Text3d](https://github.com/bj-rn/VL.Stride.Text3d) (2.4.0 or newer) output
matching `Point Groups`. See `help/Colliders/Reference Async Hull Baking.vl`
(self contained) and the end to end `help/HowTo Physical 3d Text.vl` (needs
VL.Stride.Text3d installed, the package itself does not depend on it).

Notes:
- Degenerate input (fewer than 4 distinct points, or all points in one plane) outputs
  null instead of failing at attach; degenerate groups are skipped.
- Unlike the sync HullFromPoints, the async hulls carry triangle data, so the
  ColliderShapes debug node can draw them.
- MeshCollider has no async variant: the engine cooks the mesh on the main thread at
  attach, proportional to the triangle count, and that cannot be moved off thread.

What runs where:

| Work | Thread |
|---|---|
| Convex hull computation / point reduction | background (private per task BufferPool) |
| HullFromModel GPU readback | main (needs the graphics device) |
| Engine hull build at collider attach | main, unavoidable; trivial with reduced points |
| MeshCollider cook at attach | main, unavoidable; proportional to triangles |
| Collider (re)assign bookkeeping | main |

Measured attach cost (headless, Release, Ryzen 7 PRO 5850U; 42 extruded text glyphs,
21168 raw vertices reduced to 1424 hull points; hull/mesh builds as the engine runs
them at attach):

| Hull build at attach | ms |
|---|---|
| whole-text hull over all 21168 raw vertices (sync path) | 4.3 |
| whole-text hull over 46 reduced points (HullFromPoints (Async)) | 0.15 |
| 42 per-glyph hulls over raw point groups | 14.9 |
| 42 per-glyph hulls over reduced points (HullsFromPointGroups (Async)) | 5.8 |
| Bepu Mesh cook over 7056 triangles (MeshCollider proxy) | 7.5 |

So async baking minimizes but does not eliminate the attach cost: a single reduced
hull attaches for free; per glyph hulls keep a per-hull engine overhead (still well
under a frame, and paid once per completed bake, not per keystroke).

## Development

- Needs the .NET 10 SDK and vvvv gamma 8.0.
- `src/` builds with `dotnet build src\VL.Stride.BepuPhysics.csproj -c Release` into
  `lib/net10.0/`, vvvv loads the DLL from there, so restart vvvv to pick up changes. The DLL and
  its XML docs are committed (clone-and-go package repository), so rebuild before committing
  library changes.
- vvvv finds the checkout as a source package by the name of its folder, so the folder must be
  named `VL.Stride.BepuPhysics`.
- For debugging, create a local `.vscode/launch.json` (not committed) launching
  `vvvv.exe -m --package-repositories <parent of this repo> -o VL.Stride.BepuPhysics.vl`
  (`-m` opens a new instance even when another vvvv runs).
- `src/Internal/BackgroundComputation.cs` (the poll based helper behind the async hull
  nodes) is an intentional copy of `src/Core/BackgroundComputation.cs` in
  [VL.Stride.Text3d](https://github.com/bj-rn/VL.Stride.Text3d): only namespace and
  visibility differ. Duplicating 75 stable lines beats a cross package dependency (or
  a shared micro nuget) that would couple the two packages' releases. When changing
  the helper, change it in both repos; each carries the same semantics tests
  (`BackgroundComputationTests`), so a divergence shows up in whichever suite was not
  updated.

### Tools

- `tools/GenerateConstraintTypeOps.cs` is a C# file based app. It regenerates
  `src/Constraints/ConstraintTypeOperations.cs`, the 60 type specific constraint get and
  set operations, from the constraint node definitions (pin types, defaults and doc texts
  are parsed from the node files). Run it after changing constraint node pins, then
  rebuild:

  ```
  dotnet run tools/GenerateConstraintTypeOps.cs            # rewrites the generated file
  dotnet run tools/GenerateConstraintTypeOps.cs -- --check # writes nothing
  ```

  With `--check` the exit code is 0 when the committed file is up to date, 1 when it is out
  of date and 2 when a constraint node cannot be parsed. The test
  `GeneratorTests.ConstraintTypeOperationsAreUpToDate` runs this check. The generated file
  is committed and marked do not edit by hand.
- `tools/verify-patches.ps1` launches a real vvvv instance for every help patch and
  watches for errors, see Testing below.

## Testing

There are two verification layers:

### 1. Unit tests and headless compile checks (primary)

```
dotnet test tests\VL.Stride.BepuPhysics.Tests
```

`tests/` contains an NUnit project (`net10.0-windows`) with two kinds of tests:

- Unit tests of the library's internal parts (hull baking, rotation lock, Body2D plane
  correction, TargetPose velocities, Grabber math, constraint guard, simulation registry,
  event bridges, ...). Some of them step a real Bepu simulation headlessly. The generator
  check `GeneratorTests.ConstraintTypeOperationsAreUpToDate` runs here too.
- Document compile checks with **VL.TestFramework**: it boots the VL compiler headlessly and
  verifies that the main `.vl` document and every help patch compile without errors. Each
  document runs through the full compiler pipeline (load, NuGet restore, type checking, code
  emission) but nothing is executed, no window opens and no physics steps. This is exactly the
  check that catches a renamed pin breaking some help patch you did not think of.

Before the test build, the test project builds `src/` in Release (the `BuildPackageLibrary`
target), so the tests never run against a stale DLL; this rewrites `lib/net10.0/`. Expect
about a minute for the whole suite. Run it after any C# pin or signature change and after
adding or generating patches. vvvv can stay open while the tests run.

Useful variations:

```
dotnet test tests\VL.Stride.BepuPhysics.Tests --filter "Name~MainDocumentCompiles"   # just the main document
dotnet test tests\VL.Stride.BepuPhysics.Tests --filter "Name~HelpPatchCompiles"      # all help patches
dotnet test tests\VL.Stride.BepuPhysics.Tests --filter "Name~Weld"                   # a specific patch (path is the test name)
dotnet test tests\VL.Stride.BepuPhysics.Tests --filter "FullyQualifiedName!~HelpPatchTests&FullyQualifiedName!~MainDocumentTests"   # unit tests only
dotnet test tests\VL.Stride.BepuPhysics.Tests --logger "console;verbosity=detailed"  # full compiler messages on failure
```

Against a different vvvv installation (PowerShell):

```
$env:VVVV_DIR = "E:\vvvv\vvvv_gamma_8.0"; dotnet test tests\VL.Stride.BepuPhysics.Tests
```

Preconditions of the document checks:

- A local vvvv 8.0 installation. The fixture's default path `D:\vvvv\vvvv_gamma_8.0` matches
  the author's machine; on any other machine set the `VVVV_DIR` environment variable as shown
  above.
- The checkout folder must be named `VL.Stride.BepuPhysics`: the fixture gives the parent
  folder to vvvv as a package repository, and vvvv finds the package by the name of its
  folder. In a git worktree or a renamed clone the document checks fail at setup; run the unit
  tests only there (filter above).
- vvvv restores the NuGet dependencies of the documents (Stride.BepuPhysics, BepuPhysics) into
  the global NuGet cache, so the first run needs access to nuget.org.
- The `help/HowTo Physical 3d Text.vl` check additionally needs VL.Stride.Text3d (2.4.0 or
  newer): a sibling checkout next to this repo, or the version on nuget.org that the patch
  references.

Because of these local requirements the tests are a verification tool for this machine
rather than a CI gate for now.

Important: `TestEnvironmentLoader.Load` is called with `preCompilePackages: true` and that
must stay. Without pre compilation the headless host never loads the runtime assemblies of
referenced packages, and computing imported pin defaults crashes with an
ArgumentNullException in `ImportedParameterPinDefinitionSymbol.GetDefaultValue`
(`Enum.ToObject(null, ...)`) as soon as any referenced assembly declares an enum parameter
default. Importing plain VL.Stride is enough to trigger it, this wrapper is not involved.
With pre compilation the packages are processed like in a regular vvvv startup and all
runtime types resolve.

### 2. Patch verification via vvvv (runtime fallback)

```
powershell -File tools\verify-patches.ps1 [-VvvvExe <path\to\vvvv.exe>] [-Seconds 60]
    [-PackageRepository <folder>] [-Filter <file name wildcard>]
```

Defaults: `-VvvvExe D:\vvvv\vvvv_gamma_8.0\vvvv.exe`, `-Seconds 60`, `-PackageRepository` the
folder that holds the checkout (two levels above the script), `-Filter *` (every help
patch). vvvv finds the package by the name of its folder, so the checkout must be named
`VL.Stride.BepuPhysics`. `-Filter` is matched against the file name of the patch, for
example `-Filter "*Weld*"` verifies only the patches with Weld in the name.

Launches a real vvvv instance for **every patch in `help/`** with `-m` (a new instance, even
when another vvvv runs) and `--log`, and reads the log file that this instance writes in
`Documents\vvvv\gamma` (vvvv 8.0 writes nothing useful to stdout). A patch fails when the log
shows an error (`FAIL`, for example a compile error or a missing package), a runtime exception
(`CRIT`) or the word `Exception`, when vvvv exits early, or when the log does not report the
start of the patch within the time window. After 60 seconds (`-Seconds`) the instance is
killed. Exit code 0 means all patches started and ran clean. Much slower than the compile checks (a minute per patch),
but it exercises what they cannot: the actual runtime, node import, entity attachment,
the lazy Bepu bootstrap and the physics loop. Use it before releases and whenever a
change could break behavior rather than compilation. Note it cannot judge *visual*
correctness, open the help patches yourself to see bodies fall, the pendulum swing, etc.
The `BepuInfo` node (category `Stride.Physics.Bepu.Debug`) helps there: it reports
simulation state, body/static counts, and, with a component connected to its `Collidable`
pin, that component's attachment chain and pose.

## Known engine issues on Stride 4.3

`Stride.BepuPhysics` 4.3.0.2507 (with BepuPhysics 2.5.0-beta.25), the version that vvvv 8.0
ships, has these faults. Each item says what this library does about it.

- **The step cap does not work.** The step loop of `BepuSimulation` runs while
  `stepCount < MaxStepPerFrame || MaxStepPerFrame != -1`: -1 runs no step at all and freezes
  the simulation, and any other value never caps. Stride 4.4.1 corrects it (4.4.0 still has the
  fault). The library: `SimulationSettings` gives the engine `int.MaxValue` for a negative
  `Max Step Per Frame`, so -1 means "no limit" as documented. A positive value has no effect
  until the update to Stride 4.4.1.
- **Friction is divided by the number of contact points.** The engine multiplies the friction
  coefficients of the two collidables, and Bepu then divides the friction of a contact between
  two convex shapes by its number of contact points. A box that rests on a face has four, so it
  slides as if its friction were about a quarter of the product (measured headless with this
  library); a sphere has one contact point and is not affected. The library does nothing about
  it: raise the coefficients to compensate.
- **NaN depths for overlapping extruded hulls.** Thin extruded hulls that overlap (letters from
  `HullsFromPointGroups (Async)`, `PolygonCollider`) can get NaN contact depths and can crash the
  narrow phase. It is reported upstream as
  [bepuphysics2 issue 417](https://github.com/bepu/bepuphysics2/issues/417) for 2.5.0-beta.28
  (Stride 4.4); it was not reproduced with beta.25. The library does nothing about it: if a pile
  of such hulls shows NaN depths, give each piece a `BoxCollider` instead.
- **`BodyComponent.SetTargetPose` turns only half way.** It uses the X, Y and Z of the rotation
  difference as the angular velocity, which is `axis * sin(angle / 2)`, not `axis * angle`: a
  kinematic body turned about 40.5 of 90 degrees in one step (49.5 degrees stayed off). It also
  does not take the shorter arc.
  Stride 4.4.1 corrects it. The library: the `SetTargetPose` operation and the `TargetPose` node
  compute the velocities as Stride 4.4.1 does (`src/Internal/TargetPoseVelocity.cs`). After the
  update to 4.4.1 the one step case can call the engine method again. Also check `TargetPose`
  then: it reads the private field `BepuSimulation._remainingUpdateTime` by reflection to know the
  steps that are left in the frame. That count is exact on 4.3 only because the step cap never
  stops the loop; with a working cap, take the smaller of the remaining steps and
  `MaxStepPerFrame` minus the steps already done.
- **The hulls of a `ConvexHullCollider` are freed on the finalizer thread.** The engine builds
  the hulls of a hull data object from one static `BufferPool` when a collider attaches, on the
  main thread, and the finalizer of its hull cache returns them to the same pool on the finalizer
  thread. `BufferPool` is not thread-safe; a stress test that re-baked hulls often crashed with an
  AccessViolationException. Stride 4.4.3 has the same code. The library: the hull nodes
  (`HullFromPoints`, `HullFromModel`, their Async versions, `HullsFromPointGroups (Async)`,
  `ConvexHullCollider`, `ConeCollider`, `PolygonCollider`) keep the engine's hulls of their hull
  data and free them on the main thread, at the next update of a hull node after the hull data is
  no longer used. Hull data from other sources (Stride assets, your own C# code) is still freed by
  the engine's finalizer. The memory of released hull data stays allocated until a hull node runs
  again.
- **A constraint whose bodies are all kinematic crashes the solver.** The engine lets a body turn
  kinematic while a constraint holds it, and attaches a constraint without looking at
  `Kinematic`. A constraint left with only kinematic bodies is not valid in Bepu: when it is
  removed later, the process crashes with an AccessViolationException. The library keeps such a
  constraint off until one of its bodies turns dynamic: the `Kinematic` pin of `Body` and `Body2D`,
  `SetBodySettings`, the constraint nodes and `SetConstraintEnabled` all go through its
  constraint guard (`src/Internal/ConstraintGuard.cs`). User C# code that sets
  `BodyComponent.Kinematic`, a constraint's `Enabled` or its bodies directly bypasses the guard.
- **A `Character` in zero gravity gets NaN.** Before each step `CharacterComponent` projects its
  velocity on the gravity of the simulation and divides by the squared length of the gravity. With a gravity of (0, 0, 0) that is 0 / 0, the velocity becomes NaN and the character
  is lost. The library does nothing about it: keep a non-zero gravity in a simulation that holds a
  `Character`, or put the zero gravity bodies into another simulation (Simulation Index). Stride
  4.4 rewrote the character (see below).

## Upgrading to Stride 4.4

This section collects what to check and change in this wrapper when moving past the
pinned `Stride.BepuPhysics` 4.3.0.2507. The release steps themselves (version pins,
nuspec, rebuild, verification) are in the Compatibility section above. The deltas below
were first collected by comparing 4.2.1.2487 against the upstream master branch
(stride3d/stride, July 2026). None of them is in 4.3.0.2507: the engine diff from 4.2.1.2487
to 4.3.0.2507 changes no API the wrapper uses. Checked against the tags `releases/4.4.0` to
`releases/4.4.3`: the character rework is in 4.4.0, while the `OverlapInfo` removal and the
`short` `CollisionGroup` are still not in 4.4.3 (they are on master only). Upstream moves on, so
recheck each item at upgrade time. For the engine faults that 4.4.1 corrects, see "Known engine
issues on Stride 4.3" above.

### How to inspect an assembly version

Reflection is the authoritative source, XML docs only show documented members:

1. Create a console project referencing the new `Stride.BepuPhysics` version
   (copy this repo's `NuGet.config` next to it for the package feeds).
2. Load a type, walk `BaseType` up to `EntityComponent` and print properties and
   methods via `GetProperties`/`GetMethods` with `BindingFlags.DeclaredOnly`.
3. Alternatively diff the packages' XML doc files:
   `~/.nuget/packages/stride.bepuphysics/<version>/lib/<framework>/Stride.BepuPhysics.xml`.

### Known API deltas

#### CharacterComponent was reworked (in 4.4.0)

The pinned version is the old, velocity driven character:

| pinned 4.2.1.2487 and 4.3.0.2507 | 4.4.0 to 4.4.3 |
|---|---|
| `CharacterComponent : BodyComponent, ISimulationUpdate, IContactHandler` | split into `CharacterComponentAbstract : BodyComponent, ISimulationUpdate` and `CharacterComponent` on top |
| `Move(Vector3 direction)` sets velocity from direction times `Speed` (direction length scales speed) | `[Obsolete]`, converts to `MoveVector` (a `Vector2` in the body's local space, X = sideways, Y = forward); removed on master (July 2026) |
| `Velocity` property (world space) | still exists but `[Obsolete]`, forwards to `MoveVector` |
| `IsGrounded`, `IsJumping`, `Contacts` | `IsGrounded` and `IsJumping` read from the Bepu character controller; `Contacts` is `[Obsolete]` and no longer filled |
| `JumpForce` | same name (`DataAlias("JumpSpeed")` hints at an even older name, irrelevant for us) |
| fixed internal ground test | new tunables: `MaximumHorizontalForce`, `MaximumVerticalForce`, `SlopeAngle`, `MinimumSupportDepth`, `MinimumSupportContinuationDepth`, `AirControlScale`, `AirControlForceScale`, `LocalUp` |

Wrapper impact when upgrading:
1. The `Move` operation must switch from calling `Move(Vector3)` to writing `MoveVector`,
   including the world space to local space conversion if the wrapper keeps its
   world space movement pin.
2. The Character node can expose the new tunables as pins (slope angle, air control,
   forces, local up).
3. `CharacterState` takes `Ground Normal` and `Standing On` from `Contacts`, which 4.4 no
   longer fills: they need another source (for example a contact handler of the library on
   the character).
4. The 4.3 character code that turns zero gravity into NaN (see "Known engine issues on
   Stride 4.3") is gone in 4.4; check a character in zero gravity again.

#### OverlapInfo was removed (on master, not in 4.4.3)

The pinned `BepuSimulation.Overlap(shape, pose, ICollection<OverlapInfo>, mask)` fills
`OverlapInfo` records carrying `Collidable`, `PenetrationDirection` and
`PenetrationLength`. On master the overlap handlers only collect plain
`CollidableComponent`, the `OverlapInfo` type is gone.

Wrapper impact when upgrading:
1. The `Overlap` node's Output (`Spread<OverlapInfo>`) and the `Split (OverlapInfo)`
   operation lose their data source. Either drop the penetration outputs or check
   whether master offers a replacement API (`OverlapInfoStack` exists up to 4.4.3 as a
   low level variant, check what survived).
2. Remove the `OverlapInfo` forward from `VL.Stride.BepuPhysics.vl`.

#### Unchanged (verified against master, recheck anyway)

- Query methods on `BepuSimulation`: `RayCast`, `RayCastPenetrating`, `SweepCast`,
  `SweepCastPenetrating` have the same shapes and semantics (T values in units of the
  direction's length, the wrapper normalizes).
- `Trigger`/`TriggerDelegate` exist in both, the wrapper no longer uses them (own
  handler with `NoContactResponse => true`).
- The 30 constraint components, collider types, `HitInfo`, `CollisionMask`,
  `InterpolationMode` and the contact event interfaces are structurally the same.
- `BepuSimulation` soft start behavior (`SolverSubStep` boosted by
  `SoftStartSubstepFactor` during the window) is the same on master, the
  SimulationSettings solver pin handling stays valid.

### Notes for the wrapper's own code at upgrade time

- `BepuSettingsBootstrap` mirrors what `BepuConfiguration.NewInstance` does lazily.
  If upstream changes its lazy bootstrap or the warning behavior, adjust or drop the
  bootstrap.
- `ISimulationUpdate` (the interface behind the SimulationUpdate node's internal
  carrier component) is an entity component interface in 4.2.1 and 4.3
  (`IComponent<ISimulationUpdate.SimUpdateProcessor, ISimulationUpdate>` with `Entity`, `Simulation`,
  `SimulationSelector` properties). Registration happens through the entity component
  system, which is why the node attaches a carrier component to a scene entity. Recheck
  the interface shape on the new version.
- `HullFromModel` replicates the engine's internal `ShapeCacheSystem.ExtractMeshBuffers`
  (the system is not public) using the public `AsReadable`/`Copy` mesh helpers from
  `Stride.Graphics`. On master the extraction additionally applies skeleton node
  transforms and offsets indices per mesh, recheck and mirror at upgrade time.
- Runtime VHACD decomposition stays unavailable: the only entry point in 4.2.1 is the
  editor's `HullAssetCompiler` (an `AssetCommand`, not callable at runtime), and 4.3 moved
  the editor-only `HullAsset` out of the package. Recheck
  whether a newer version exposes a runtime API before promising multi hull baking.
- `CollisionGroup` indices are `ushort` in 4.2.1, 4.3 and 4.4.3 but `short` on master. The
  CollisionGroup create operation clamps its int inputs, adjust the clamp range and the
  pin docs at upgrade time.
- `BepuSimulation.ThreadCount` is dead code in 4.2.1, 4.3 AND on master: the property is read
  once in the constructor, where it can only ever hold its initializer value -1, so the
  thread count is always the automatic pick (upstream bug, report candidate). The wrapper
  therefore exposes no ThreadCount pin; BepuInfo reads the real count from the private
  ThreadDispatcher via reflection. If upstream fixes the property, expose it and drop the
  reflection.

### The library's own step lists

Body2D (`PlanarBodyComponent`), TargetPose (`KinematicTargetComponent`) and Character
(`StepListCharacterComponent`) do not use the engine's `ISimulationUpdate` registration. They
join one shared list per simulation (`src/Internal/SimulationStepList.cs`) from `AttachInner`
and `DetachInner` (TargetPose from the Set of its node). The list runs them before each
physics step through `BepuSimulation.NextUpdate()`, and the character also after each step
through `AfterUpdate()`.

Why, in Stride.BepuPhysics 4.3.0.2507:

- `CollidableProcessor` registers a collidable also when it did not attach (an empty collider)
  and never unregisters it. It keeps the registration with the first simulation when the
  simulation changes. On removal it unregisters from the current simulation, so the first one
  keeps a reference.
- For a component that is not a collidable, the engine picks the simulation from the entity of
  the component. This can differ from the simulation of the body (TargetPose).

What to check in a new Stride version:

- Does `CollidableProcessor` register only collidables that attached, and move the registration
  with each attach, detach and change of simulation?
- Can a non-collidable component choose the simulation it is registered with? In 4.3 the
  processor of `ISimulationUpdate` follows a change of simulation (`NotifySimulationChanged`
  calls `RebindSimulation`), but it picks the simulation with the selector and the entity of the
  component itself, not with the body's (`ISimulationUpdate.cs`, `OnComponentAdded`).

If both are yes, `PlanarBodyComponent` and `StepListCharacterComponent` implement
`ISimulationUpdate` (or the engine `CharacterComponent` is used unchanged),
`KinematicTargetComponent` implements `ISimulationUpdate` too (it does not now), and
`SimulationStepList` is removed.

The list schedules its next step after its loop, not before. `AwaitRunner` runs a batch again
after an action threw, and a list that scheduled itself first would then run twice per step.

## License

MIT
