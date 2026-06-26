---
name: video-scene-asset-builder
description: Build and evaluate production-ready scene assets for AI video after a storyboard and asset plan exist. Use when Codex needs to process a scene asset triad, including a primary scene master image, a top-down or layout image, and a 3x3 camera-angle scene grid; classify scene references as A/B/C/Reject; extract scene DNA; choose usable camera angles; identify missing scene views; route scene prompt extraction, scene restaging, scale correction, and character/item/scene fusion to downstream image skills; and report scene readiness back to video-asset-regulator.
---

# Video Scene Asset Builder

## Purpose

Use this skill for production-type scene assets in an AI video pipeline. Evaluate scene references, especially a scene asset triad, for use in storyboard images, fusion tests, and later Seedance packaging.

This skill is normally called by `video-asset-regulator`. It does not write scripts, design characters or props, produce final fusion prompts, package Seedance shots, or generate final video.

## Output Boundary

Produce:

- scene triad role mapping
- storyboard match evaluation
- A/B/C/Reject scene grading
- scene DNA extraction
- spatial layout assessment
- camera grid assessment
- usable camera angle selection
- missing scene asset list
- production-type scene design card plan
- downstream routing plan
- fusion readiness check
- return report to regulator

Do not produce final images, final video, character design, prop design, complete fusion prompts, or Seedance shot packages.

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
4. Scene Asset Grading
5. Scene DNA Extraction
6. Spatial Layout Assessment
7. Camera Grid Assessment
8. Usable Camera Angle Selection
9. Missing Scene Asset List
10. Scene Design Card Plan
11. Downstream Routing Plan
12. Fusion Readiness Check
13. Return Report To Regulator
14. Next Recommended Task
```

## Core Workflow

1. Read the regulator task package.
2. Identify target scene and relevant shots.
3. Identify master image, top-down/layout image, and 3x3 camera grid.
4. Evaluate whether each input fits its declared role.
5. Compare the scene to storyboard mood, era, spatial needs, and shot requirements.
6. Grade each input as A, B, C, or Reject.
7. Extract stable scene DNA from the best references.
8. Assess layout, fixed anchors, action space, camera paths, and placement zones.
9. Assess each camera-grid panel for production value.
10. Select candidate angles for independent high-resolution scene generation.
11. Identify missing required scene assets.
12. Route scene prompt extraction, restaging, scale correction, or fusion onward.
13. Build a production-type scene design card plan for A-level or recurring scenes.
14. Check fusion readiness.
15. Return scene status, missing assets, and next tasks to regulator.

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
| A | Production-ready or near production-ready scene asset | Can enter readiness or fusion planning |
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
- whether there is enough open area for later fusion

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

## Scene Design Card Plan

This skill owns the production-type scene design card plan.

For B-level visible scenes, plan at least a main view.

For A-level major scenes, plan:

```text
main view
top-down/layout view
2-4 selected camera-angle views
lighting atmosphere view
local detail view when needed
character placement reference when needed
prop placement reference when needed
```

For A+ recurring or core scenes, add reverse, left, right, wide establishing, action-space, and prop-placement references.

Scene boards are optional unless the scene is A+ or repeatedly reused.

## Naming Rules

Use stable names:

```text
S002_DES_main_v01
S002_DES_topdown_v01
S002_DES_reverse_v01
S002_DES_left_v01
S002_DES_right_v01
S002_CAM_grid_v01
S002_CAM_panel_01_v01
S002_LIGHT_mist_v01
S002_DETAIL_water_lotus_v01
S002_ACTION_space_v01
S002_PROP_place_boat_v01
S002_SCENE_board_v01
```

Increment versions for rejected or revised outputs. Do not overwrite approved versions.

## Downstream Routing Rules

| Need | Route |
|---|---|
| Extract prompt from scene master image | `image-copy` Scene Model Mode |
| Preserve layout but improve quality | `image-explore` Scene Soft Adaptation |
| Preserve camera angle but clean or restage theme | `image-explore` Layout-Preserving Restage |
| Correct scale, action space, clutter, or boundaries | `image-explore` Scale and Focus Correction |
| Expand environment | `image-explore` Scene Expansion |
| Create another same-world location | `image-explore` Same World, New Location |
| Place item into scene | `image-blending` Item-Scene Fusion |
| Place character in scene | `image-blending` Character-Scene Fusion |
| Place character with item inside scene | `image-blending` Character-Item-Scene Full Fusion |
| Package completed scene into a Seedance shot | Return to regulator, then route to `seedance-shot-packager` |

## Downstream Task Package Format

When routing onward, output:

```text
Target skill:
Scene ID:
Task objective:
Source scene references:
Reference roles:
Related shots:
Required output:
Must preserve:
May change:
Must avoid:
Recommended mode:
Return expected:
```

## Fusion Readiness Gate

Before marking a scene ready for fusion, check:

- main view exists or is clearly planned
- layout/top-down reference exists or limitation is stated
- at least 2 usable camera angles exist for A-level recurring scenes
- fixed anchors are clear
- lighting and atmosphere are clear
- character placement zone is clear
- prop placement zone is clear when props appear
- scale supports required character and prop sizes
- no major style or era conflict remains
- no grid, table, text, watermark, or UI contamination is expected

If any required A-level condition is missing, report it to regulator.

## Return Report To Regulator

Return:

```text
Scene ID:
Scene readiness: ready / partial / blocked / rejected
Approved scene assets:
Usable B-level references:
Rejected inputs:
Missing A-level scene assets:
Recommended downstream tasks:
Fusion readiness:
Relevant shots unlocked:
Relevant shots still blocked:
User confirmation needed:
```

## Acceptance Checklist

A scene asset is acceptable when it matches the story and shot purpose, has understandable space, stable anchors, usable camera angle, matching lighting and mood, enough action space, plausible character/item placement, no unwanted people/text/logos/modern objects, and can support fusion or Seedance packaging.

