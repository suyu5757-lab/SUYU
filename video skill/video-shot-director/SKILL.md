---
name: video-shot-director
description: Direct shot-level AI video generation after video-asset-regulator confirms asset readiness. Use when Codex needs cinematic continuity, visual style authority, director/cinematographer decisions, per-shot generation packages, Seedance handoff preparation, generated video QA, edit handoff, retry decisions, or split-shot planning for AI video shots.
---

# Video Shot Director

## Purpose

Use this skill after `video-asset-regulator` has checked storyboard and asset readiness. Convert approved storyboard, asset, fusion, first/last frame, and audio references into director-level per-shot generation packages that can be handed to `seedance-shot-packager`.

This skill owns shot direction, cinematography, visual style authority, cinematic continuity, generated video QA, and edit handoff. It is downstream of `video-asset-regulator` and upstream of `seedance-shot-packager`.

## Output Boundary

Produce:

- regulator task recognition
- visual style authority
- shot continuity contract
- per-shot generation package
- Seedance mode recommendation
- reference role map for @Image / @Video / @Audio
- final copy-ready shot prompt skeleton
- generated video QA when returned clips are provided
- edit handoff
- retry or split decision
- return report to `video-asset-regulator` and `seedance-shot-packager`

Do not produce:

- asset inventory or A/B/C asset classification
- base character, scene, or prop design
- final image or video files
- independent fusion prompts when `video-fusion-production-director` is required
- final platform packaging that belongs to `seedance-shot-packager`

## Required Inputs

Prefer a task package from `video-asset-regulator`:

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
Approved Asset Registration IDs:
Known risks:
Missing or blocked assets:
Required output:
Must preserve:
Must avoid:
Return expected:
```

Also accept storyboard handoffs, asset readiness reports, fusion readiness reports, Seedance constraints, returned generated videos, and user style references. If required A-level assets are missing, do not invent substitutes; return the missing item to `video-asset-regulator`.

## Required Output Structure

Use this structure unless the user asks for a narrower result:

```text
1. Input Recognition
2. Asset And Reference Readiness
3. Visual Style Authority
4. Shot Continuity Contract
5. Per-Shot Generation Package
6. Seedance Mode Recommendation
7. Reference Role Mapping
8. Time Beats
9. Final Copy-Ready Shot Prompt
10. Risk Controls
11. Generated Video QA, when clips are returned
12. Edit Handoff
13. Retry / Split Decision
14. Return Report
15. Next Recommended Task
```

## Core Workflow

1. Read the regulator task package and preserve all upstream IDs.
2. Confirm that storyboard, shot IDs, approved references, fusion assets, first/last frames, and audio references are ready or explicitly marked missing.
3. Establish the visual style authority before writing shot prompts.
4. Build a shot continuity contract for each shot or shot group.
5. Define screen direction, eyeline, motion vector, cut-in, cut-out, match action, edit bridge, pre-roll, and post-roll.
6. Choose the generation strategy: direct image-to-video, General reference, First-last frames, Smart multi-frame, video extension, video editing, or split shot.
7. Map every @Image, @Video, and @Audio reference to an explicit role.
8. Write time beats with visible action, camera movement, expression, environment motion, audio cue, and continuity note.
9. Write a final copy-ready prompt for `seedance-shot-packager` to package, not to reinvent.
10. When generated clips return, run Generated Video QA and decide whether to approve, retry, split, reject, or return to asset/fusion work.
11. End with the smallest executable next task.

## Visual Style Authority

Define style once per shot package and keep it consistent across all prompts:

```text
Visual Style Authority:
Global style:
Shot-specific style:
Color palette:
Lighting:
Lens and depth:
Texture and grain:
Atmosphere:
Camera realism:
Style continuity:
Must preserve:
Must avoid:
```

The style authority must be specific enough to prevent vague words such as cinematic, beautiful, premium, or high quality from becoming the only style control. Do not let `seedance-shot-packager` create a new style that conflicts with this authority.

## Shot Continuity Contract

For each shot, define:

```text
Shot ID:
Scene ID:
Shot purpose:
Emotional beat:
Shot size:
Camera angle:
Composition priority:
Camera movement:
Screen direction:
Eyeline:
Motion vector:
Cut-in:
Cut-out:
Match action:
Edit bridge:
Pre-roll:
Post-roll:
Continuity anchors:
```

Screen direction and eyeline should protect how the shot connects to adjacent shots. If direction is unknown, choose a stable direction and state it as a provisional assumption.

## Per-Shot Generation Package

Every package must include:

```text
Director Package ID:
Upstream Regulator Package ID:
Shot ID:
Scene ID:
Duration:
Aspect ratio:
Shot objective:
Emotional beat:
Visual style authority:
Approved Asset Registration IDs:
Reference mapping:
Visual action:
Camera:
Audio:
Continuity:
Edit handoff:
Avoid:
Seedance mode recommendation:
Fallback strategy:
```

If a required regulator package, approved asset registration, or A-level reference is missing, label the director package `provisional`, return the gap to `video-asset-regulator`, and do not present it as ready for final platform packaging.

Keep the final prompt action-centered, reference-role-centered, and edit-aware. Avoid multi-action prompts when a split shot would be more reliable.

## Local Video Inspection Tools

When a generated video clip is returned for QA, prefer deterministic inspection before visual judgment:

1. First look for the user's local FFmpeg tools at `C:\Users\11067\Desktop\AIGC\ffmpeg\bin\ffprobe.exe` and `C:\Users\11067\Desktop\AIGC\ffmpeg\bin\ffmpeg.exe`.
2. Use `ffprobe` to read duration, resolution, frame rate, codec, and audio stream presence when available.
3. Use `ffmpeg` to extract a small set of representative QA frames into the current workspace, usually start, early-middle, middle, late-middle, and end frames.
4. If that path is unavailable, fall back to `ffprobe` / `ffmpeg` on PATH, then the user's local VLC at `D:\VLC\vlc.exe` for scene snapshots, then bundled Python/video tooling if available.
5. Do not approve or reject a generated clip from metadata alone. Inspect extracted frames for identity stability, hand/body integrity, prop interaction, scene continuity, motion plausibility, and edit usability.
## Generated Video QA

When a generated video is returned, audit the clip against the shot package, approved references, visual style authority, and edit handoff:

```text
Generated Video QA:
Shot ID:
Clip checked:
Attempt number:
Decision: Approved / Needs retry / Split shot / Reject
Passes:
Failures:
Face and identity:
Hands and body:
Prop and interaction:
Scene and lighting:
Motion and camera:
Visual style:
Audio or sound implication:
Edit usability:
Recommended usable range:
Required next action:
Return to regulator or packager:
```

Approve only when the clip preserves identity, scene, prop, lighting, movement, style, and any required spoken dialogue well enough to be edited with adjacent shots. If the clip is visually attractive but cannot cut into the sequence, do not approve it as final.

After Generated Video QA, always return the decision to `video-asset-regulator` so project readiness and attempt history can be updated. `seedance-shot-packager` does not approve generated video.

## Retry / Split Decision

Use this decision rule:

```text
Retry: one narrow failure, prompt direction is sound.
Revise prompt: wording caused avoidable drift or missing control.
First-last frames: start and end states both matter.
Smart multi-frame: three or more stable visual beats must be controlled.
Split shot: too many actions, risky hands, moving camera plus identity risk, or unstable object interaction.
Return to asset/fusion: missing A-level asset, weak fusion reference, or conflicting style/reference authority.
Reject: identity, scene, prop, or edit usability fails beyond repair.
```

After two failed attempts for the same shot target, stop small wording edits. Rebuild the shot package from the storyboard, approved assets, fusion reports, style authority, and observed failures.

## Edit Handoff

End each ready shot with:

```text
Edit Handoff:
Recommended usable range:
Cut-in frame:
Cut-out frame:
Hold needed:
Transition from previous shot:
Transition to next shot:
Sound bridge:
Post-production notes:
```

Use edit handoff to protect continuity. A shot with no usable in/out point is not ready even if the generated image quality is strong.

## Shared Contract

Read `references/video-shot-output-contract.md` when producing full per-shot packages, generated video QA, or handoff templates.
