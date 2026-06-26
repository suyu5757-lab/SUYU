---
name: seedance-shot-packager
description: Package production-ready per-shot reference bundles for Jimeng / Seedance 2.0 after storyboard and assets are prepared. Use when Codex needs to choose the Seedance mode for a shot, map @Image/@Video/@Audio reference roles, enforce upload limits, define duration, time beats, camera motion, audio plan, continuity anchors, risk points, and fallback splits for image-to-video, General reference, First-last frames, Smart multi-frame, video extension, or video editing workflows.
---

# Seedance Shot Packager

## Purpose

Use this skill to package one shot or a small shot group for Jimeng / Seedance 2.0 after storyboard and assets are prepared. Choose the mode, map references, enforce upload limits, define time beats, and describe risks.

This skill is normally called by `video-asset-regulator`. It does not generate assets, approve missing A-level references, revise the script, or create final videos.

## Output Boundary

Produce:

- per-shot Seedance package
- mode selection
- upload reference list
- @Image / @Video / @Audio role mapping
- duration and aspect ratio
- time beats
- camera and motion plan
- audio plan
- continuity anchors
- risk points
- fallback split
- return report to regulator

Do not produce final images, video clips, scene triad evaluations, fusion prompts, or storyboard overview board images.

## Required Inputs

Prefer a task from `video-asset-regulator`:

```text
Shot ID:
Scene ID:
Duration target:
Aspect ratio:
Storyboard description:
Shot size:
Camera angle:
Camera movement:
Character action:
Audio / sound design:
Approved character assets:
Approved scene assets:
Approved prop/item assets:
Approved fusion assets:
First frame assets, if any:
Last frame assets, if any:
Multi-frame assets, if any:
Audio assets, if any:
Video motion references, if any:
Storyboard overview board role, if any:
Known risks:
Required output:
```

If regulator readiness has not been checked, ask to run `video-asset-regulator` first or mark the package as provisional.

## Required Output Structure

Use this default output:

```text
1. Shot Input Recognition
2. Asset Readiness Check
3. Seedance Mode Decision
4. Duration And Aspect Ratio
5. Upload Reference List
6. Reference Role Mapping
7. Required @ Mentions
8. Time Beats
9. Camera And Motion Plan
10. Audio Plan
11. Continuity Anchors
12. Risk Points
13. Fallback Split
14. Final Seedance Prompt Skeleton
15. Return Report To Regulator
```

## Confirmed Practical Limits

Use these practical limits unless the user provides newer official interface data:

```text
supported inputs: text, image, video, audio
image input: up to 9 images, each under 30 MB
image formats: jpeg, png, webp, bmp, tiff, gif
video input: up to 3 videos, total duration 2-15s, each under 50 MB
video formats: mp4, mov
audio input: up to 3 audio files, total duration no more than 15s, each under 15 MB
audio formats: mp3, wav
mixed input limit: up to 12 uploaded reference files per generation
generation duration: 4-15s
visible production resolution: plan around 720P unless user confirms another option
project default aspect ratio: 9:16 when unspecified
```

Current UI assumptions:

```text
model: Jimeng Seedance 2.0 mini
modes: General reference, First-last frames, Smart multi-frame
output count: 1-4
duration options: 4-15s
```

## Mode Decision Rules

| Need | Recommended mode |
|---|---|
| One approved image should move slightly | image-to-video / image-to-video |
| Need first and final visual state | First-last frames / First-last frames |
| Need several controlled visual beats | Smart multi-frame / Smart multi-frame |
| Need mixed image, video, and audio references | General reference / General reference |
| Need to continue an existing video | video extension |
| Need to replace/delete/add/adjust inside a clip | video editing |

Use 4-6s for difficult hands, faces, identity, prop interaction, or movement shots. Use longer durations only for slow, simple, low-risk motion. Recommend fallback split when a shot contains too many actions.

## Reference Role Mapping

Every uploaded reference must have a declared role.

Allowed roles:

```text
character identity
character outfit
scene layout
scene lighting
prop identity
item-scene placement
character-item interaction
full fusion reference
first frame
last frame
multi-frame continuity
motion rhythm
camera movement
audio mood
music tempo
sound effect
style reference
weak storyboard planning reference
```

Example:

```text
@Image1 controls C001 character identity and outfit.
@Image2 controls S002 lake scene layout and atmosphere.
@Image3 controls P002 wooden boat identity and scale.
@Image4 is the first frame.
@Image5 is the last frame.
@Audio1 controls guzheng mood and tempo.
```

## Storyboard Overview Board Rule

A storyboard overview board is only a weak planning reference.

Allowed use:

```text
shot order
camera direction
shot size reminder
motion logic reminder
asset-to-shot mapping reminder
```

Forbidden use:

```text
primary visual reference
final keyframe
style authority
character identity authority
scene identity authority
multi-panel composition target
```

If uploaded, write:

```text
@ImageX is only a weak storyboard planning reference for shot order, camera direction, and motion logic.
Do not copy grid layout, panel borders, table lines, text labels, captions, arrows, UI, or multi-panel composition.
Generate only one continuous full-frame shot.
```

Prefer not uploading it when independent per-shot keyframes exist.

## Upload Package Rules

Before finalizing:

- keep total uploaded references within 12 files
- keep image count within 9
- keep video count within 3 and total duration 2-15s
- keep audio count within 3 and total duration no more than 15s
- remove references with unclear roles
- avoid conflicting character or scene identity references
- prefer independent approved assets over boards, grids, screenshots, or crops
- do not use low-resolution panel crops as A-level references unless the user downgrades quality

## Time Beats Format

For 4-6s shots:

```text
0-2s:
2-4s:
4-6s:
```

For 7-10s shots:

```text
0-3s:
3-6s:
6-10s:
```

Each beat should include visible action, camera movement, expression or pose, environment motion, sound cue, and continuity note.

## Prompt Skeleton

Use this final prompt skeleton:

```text
Generate one [duration] vertical 9:16 cinematic shot.

Shot objective:
[one sentence]

Reference mapping:
@Image1 ...
@Image2 ...
@Audio1 ...

Visual action:
[main visible action]

Camera:
[camera movement and framing]

Audio:
[sound and music plan]

Continuity:
[identity, scene, prop, lighting anchors]

Avoid:
[drift, artifacts, unwanted text, grid/table pollution, action failures]
```

Keep the prompt action-centered and reference-role-centered.

## Mode-Specific Package Templates

### Image-to-video / image-to-video

```text
Seedance mode:
Duration:
Aspect ratio:
Image references:
Reference role mapping:
Motion prompt:
Audio plan:
Continuity anchors:
Risk points:
Fallback split:
```

### General reference / General reference

```text
Seedance mode:
Duration:
Aspect ratio:
Uploaded file count:
Image references:
Video references:
Audio references:
Reference role mapping:
Required @ mentions:
Time beats:
Camera and motion plan:
Audio plan:
Continuity anchors:
Risk points:
Fallback split:
```

### First-last frames / First-last frames

```text
Seedance mode:
Duration:
Aspect ratio:
First frame:
Last frame:
What changes:
What remains fixed:
Optional references:
Reference role mapping:
Time beats:
Audio plan:
Risk points:
Fallback split:
```

### Smart multi-frame / Smart multi-frame

```text
Seedance mode:
Duration:
Aspect ratio:
Frame order:
Frame timing:
Reference role mapping:
Transition logic:
Time beats:
Audio plan:
Continuity anchors:
Risk points:
Fallback split:
```

### Video extension

```text
Seedance mode:
Source video:
Added duration:
What continues:
What changes:
Protected continuity:
Reference role mapping:
Audio continuity:
Risk points:
Fallback split:
```

### Video editing

```text
Seedance mode:
Source video:
Edit target area:
Edit type: replace / delete / add / adjust
Protected unchanged areas:
Reference role mapping:
Audio plan:
Risk points:
Fallback split:
```

## Risk Library

Common risks:

```text
face drift
costume drift
scene layout drift
prop identity drift
wrong item scale
bad hand interaction
extra fingers
floating character
floating object
wrong light direction
no contact shadow
camera shake too strong
over-fast motion
multi-panel/grid pollution
text/table/caption pollution
watermark/logo contamination
unwanted people
overly fantasy effects
motion discontinuity
```

For each relevant risk, add a concrete control sentence.

## Fallback Split Rules

Recommend splitting when:

- the shot includes more than one major action
- hands interact with a prop in detail
- character stands, bows, turns, and moves in one shot
- camera moves while identity and prop contact must stay precise
- more than three subject-role references compete
- requested duration is too long for the action

Fallback output:

```text
Original shot:
Problem:
Split A:
Split B:
Optional transition:
```

## Return Report To Regulator

Return:

```text
Shot ID:
Package readiness: ready / partial / blocked
Selected mode:
Duration:
Required references:
Missing references:
Risk level:
Fallback needed:
Seedance package summary:
User confirmation needed:
```

If blocked, state which missing asset should return to `video-asset-regulator`.

## Acceptance Checklist

A package is acceptable when mode matches the action, duration is 4-15s, upload counts are within limits, every file has a declared role, A-level references are approved and non-conflicting, overview boards are not primary visual references, time beats are clear, camera motion is controlled, audio plan is clear when needed, and risks/fallbacks are stated.

