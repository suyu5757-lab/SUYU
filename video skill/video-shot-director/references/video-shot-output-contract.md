# Video Shot Output Contract

Use this reference when a workflow needs a complete shot-level AI video generation package, generated video QA, edit handoff, or retry/split decision.

## Visual Style Authority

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

## Shot Continuity Contract

```text
Director Package ID:
Upstream Regulator Package ID:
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

## Per-Shot Generation Package

```text
Shot ID:
Scene ID:
Duration:
Aspect ratio:
Shot objective:
Emotional beat:
Approved Asset Registration IDs:
Visual style authority:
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

Mark the package `provisional` when the upstream regulator package or any required approved asset registration is missing. Only a ready director package may advance to final Seedance packaging.

The final copy-ready prompt should preserve the fields that matter for generation: objective, reference mapping, action, camera, audio, continuity, edit handoff, and avoid constraints.

## Generated Video QA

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

## Edit Handoff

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

## Retry / Split Decision

```text
Retry:
Revise prompt:
Use First-last frames:
Use Smart multi-frame:
Split shot:
Return to asset/fusion:
Reject:
```

Prefer splitting when the shot asks for multiple major actions, detailed hands, identity-critical motion, moving camera plus prop contact, or a duration longer than the action can reliably support.
