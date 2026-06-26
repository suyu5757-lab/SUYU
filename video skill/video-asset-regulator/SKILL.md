---
name: video-asset-regulator
description: Regulate AI video asset production after script and storyboard work. Use when Codex needs to read a video storyboard handoff, audit existing characters/scenes/props/style/audio assets, classify A/B/C asset priority, identify missing assets, route tasks to downstream skills such as video-scene-asset-builder, image-copy, image-explore, image-blending, and seedance-shot-packager, and summarize asset readiness before storyboard images or Seedance generation.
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
- Storyboard Overview Board Brief when base assets are ready
- Seedance packaging readiness gate
- next action recommendation

Do not produce:

- final images or video clips
- detailed `image-copy`, `image-explore`, or `image-blending` prompts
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
11. Seedance Packaging Readiness
12. Asset Completeness Gate
13. Next Action Recommendation
```

## Core Workflow

1. Read the upstream storyboard handoff.
2. Identify project type, aspect ratio, duration, style, and target generator.
3. Extract required characters, scenes, props/items, style anchors, sound references, and special visual needs.
4. Inspect available project assets when provided or accessible.
5. Match required assets against available assets.
6. Classify each asset as A, B, C, optional, or rejected.
7. Decide whether each asset is ready, missing, substitutable, blocked, or needs user confirmation.
8. Build dependencies by shot or shot group.
9. Route each pending task to the correct downstream skill.
10. Produce concise downstream task packages.
11. When downstream results return, update readiness and dependency status.
12. Prepare a Storyboard Overview Board Brief only after base assets are ready.
13. Route per-shot ready work to `seedance-shot-packager`.
14. End with the smallest next executable task list.

## Asset Classes

| Asset class | Regulator responsibility | Downstream executor |
|---|---|---|
| Character | Track master reference, identity rules, missing views/details | `image-copy`, `image-explore`, optional future character builder |
| Scene | Identify required scenes, request scene triad workflow, track readiness | `video-scene-asset-builder` |
| Prop / Item | Track item identity, missing views, interaction needs | `image-copy`, `image-explore`, `image-blending` |
| Style | Track global visual style, palette, and lighting system | regulator summary or reference |
| Fusion | Decide which fusion tests are required | `image-blending` |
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

B-level assets need at least a clear reference or concise visual spec. Derived crops are allowed only when clarity and resolution are sufficient and the asset is not a core identity anchor.

C-level assets are prompt-only background or mood details. Do not pre-generate them unless they later become visible or important.

Reject assets that conflict with story, style, continuity, safety, geometry, or production use.

## Downstream Routing Rules

| Need | Route to |
|---|---|
| Script, visual rewrite, or storyboard revision | `video-script-storyboard` |
| Scene triad intake, scene evaluation, camera grid, scene readiness | `video-scene-asset-builder` |
| Extract reusable prompt from a character/item/scene image | `image-copy` |
| Modify, expand, restage, correct, or vary an asset prompt | `image-explore` |
| Place character in scene, item in scene, character holding item, or full fusion | `image-blending` |
| Build per-shot Seedance mode, reference mapping, time beats, and risks | `seedance-shot-packager` |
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

Keep task packages concise and executable. Do not include hidden reasoning.

## Video Asset Special Rules

Preserve these rules from the legacy `video-asset-builder`:

1. A-level assets must not be approved from weak crops or incidental composites.
2. Every later Seedance reference must have an explicit role.
3. A storyboard overview board is not a final keyframe or primary Seedance visual reference.
4. Video assets must support multi-shot continuity, not only one attractive image.
5. Scene assets must support camera angles, action space, character placement, and prop placement.
6. Character assets must preserve identity across shots.
7. Prop assets must preserve scale, material, and interaction needs.
8. Fusion tests are required when character, item, and scene must appear together.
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

## Storyboard Overview Board Role

Regulator does not generate the visual storyboard overview board. Prepare the brief after base assets are ready, then the user can send the brief and assets to external ChatGPT.

The returned board may help with shot order, shot size, motion reminders, and asset-to-shot mapping. It must not replace per-shot keyframes or serve as the primary Seedance visual reference.

## Seedance Readiness Gate

Before routing to `seedance-shot-packager`, check:

- required character assets are present
- required scene assets are present
- required prop/item assets are present
- fusion tests are complete if needed
- first/last or multi-frame assets exist when required
- audio plan is clear when sound matters
- no required A-level reference is missing
- references do not conflict
- storyboard overview board is not being treated as the primary visual source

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

