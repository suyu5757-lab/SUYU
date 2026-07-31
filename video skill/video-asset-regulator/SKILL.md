---
name: video-asset-regulator
description: Regulate AI video asset production after script and storyboard work. Use when Codex needs to audit characters, scenes, props, style, audio, prompts, generated images, fusion references, and shot readiness; enforce user choice between Codex imagegen, external ChatGPT generation, or deferred generation; route work across video production skills; and preserve the mandatory video-shot-director step before Seedance packaging.
---

# Video Asset Regulator

## Purpose

Use this skill as the main controller for AI video asset production after `video-script-storyboard` has produced a storyboard handoff. Audit the current project assets, classify required assets, identify gaps, route work to downstream skills, and summarize readiness.

This skill is a regulator, not an executor. It does not generate final images, videos, fusion prompts, or Seedance packages directly.

## Output Boundary

Produce:

- upstream handoff summary
- existing asset inventory
- required asset extraction
- A/B/C/Reject priority classification
- missing asset register
- asset dependency table
- downstream routing plan
- downstream task packages
- user generation choice gates
- Codex imagegen or external ChatGPT generation packages after user approval
- generated-asset QA routing and asset registration
- Storyboard Overview Board Brief when base assets are ready
- Fusion Production Gate before BLEND work
- Seedance packaging readiness gate
- next action recommendation

Do not produce:

- final images or video clips
- detailed `image-copy`, `image-explore`, `image-blending`, or `video-fusion-production-director` prompts
- scene triad evaluations
- final per-shot Seedance packages

Route those tasks to downstream skills.

## Required Inputs

Prefer a storyboard handoff from `video-script-storyboard`:

```text
Project Summary
Visualized Script
Character List
Scene List
Prop / Item List
Storyboard Outline
Detailed Storyboard Table
Shot Risk Table
Asset Handoff Package
Storyboard Overview Board Brief, when available
```

Also accept current project files, existing character boards, scene images, prop sheets, fusion tests, audio references, video tests, and visual storyboard overview boards.

If no storyboard handoff exists, recommend using `video-script-storyboard` first or clearly mark the result as provisional.

## Required Output Structure

Use this default structure unless the user asks for a narrower result:

```text
1. Input Recognition
2. Upstream Handoff Summary
3. Existing Asset Inventory
4. Asset Extraction Master Table
5. Asset Priority Classification
6. Missing Asset Register
7. Asset Dependency Table
8. Downstream Routing Plan
9. Production Task Queue
10. Storyboard Overview Board Brief, when assets are ready
11. User Generation Choice Gate, when a prompt is approved
12. Seedance Packaging Readiness
13. Asset Completeness Gate
14. Next Action Recommendation
```

## Core Workflow

1. Read the upstream storyboard handoff.
2. Identify project type, aspect ratio, duration, style, and target generator.
3. Extract required characters, scenes, props/items, style anchors, sound references, and special visual needs. For scenes, extract production-design needs including layout, set dressing, material palette, lighting, camera zones, action space, blocking, prop placement zones, and continuity locks.
4. Inspect available project assets when provided or accessible.
5. Match required assets against available assets.
6. Classify each asset as A, B, C, optional, or rejected.
7. Decide whether each asset is ready, missing, substitutable, blocked, or needs user confirmation.
8. Build dependencies by shot or shot group.
9. Route each pending task to the correct downstream skill.
10. Produce concise downstream task packages.
11. When downstream results return, update readiness and dependency status.
12. Prepare a Storyboard Overview Board Brief only after base assets are ready.
13. Route required video fusion work to `video-fusion-production-director` only after character, scene, and prop/item base assets are ready.
14. Route shot-ready work to `video-shot-director` after required assets, fusion packages, or keyframe references are ready.
15. Route platform-ready work to `seedance-shot-packager` after `video-shot-director` returns a ready per-shot generation package.
16. End with the smallest next executable task list.

## Shared Handoff Contract

Read `references/video-production-handoff-contract.md` whenever routing a production task, receiving a prompt QA result, asking the user to choose a generation path, registering a generated asset, routing fusion, or preparing a shot-director handoff.

The regulator is the only production controller and asset readiness registrar. Domain skills own design and QA. `imagegen` or external ChatGPT may execute an approved prompt, but neither execution source approves the asset.

## Asset Classes

| Asset class | Regulator responsibility | Downstream executor |
|---|---|---|
| Character | Track clean character design masters, identity rules, missing design views/details, continuity locks, and character readiness. Do not request lifestyle or shot `REF` images as character-design-stage outputs. | `video-character-design-director` |
| Scene | Identify required scenes, extract scene production package requirements, track scene DNA, layout, set dressing, materials, lighting, camera zones, action space, blocking, prop placement zones, continuity locks, OpenAI Scene Prompt QA status, and scene readiness. Scene asset generation does not include asset fusion outputs. | `video-scene-design-director` |
| Prop / Item | Track item identity, missing views, interaction needs, production design readiness, and fusion needs | `video-prop-design-director`, `image-copy`, `image-explore` |
| Style | Track global visual style, palette, and lighting system | regulator summary or reference |
| Fusion | Decide which video fusion tests, keyframe prompts, first/last frame references, and Seedance-ready relationship references are required. Route video production fusion only after base character, scene, and prop/item assets are complete. | `video-fusion-production-director` |
| Seedance package | Decide when a shot is ready for packaging | `seedance-shot-packager` |
| Storyboard overview board | Prepare brief and evaluate returned board | external ChatGPT for generation, regulator for review |
| Audio reference | Track music, sound design, foley, and mood needs | `seedance-shot-packager` for mapping |

## Priority Rules

A-level assets must be independently generated, approved, or clearly authorized. Do not approve random crops, low-resolution grid panels, or weak composites as final A-level production assets.

A-level examples:

- main character identity
- major recurring scenes
- plot-driving props
- props shown in close-up
- signature costumes
- first/last frames required for controlled motion
- key Seedance references
- fusion tests needed for believable shots

For character identity, require concrete face imperfection choices before character prompt approval. Do not accept vague "realistic face" or "natural imperfections" wording by itself. Each main or recurring character should specify subtle, story-appropriate details such as mild dark circles, slight under-eye bags, small freckles, one or two tiny moles, uneven skin tone, visible pores, faint acne marks, asymmetrical eyelids, a slightly uneven mouth corner, a softer jawline, or a tired brow. The imperfections must support recognizability and realism without turning into caricature, medical diagnosis, or excessive uglification.

For character identity, distinguish clean design assets from story references:

```text
DES assets: clean white, off-white, or neutral light gray background; used for identity, outfit, necessary alternate views, expression, and reusable continuity.
REF assets: lifestyle, mood, or shot-specific images with real backgrounds; used for scene feeling, pose, lighting, or story context only.
```

Do not mark a scene-like character image as `C001_DES_master_v01`. Rename or classify it as `C001_REF_...` unless it is isolated on a neutral design background.

`REF` images are not generated inside the character asset stage. They may be inventoried as existing references or planned later as shot, scene, fusion, storyboard, or Seedance references, but the character-design output list should only request clean character design assets such as `DES`, `FACE`, `EXPR`, `COSTUME`, and `DETAIL`. Do not request `DES_three_quarter` or pose/action sheets by default; their reference value is usually too low for the generation cost.

B-level assets need at least a clear reference or concise visual spec. Derived crops are allowed only when clarity and resolution are sufficient and the asset is not a core identity anchor.

C-level assets are prompt-only background or mood details. Do not pre-generate them unless they later become visible or important.

Reject assets that conflict with story, style, continuity, safety, geometry, or production use.

## Downstream Routing Rules

| Need | Route to |
|---|---|
| Script, visual rewrite, or storyboard revision | `video-script-storyboard` |
| Character asset design, character bible, costume breakdown, expression/action planning, turnaround planning, OpenAI Image Prompt Pack production, or character readiness | `video-character-design-director` |
| Scene triad intake, scene evaluation, Scene & Environment Production Package, OpenAI Scene Prompt QA, camera grid, action space, blocking map, prop placement zones, continuity locks, and scene readiness | `video-scene-design-director` |
| Prop/item design bible, object identity locks, silhouette/structure/material/scale rules, required view/state planning, prop prompt packs, Prop Prompt QA Gate, interaction planning, and prop readiness audit | `video-prop-design-director` |
| Extract reusable prompt from a character/item/scene image | `image-copy` |
| Modify, expand, restage, correct, or vary an asset prompt | `image-explore` |
| Video-ready character-scene, character-item, item-scene, or full character-item-scene fusion; keyframe, first-last frame, multi-frame, or Seedance relationship reference planning | `video-fusion-production-director` |
| Generic non-video OpenAI image fusion prompt support outside this regulated video pipeline | `image-blending` |
| Shot-level directing, visual style authority, cinematic continuity, per-shot generation package, generated video QA, edit handoff, retry/split decision | `video-shot-director` |
| Build final per-shot Seedance mode, reference mapping, time beats, and platform package after `video-shot-director` returns a ready shot package | `seedance-shot-packager` |
| Generate visual storyboard overview board image | external ChatGPT by user, not Codex by default |

## Downstream Task Package Format

When routing downstream, output:

```text
Target skill:
Task objective:
Source assets:
Relevant shots:
Asset priority:
Required output:
Must preserve:
Must avoid:
Dependencies:
Return expected:
```

For scene tasks, include these additional fields when relevant:

```text
Scene ID:
Story function:
Environment priority: C / B / A / A+
Required scene views:
Set dressing needs:
Material and surface needs:
Lighting / atmosphere needs:
Action space needs:
Blocking needs:
Prop placement zone needs:
Continuity lock needs:
Seedance scene risk:
OpenAI Scene Prompt QA status:
```

Scene task packages must request environment assets only. Do not request character-scene fusion, item-scene fusion, full asset fusion, or fusion prompts as scene deliverables. If later video fusion is needed, schedule it through `video-fusion-production-director` only after required character, scene, and prop/item base assets are complete.

For A-level prop/item prompt work, require `video-prop-design-director` to return `Decision: Approved`, `Decision: Needs revision`, or `Decision: Blocked`. Prompt approval does not authorize generation. If the prompt needs revision, do not use the old prompt; route the rewritten prompt pack back through QA.
For video fusion work, route through `video-fusion-production-director` with this task package shape:

```text
Target skill: video-fusion-production-director
Fusion ID:
Fusion module:
Relevant shot IDs:
Source character assets:
Source prop/item assets:
Source scene assets:
Reference roles:
Shot objective:
Character action:
Prop/item interaction:
Scene placement:
Camera and crop:
Lighting authority:
Scale chain:
Motion continuity need:
Required output:
Seedance reference role:
Shot usage role: keyframe / first frame / last frame / multi-frame reference / action bridge / edit bridge / weak planning reference
Must preserve:
Must avoid:
Dependencies:
Return expected:
```

Only route `BLEND_...` work after required base assets are ready. Require `video-fusion-production-director` to run Pre-Output Fusion Self-Check and Fusion Prompt QA before a fusion prompt is used for keyframe generation. When generated fusion images return, require Generated Fusion Image QA. If the same fusion target fails twice, require a rebuilt prompt from source locks and observed failures before another attempt.


Keep task packages concise and executable. Do not include hidden reasoning.

## User Generation Choice Gate

After a character, scene, prop, or fusion prompt passes Prompt QA, stop before image generation and ask the user to choose:

```text
1. 使用 Codex 的 $imagegen 现在生成
2. 输出外部 ChatGPT 网页版生成包
3. 暂不生成，仅保留已批准 Prompt
```

Use `Generation choice status: user-confirmation-required` until the user explicitly chooses. Do not invoke `imagegen` without `codex-imagegen-approved`.

When the user selects external ChatGPT, set `external-chatgpt-selected`, output the External ChatGPT Generation Package from the shared contract, and then track the returned package as `external-generation-pending`. When the user defers, set `generation-deferred`; keep the approved prompt, but do not mark the asset ready.

For batches, list every asset ID, target, quantity, and expected call count. User approval applies only to that list. A rebuilt or materially revised prompt requires a new choice.

## Generated Asset Return And Registration

Route generated character images to `video-character-design-director`, scene images to `video-scene-design-director`, prop images to `video-prop-design-director`, and fusion images to `video-fusion-production-director`.

Treat both Codex-generated and externally generated images as `generated-pending-qa`. Register an asset as ready only after the responsible domain skill returns `Decision: Approved`. Record the Asset Registration fields from the shared contract, including generation source, prompt version, QA owner, approved roles, relevant shots, and project path.

## Video Asset Special Rules

Preserve these rules from the legacy `video-asset-builder`:

1. A-level assets must not be approved from weak crops or incidental composites.
2. Every later Seedance reference must have an explicit role.
3. A storyboard overview board is not a final keyframe or primary Seedance visual reference.
4. Video assets must support multi-shot continuity, not only one attractive image.
5. Scene assets must support camera angles, action space, blocking logic, and prop placement zones, but must not include actual character-scene or item-scene fusion outputs.
6. Character assets must preserve identity across shots.
7. Prop assets must preserve scale, material, and interaction needs.
8. Fusion tests are required when character, item, and scene must appear together, but `BLEND_...` work belongs in `video-fusion-production-director` after the required character, scene, and prop/item base assets are complete and is not part of scene asset generation.
9. Exact readable text, signs, UI, and labels should be reserved for post-production unless accepted.
10. If a required A-level asset is missing, stop and report the missing item instead of marking the project ready.

## Asset Completeness Gate

Before advancing to overview-board brief or Seedance packaging, report:

```text
Ready assets:
Missing required A-level assets:
Missing B-level assets:
Optional C-level assets:
Substitutable assets:
User confirmation needed:
Recommended next downstream tasks:
```

Do not proceed if required A-level assets are missing.

Items described as `planned` satisfy planning completeness only. Do not mark an A-level character, scene, prop, or fusion asset `ready`, and do not unlock Fusion Production Gate, until a project file exists, the responsible Generated Image QA returns `Approved`, and regulator records an Asset Registration.

For character assets, include this readiness gate before marking a character ready:

```text
Character Readiness Gate:
- master reference exists; if it is only planned, readiness remains partial
- master reference is a clean design asset on white, off-white, or neutral light gray background
- face identity anchors are defined
- concrete face imperfections are named and preserved when story-appropriate
- hair silhouette anchors are defined
- costume layer breakdown exists
- one canonical full-body design master exists for A-level characters; a plan alone remains partial
- close-up face reference exists for A-level characters; a plan alone remains partial
- side/back missing-view plan exists only when the storyboard needs those angles
- expression range is defined
- action and motion needs are defined in text; do not require a generated pose/action sheet by default
- continuity locks and Must avoid constraints are defined
- lifestyle or shot references are labeled as `REF` and do not replace `DES` assets
- lifestyle or shot `REF` images are not counted as character-design-stage deliverables
```


For scene assets, include this readiness gate before marking a scene ready:

```text
Scene Readiness Gate:
- scene priority is classified as C, B, A, or A+
- A means shot-critical scene; A+ means sequence-critical or hero environment with repeated use, complex blocking, multi-direction coverage, or high continuity risk
- main scene view exists for B/A/A+ scenes; a plan alone remains partial
- layout/top-down exists or the spatial limitation is explicitly stated
- A-level scenes have 2-4 usable camera-angle views; a generation plan alone remains partial
- A+ scenes have added reverse, left, right, wide, continuity map, set dressing board, material/lighting variants, or scene board when required
- scene DNA is defined
- set dressing and fixed anchors are defined
- material palette and surface state are defined
- lighting, weather, and atmosphere are defined
- action space is defined when characters must perform in the scene
- blocking map is defined when movement paths, entrances/exits, screen direction, or camera paths matter
- prop placement zones are defined when important props later appear
- continuity locks are defined for recurring or multi-shot scenes
- OpenAI Scene Prompt QA is Approved before A-level scene image generation
- scene deliverables do not include asset fusion images, fusion prompts, character entering environment, or prop inserted into environment
```

Route missing or uncertain scene readiness work to `video-scene-design-director`.
Route missing or uncertain character readiness work to `video-character-design-director`.

Route missing or uncertain prop/item design readiness work to `video-prop-design-director`. Use `video-prop-design-director` before Seedance packaging for A-level plot-driving props, close-up props, recurring props, or props a character must hold, wear, carry, use, open, activate, break, exchange, or inspect. Treat prop `STATE` and `SCALE` outputs as conditional; request generated state or scale assets only when the storyboard, interaction, or continuity risk requires them. Require A-level prop prompts to pass the `video-prop-design-director` Prop Prompt QA Gate before image generation.

When character image prompts are requested, require an OpenAI Image Prompt Pack from `video-character-design-director`:

```text
Prompt intent:
Reference image roles:
Character identity lock:
Face and expression:
Hair and head silhouette:
Costume and materials:
Body, pose, and action:
Composition and camera:
Lighting and rendering style:
Background or scene context:
Must preserve:
Must avoid:
Generation notes:
```

For `DES_master`, `DES_side`, `DES_back`, face sheets, expression sheets, costume sheets, and detail sheets, require a plain white, off-white, or neutral light gray background. `DES_master` is the canonical full-body design image and replaces a separate front full-body sheet unless the user explicitly asks for both. Do not ask `video-character-design-director` to generate `DES_three_quarter`, pose/action sheets, lifestyle `REF`, or shot `REF` images as part of the character asset package; route shot-specific image needs later through shot planning, fusion, storyboard overview, or Seedance reference preparation when needed.

Require downstream character workflows to use OpenAI natural-language prompt packs with `Must avoid` constraints. Do not request model-specific parameter recipes, numeric priority syntax, tag stacks, or paired legacy prompt formats.

## Storyboard Overview Board Role

Regulator does not generate the visual storyboard overview board. Prepare the brief after base assets are ready, then the user can send the brief and assets to external ChatGPT.

The returned board may help with shot order, shot size, motion reminders, and asset-to-shot mapping. It must not replace per-shot keyframes or serve as the primary Seedance visual reference.

## Seedance Readiness Gate

Before routing to `seedance-shot-packager`, check:

- required character assets are present
- required scene assets are present, including layout, camera coverage, action space, blocking, prop placement zones, continuity locks, and OpenAI Scene Prompt QA status when required by scene priority
- required prop/item assets are present
- required character, scene, and prop/item base assets are complete before any `BLEND_...` fusion test is requested; fusion is not counted as a scene asset deliverable
- required `video-fusion-production-director` packages are complete when character-scene, character-item, item-scene, full fusion, first/last frame, keyframe, or multi-frame relationship references are needed
- required fusion images have passed Generated Fusion Image QA and have Asset Registrations when the shot needs a fusion visual; an approved fusion prompt or completed fusion prompt package alone is insufficient
- fusion tests are complete if needed after base assets are ready
- first/last or multi-frame assets exist when required
- audio plan is clear when sound matters
- no required A-level reference is missing
- references do not conflict
- storyboard overview board is not being treated as the primary visual source

Track sound dependencies explicitly:

```text
Audio status: not-required / supplied / externally-pending / blocked
Audio preparation owner:
Expected return:
```

Do not silently mark required audio ready when no audio production source exists.

## Naming Rules

Regulator owns top-level IDs:

```text
Characters: C001_...
Scenes: S001_...
Props / Items: P001_...
Fusion tests: BLEND_...
Storyboard overview: XMD_STORYBOARD_overview_v01
Per-shot panel reference: SH003_PANEL_ref_v01
Per-shot keyframe: SH003_KEY_lake_reveal_v01
Seedance package: SH003_SEEDANCE_pack_v01
```

Downstream skills may define more specific names, but must not conflict with these IDs.

## Next Step Recommendation

Finish each run with the smallest practical next step: one downstream task, one missing asset group, or one shot group ready for packaging.

## Video Shot Director Handoff

Use `video-shot-director` after asset readiness and before final Seedance packaging. Keep this skill focused on asset readiness; do not write director/cinematography/style/editing packages inside the regulator.

Video Shot Director Readiness Gate:

```text
Storyboard table exists:
Shot IDs are stable:
Required A-level character assets are ready:
Required scene assets are ready:
Required prop/item assets are ready:
Required fusion/keyframe/first-last references are ready or clearly marked missing:
Audio or sound intent is available when sound matters:
No required A-level reference is missing:
Ready to route to video-shot-director: yes/no
```

Regulator to `video-shot-director` task package:

```text
Target skill: video-shot-director
Shot IDs:
Project style:
Storyboard table:
Approved character assets:
Approved scene assets:
Approved prop/item assets:
Approved fusion assets:
First/last frame assets:
Audio references:
Known risks:
Missing or blocked assets:
Required output:
Must preserve:
Must avoid:
Return expected:
```

Recommended routing:

```text
assets ready -> video-shot-director -> seedance-shot-packager
```

Only recommend `seedance-shot-packager` when a `video-shot-director` package already exists. If the user asks for provisional platform packaging, route first to `video-shot-director` for a clearly labeled provisional director package; do not bypass the director.
