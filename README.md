# AI Video Production Workflow

This repository documents a modular workflow for building AI video assets and preparing shot-level generation packages. The workflow separates script development, asset regulation, downstream image work, scene evaluation, and final video-generation packaging so each stage has a clear responsibility.

## Core Workflow

```text
Idea / story / script
        ->
video-script-storyboard
        ->
video-asset-regulator
        ->
downstream asset skills
        ->
video-asset-regulator readiness review
        ->
seedance-shot-packager
        ->
video generation
```

## Skill Responsibilities

### `video-script-storyboard`

Owns the upstream pre-production stage.

Use it to turn an idea, story, reference, or script into a production-ready storyboard handoff:

- project summary
- visualized script
- character list
- scene list
- prop / item list
- storyboard outline
- detailed storyboard table
- shot risk table
- asset handoff package

This skill should not produce final images, final asset prompts, fusion prompts, or final video-generation packages. Its role is to make the story executable as shots.

### `video-asset-regulator`

Owns asset planning, routing, grading, and readiness control.

Use it after the storyboard handoff exists. It should:

- inspect existing assets
- extract required characters, scenes, props, style anchors, audio needs, and fusion needs
- classify assets as A / B / C / Reject
- identify missing assets
- build shot-to-asset dependencies
- route work to downstream skills
- validate whether a shot or asset group is ready
- decide when work can move to shot packaging

This skill is a regulator, not an executor. It should not generate final images, detailed downstream prompts, final fusion results, or final shot packages. It controls the production rules and accepts or rejects downstream results.

## Video Asset Rules

Video assets are different from ordinary attractive images. The regulator must enforce these rules when routing tasks downstream:

- Assets must serve specific shots, not only look good.
- A-level assets must not be replaced by weak crops, grid panels, or incidental composites.
- Character assets must preserve identity across shots.
- Scene assets must support camera angles, action space, character placement, and prop placement.
- Prop assets must preserve scale, material, structure, and interaction needs.
- Fusion tests are required when character, item, and scene must appear together.
- Every later video-generation reference must have an explicit role.
- Storyboard overview boards are weak planning references, not final keyframes or primary visual references.
- Text, logos, watermarks, grids, tables, and UI artifacts should not contaminate production references.

## Downstream Asset Skills

### `video-scene-asset-builder`

Owns scene triad evaluation and scene readiness.

Typical scene input:

```text
1. Primary scene master image
2. Top-down or high-angle layout image
3. 3x3 camera-angle scene grid
```

It should evaluate:

- whether the master image fits the storyboard
- whether the layout is spatially usable
- whether the camera grid contains useful production angles
- which views need independent high-resolution regeneration
- whether the scene supports characters, props, fusion, and video-generation references

It returns scene readiness, missing scene assets, usable references, and recommended downstream tasks to `video-asset-regulator`.

### `image-copy`

Extracts reusable prompt information from images.

Use it for:

- character prompt extraction
- scene prompt extraction
- prop / item prompt extraction
- style and material description

It should be treated as a prompt extraction tool, not as the final authority on asset readiness.

### `image-explore`

Transforms or improves existing prompt concepts.

Use it for:

- character variants or corrections
- prop variations or clean design sheets
- scene restaging, expansion, scale correction, and camera-angle changes

When called from `video-asset-regulator`, it must follow video-specific constraints such as target shots, continuity anchors, required asset level, fusion needs, and forbidden production risks.

### `image-blending`

Combines asset types into coherent production references.

Use it for:

- character-scene fusion
- item-scene fusion
- character-item interaction
- full character-item-scene fusion

Fusion outputs should be reviewed by `video-asset-regulator` before being treated as A-level references.

## Shot Packaging

### `seedance-shot-packager`

Owns final per-shot video-generation packages after assets are ready.

It should produce:

- selected generation mode
- duration and aspect ratio
- upload reference list
- `@Image`, `@Video`, and `@Audio` role mapping
- time beats
- camera and motion plan
- audio plan
- continuity anchors
- risk points
- fallback split
- final prompt skeleton

It must not approve missing A-level references. If required assets are missing, it should return the blocked state to `video-asset-regulator`.

## Standard Handoff Pattern

Use this pattern when routing a task from the regulator to a downstream skill:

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

For video-specific tasks, include:

```text
Video asset constraints:
- target shot(s):
- continuity anchors:
- intended generation reference role:
- required asset level:
- fusion requirement:
- forbidden production risks:
```

## Readiness Gates

Before moving into shot packaging, confirm:

- required character assets are present
- required scene assets are present
- required prop / item assets are present
- required fusion tests are complete
- first / last frames or multi-frame references exist when needed
- audio plan is clear when sound matters
- references do not conflict
- no required A-level asset is missing
- storyboard overview boards are not used as primary visual references

## Recommended Production Order

```text
1. Build or review the storyboard handoff.
2. Run asset regulation and identify missing assets.
3. Evaluate major scenes with the scene asset builder.
4. Extract or improve prompts with image-copy and image-explore.
5. Build fusion references with image-blending.
6. Return all results to the regulator for readiness review.
7. Prepare optional storyboard overview board briefs after base assets are ready.
8. Package ready shots with seedance-shot-packager.
9. Generate video clips and review failures against the readiness gates.
```
