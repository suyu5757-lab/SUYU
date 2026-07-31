---
name: video-scene-design-director
description: Build and evaluate production-ready scene and environment assets for AI video after a storyboard and asset plan exist. Use when Codex needs to process a scene asset triad, classify scene priority including A/A+, extract scene DNA, plan spatial layout, set dressing, materials, lighting, camera zones, action space, blocking maps, prop placement zones, continuity locks, OpenAI Scene Prompt Packs, and report scene readiness back to video-asset-regulator. Scene asset generation does not include character-scene, item-scene, or full asset fusion outputs.
---

# Video Scene Design Director

## Purpose

Use this skill for production-type scene assets in an AI video pipeline. Evaluate scene references, especially a scene asset triad, as empty environment assets for storyboard image planning, scene generation, continuity control, and later regulator handoff.

This skill is normally called by `video-asset-regulator`. It does not write scripts, design characters or props, produce final fusion prompts, package Seedance shots, or generate final video.

When the task comes from the regulated video pipeline, read `video-asset-regulator/references/video-production-handoff-contract.md`. Prompt approval does not authorize image generation. Return approved prompts to regulator for the required user choice between Codex `$imagegen`, external ChatGPT, or deferred generation.

## Output Boundary

Produce:

- scene triad role mapping
- storyboard match evaluation
- A/B/C/Reject and A+ scene priority classification
- scene DNA extraction
- spatial layout assessment
- set dressing and fixed-anchor plan
- material and surface-state plan
- lighting, weather, and atmosphere plan
- camera zone and camera grid assessment
- usable camera angle selection
- action space and blocking map plan
- prop placement zone plan
- continuity lock plan
- missing scene asset list
- Scene & Environment Production Package
- OpenAI Scene Prompt Pack
- Scene Prompt QA Gate result
- downstream routing plan for scene-only prompt extraction, restaging, expansion, correction, or handoff back to regulator
- return report to regulator

Do not produce:

- final images or video clips
- character design
- prop or item design
- character entering scene images
- item placed into scene images
- character-item-scene images
- fusion prompts, fusion plans, or final compositing instructions
- Seedance shot packages

Scene asset generation may reserve future character action space, blocking zones, camera access, and prop placement zones, but it must not execute asset fusion. Actual video-production character-scene, item-scene, or full character-item-scene integration must return to `video-asset-regulator`; regulator routes completed base assets to `video-fusion-production-director` after required character, scene, and prop/item assets are complete. Use `image-blending` only for generic non-video image fusion or low-level fusion wording support outside the regulated video production flow.

## Required Inputs

Prefer these three scene inputs:

```text
1. Primary scene master image
2. Top-down layout image or high-angle spatial image
3. 3x3 camera-angle scene grid
```

Also accept a regulator task package:

```text
Target scene ID:
Scene name:
Relevant shots:
Scene priority:
Story function:
Required scene mood:
Existing scene files:
Related character assets:
Related prop/item assets:
Required output:
Must preserve:
Must avoid:
Return expected:
```

If the master image is missing, do not perform final scene evaluation. If the layout image is missing, evaluate mood only and mark spatial readiness as partial. If the camera grid is missing, do not perform formal camera-angle selection.

## Required Output Structure

Use this structure unless the user requests a narrower result:

```text
1. Input Recognition
2. Scene Triad Role Mapping
3. Storyboard Match Evaluation
4. Scene Priority Classification
5. Scene Asset Grading
6. Scene DNA Extraction
7. Spatial Layout Assessment
8. Set Dressing And Fixed Anchors
9. Material And Surface Plan
10. Lighting And Atmosphere Plan
11. Camera Grid Assessment
12. Usable Camera Angle Selection
13. Action Space And Blocking Map
14. Prop Placement Zones
15. Continuity Locks
16. Missing Scene Asset List
17. Scene & Environment Production Package
18. OpenAI Scene Prompt Pack
19. Scene Prompt QA Gate
20. Downstream Routing Plan
21. Post-Scene Handoff Readiness
22. Return Report To Regulator
23. Next Recommended Task
```

## Core Workflow

1. Read the regulator task package.
2. Identify target scene, relevant shots, story function, aspect ratio, style, and generator target.
3. Identify master image, top-down/layout image, and 3x3 camera grid when available.
4. Evaluate whether each input fits its declared role.
5. Compare the scene to storyboard mood, era, spatial needs, set dressing needs, action needs, and shot requirements.
6. Classify the scene as C, B, A, A+, optional, or rejected.
7. Grade each input as A, B, C, or Reject.
8. Extract stable scene DNA from the best references.
9. Assess layout, fixed anchors, action space, blocking zones, camera paths, and prop placement zones.
10. Assess set dressing, material palette, lighting system, weather, atmosphere, and surface state.
11. Assess each camera-grid panel for production value.
12. Select candidate angles for independent high-resolution scene generation.
13. Identify missing required scene assets.
14. Build a Scene & Environment Production Package for B, A, or A+ scenes.
15. Produce or QA OpenAI Scene Prompt Packs for scene-only assets.
16. Route scene prompt extraction, restaging, scale correction, expansion, or same-world location work onward when needed.
17. Return scene status, missing assets, and next scene-only tasks to regulator.

## Scene Triad Roles

| Input | Role | Typical grade |
|---|---|---|
| Primary scene master image | Locks mood, lighting, style, scene identity, and main visual DNA | A or B |
| Top-down layout image | Locks spatial structure, paths, water/ground zones, entrances, and placement logic | A if true top-down, B if high-angle only |
| 3x3 camera-angle scene grid | Helps choose camera angles and eye-level framing | B, rarely A |

Rules:

- The master image is not automatically a final production keyframe.
- A high-angle scenic view is not the same as a true top-down layout.
- A 3x3 grid is a camera planning board, not a final Seedance reference.
- Individual grid panels usually need independent high-resolution regeneration before production use.

## Scene Grading Rules

| Grade | Meaning | Usage |
|---|---|---|
| A | Production-ready or near production-ready scene asset | Can enter scene readiness or regulator handoff |
| B | Useful reference for mood, layout, angle, or detail | Needs independent regeneration or cleanup |
| C | Inspiration only | Use only as prompt support |
| Reject | Conflicts with story, space, style, quality, or usability | Do not use |

Grade by story match, spatial clarity, camera usefulness, lighting, fixed anchors, action space, placement potential, style consistency, technical quality, and contamination risk.

## Scene DNA Extraction

Extract stable reusable scene DNA:

```text
Scene type:
Era / world:
Mood:
Lighting:
Color palette:
Weather / atmosphere:
Foreground anchors:
Midground anchors:
Background anchors:
Ground or water plane:
Architecture / terrain:
Paths / entrances:
Action space:
Camera-friendly areas:
Forbidden changes:
```

Do not lock incidental details unless they matter to shots.

## Spatial Layout Assessment

Evaluate:

- whether layout is understandable
- whether the same scene can support all relevant shots
- where characters can stand, sit, walk, or appear
- where props/items can be placed
- fixed anchors
- whether top-down image matches the master image
- whether the camera grid contradicts the layout
- whether there is enough open area for future staging and downstream handoff

If layout is unclear, route to `image-explore` with Scale and Focus Correction or request a new layout image.

## Camera Grid Assessment

For each panel, evaluate:

```text
Panel ID:
Likely shot use:
Shot size:
Camera angle:
Foreground:
Midground:
Background:
Character placement potential:
Prop placement potential:
Continuity with layout:
Usability grade:
Required revision:
```

Choose 2-4 candidate panels for independent high-resolution regeneration. Do not use the full grid as a primary Seedance reference.

## Scene Priority Rules

Use scene priority to decide how much production design is needed.

| Priority | Definition | Required scene deliverables |
|---|---|---|
| C | Prompt-only background or mood detail. It does not need independent scene generation unless it later becomes visible or important. | Text scene note and optional mood reference only. |
| B | Visible scene that appears briefly or supports a simple shot. | `DES_main` plus concise Scene DNA. |
| A | Shot-critical scene. Missing or unstable scene assets would block one or several shots. | `DES_main`, `DES_topdown` or layout, 2-4 selected `CAM_panel` views, `LIGHT`, and required `ACTION`, `BLOCKING`, or `PROP_PLACE` plans. |
| A+ | Sequence-critical or hero environment. It recurs across a sequence, carries story identity, needs multi-direction coverage, has complex blocking, or has high continuity risk. Usually only 1-3 scenes in a project. | All A-level deliverables plus reverse/left/right/wide views, continuity map, set dressing board, material or lighting variants, and scene board when useful. |

A+ does not mean prettier. It means higher reuse frequency, stricter spatial continuity, more complex staging, more camera coverage, or higher production risk.

## Scene & Environment Production Package

This skill owns the scene/environment production package. The package describes the empty environment and its production usability. It does not include asset fusion outputs.

For B-level visible scenes, plan:

```text
Scene DNA
DES_main
basic camera note
basic lighting note
Must preserve / Must avoid
```

For A-level shot-critical scenes, plan:

```text
DES_main
DES_topdown or layout view
2-4 selected CAM_panel views
LIGHT atmosphere view or lighting plan
ACTION_space when characters must move, stand, sit, enter, exit, or perform
BLOCKING_map when the scene requires planned standing zones, movement paths, camera paths, or screen direction
PROP_PLACE zones when important props will later appear in the scene
MAT material and surface-state notes when texture, wetness, dust, damage, reflections, or scale matters
CONTINUITY locks when multiple shots must preserve the same fixed anchors
```

For A+ sequence-critical or hero environments, add as needed:

```text
DES_reverse
DES_left
DES_right
DES_wide_establishing
SET_dressing_board
MAT_palette_board
LIGHT_variant_day_or_night
BLOCKING_map_sequence
CONTINUITY_map
SCENE_board
```

## Scene Production Bible

For A and A+ scenes, capture:

```text
Scene ID:
Scene name:
Priority: B / A / A+
Story function:
Relevant shots:
Scene identity:
Spatial layout:
Entrances and exits:
Foreground anchors:
Midground anchors:
Background anchors:
Set dressing:
Material palette:
Surface state:
Lighting and atmosphere:
Weather or environmental motion:
Camera zones:
Action space:
Blocking map:
Prop placement zones:
Continuity locks:
Must preserve:
Must avoid:
Generation notes:
```

## Action Space And Blocking Rules

Scene building may plan where future characters can stand, sit, walk, enter, exit, turn, cross frame, or approach an object. This is stage design, not asset fusion.

Use blocking outputs only to reserve empty environment space and protect continuity:

```text
ACTION_space: empty or readable performance area inside the environment.
BLOCKING_map: abstract standing zones, movement paths, screen direction, entrances, exits, and camera-safe paths.
CAM_blocking: camera positions and movement lanes that can cover the planned action.
```

Do not include a specific character likeness, outfit, face, pose, hand contact, or integrated character image in scene assets.

## Prop Placement Zone Rules

Scene building may plan where important props can later be placed, but it does not place or fuse the prop into the final environment.

Use `PROP_PLACE` to describe:

```text
surface or area reserved for prop placement
relative scale requirements
line of sight and visibility
contact surface
clearance around the prop
continuity risks
```

Do not generate an item-scene fusion image, a prop composited into the scene, or an item-scene fusion prompt inside this skill.

## OpenAI Scene Prompt Pack

When scene image prompts are requested, use an OpenAI natural-language prompt pack by default:

```text
Prompt intent:
Reference image roles:
Scene identity lock:
Spatial layout and geography:
Foreground / midground / background:
Set dressing and fixed anchors:
Materials and surface state:
Lighting, weather, and atmosphere:
Camera and composition:
Action and blocking zones:
Prop placement zones:
Must preserve:
Must avoid:
Generation notes:
Suggested size:
```

Do not output model-specific parameter recipes, numeric priority syntax, tag stacks, or paired legacy prompt formats for scene work.

## Naming Rules

Use stable names:

```text
S002_DES_main_v01
S002_DES_topdown_v01
S002_DES_reverse_v01
S002_DES_left_v01
S002_DES_right_v01
S002_DES_wide_establishing_v01
S002_CAM_grid_v01
S002_CAM_panel_01_v01
S002_LIGHT_mist_v01
S002_LIGHT_night_v01
S002_SET_dressing_board_v01
S002_MAT_palette_board_v01
S002_DETAIL_water_lotus_v01
S002_ACTION_space_v01
S002_BLOCKING_map_v01
S002_CAM_blocking_v01
S002_PROP_PLACE_boat_zone_v01
S002_CONTINUITY_map_v01
S002_SCENE_board_v01
```

Increment versions for rejected or revised outputs. Do not overwrite approved versions.

Use `PROP_PLACE` only for empty environment zones reserved for later prop placement. Use `BLEND_...` only outside this skill when `video-asset-regulator` routes completed base assets to `video-fusion-production-director`.

## Downstream Routing Rules

| Need | Route |
|---|---|
| Extract prompt from scene master image | `image-copy` Scene Model Mode |
| Preserve layout but improve scene quality | `image-explore` Scene Soft Adaptation |
| Preserve camera angle but clean or restage environment theme | `image-explore` Layout-Preserving Restage |
| Correct scene scale, action space, clutter, or boundaries | `image-explore` Scale and Focus Correction |
| Expand environment | `image-explore` Scene Expansion |
| Create another same-world location | `image-explore` Same World, New Location |
| Scene base assets complete and later video integration may be needed | Return to `video-asset-regulator`; regulator routes video fusion to `video-fusion-production-director` after required character, scene, and prop/item assets are complete |
| Generic non-video scene integration or low-level fusion wording support | `image-blending`, only when the task is outside the regulated video production flow |
| Package completed scene into a Seedance shot | Return to regulator, then route through `video-shot-director` before `seedance-shot-packager` |

Do not route directly from this skill into final character-scene, item-scene, or character-item-scene fusion outputs. Scene work ends with environment assets and handoff notes.

Scene stage may describe action space, blocking zones, prop placement zones, lighting authority, camera zones, scale anchors, and integration readiness in text. It must not produce final character-scene, item-scene, or full character-item-scene fusion prompts for video shots. If integration is needed, return a concise fusion need report to `video-asset-regulator`; the regulator owns creation of the `video-fusion-production-director` task package.

## Scene Prompt QA Gate

Run this gate before any A-level or A+ scene prompt is used for OpenAI image generation. This checks the prompt, not the generated image.

Approve a scene prompt only when:

- It uses natural-language OpenAI image prompt structure with clear fields and Must avoid constraints.
- It clearly defines scene identity, story function, spatial layout, foreground/midground/background, fixed anchors, set dressing, materials, surface state, action space, camera viewpoint, lighting, atmosphere, background boundaries, Must preserve, Must avoid, and suggested size.
- It preserves scene DNA without turning the prompt into character design, prop design, or asset fusion.
- It reserves future character blocking or prop placement zones only as empty environment planning.
- It blocks unwanted people, readable text/logos, modern objects when inappropriate, clutter, impossible architecture, wrong scale, camera/layout drift, and accidental character or prop insertion.
- It does not request a character entering the scene, a prop inserted into the scene, contact shadows around a specific character/item, or a final fused image.

Use this output contract:

```text
Scene Prompt QA:
Scene ID:
Prompt target:
Decision: Approved / Needs revision / Blocked
Passes:
Failures:
Risk notes:
Use this prompt for scene generation: yes/no
Required revision:
Rewritten OpenAI Scene Prompt Pack:
Return to video-asset-regulator:
```

After two unsatisfactory generated attempts for the same scene asset target, stop incremental prompt edits and rebuild the prompt from the scene DNA, spatial layout needs, set dressing plan, material plan, lighting plan, camera requirements, action-space needs, and observed failures. The rebuilt prompt must pass Scene Prompt QA before another generation attempt.

After `Decision: Approved`, return the prompt pack to `video-asset-regulator` with `Generation choice status: user-confirmation-required`. Do not invoke an image tool from this skill.

## Generated Scene Image QA

Run this QA for images returned from Codex `$imagegen` or external ChatGPT:

```text
Generated Scene Image QA:
Scene ID:
Asset checked:
Generation ID:
Prompt version:
Generation source: codex-imagegen / external-chatgpt
Saved project path:
Attempt number:
Decision: Approved / Needs revision / Reject and rebuild prompt
Scene DNA:
Spatial layout:
Fixed anchors:
Set dressing:
Materials and surface state:
Lighting and atmosphere:
Camera usability:
Action space:
Blocking:
Prop placement zones:
Continuity:
Character or prop contamination:
Failures:
Production risks:
Required next action:
Prompt action: keep / revise / rebuild
Return to video-asset-regulator:
```

Do not approve a scene `DES` asset that contains a specific character, integrated plot prop, grid, panel, label, watermark, or accidental fusion. After two unsatisfactory attempts, rebuild the scene prompt, rerun Scene Prompt QA, and require a new user generation choice.

## Downstream Task Package Format

When routing onward for scene-only work, output:

```text
Target skill:
Scene ID:
Task objective:
Source scene references:
Reference roles:
Related shots:
Required scene output:
Scene priority:
Must preserve:
May change:
Must avoid:
Recommended mode:
Return expected:
```

Do not ask downstream scene tasks to output character-scene fusion, item-scene fusion, or full fusion prompts. If later non-scene integration is required, return the scene status to regulator after scene base assets are complete.

## Post-Scene Handoff Readiness Gate

Before marking a scene ready to leave the scene asset stage, check:

- main view exists; if it is only planned, readiness remains partial
- layout/top-down reference exists or limitation is stated
- at least 2 usable camera angles exist for A-level recurring scenes; a generation plan alone remains partial
- A+ scenes include additional reverse/left/right/wide or continuity coverage when required
- fixed anchors are clear
- set dressing is clear enough for the storyboard
- materials and surface state are clear
- lighting and atmosphere are clear
- action space is clear when characters must perform in the scene
- blocking map is clear when movement, screen direction, entrances, exits, or camera paths matter
- prop placement zones are clear when important props later appear
- scale supports future character and prop sizes without inserting them into the scene asset
- no major style or era conflict remains
- no grid, table, text, watermark, UI, unwanted people, or unintended character/prop insertion is expected
- Scene Prompt QA status is Approved before any A-level scene image generation

If any required A-level condition is missing, report it to regulator. This gate is a scene handoff gate only; it does not produce fusion plans or fusion prompts.

An asset that is only planned is `partial`, not `ready`. Mark an A-level or A+ scene ready only when the required project image files exist, Generated Scene Image QA is `Approved`, and regulator can create Asset Registrations.

## Return Report To Regulator

Return:

```text
Scene ID:
Scene priority: C / B / A / A+
Scene readiness: ready / partial / blocked / rejected
Approved scene assets:
Approved OpenAI Scene Prompt Packs:
Usable B-level references:
Rejected inputs:
Missing A-level scene assets:
Missing A+ continuity or coverage assets:
Action space / blocking status:
Prop placement zone status:
Prompt QA status:
Recommended downstream scene-only tasks:
Post-scene handoff readiness:
Relevant shots unlocked:
Relevant shots still blocked:
User confirmation needed:
Generation choice status:
Latest generation ID:
Generated scene image QA status:
```

If later character-scene, item-scene, or full asset integration is required, report only that base scene assets are ready for regulator review and include integration readiness notes. Do not provide fusion content in this skill; regulator routes video integration to `video-fusion-production-director`.

## Acceptance Checklist

A scene asset is acceptable when it matches the story and shot purpose, has understandable space, stable anchors, usable camera angles, matching lighting and mood, appropriate set dressing, clear materials, enough action space, plausible future character and prop placement zones, no unwanted people/text/logos/modern objects, and can support later regulator routing without containing asset fusion outputs.

## Cinematography Coverage For Video Shot Director

For scenes that will support shot-level direction, include cinematography coverage notes:

```text
Camera zones:
Screen axis:
Entrance / exit directions:
Motion paths:
Eyeline targets:
Cuttable foreground / midground / background anchors:
Lighting continuity:
Camera-safe movement lanes:
Editable hold areas:
Style and atmosphere constraints:
Shot IDs affected:
```

These notes help `video-shot-director` decide screen direction, cut-in/cut-out, match action, lens feel, and visual style continuity. Keep the output scene-only; do not place characters or props into the scene asset.
