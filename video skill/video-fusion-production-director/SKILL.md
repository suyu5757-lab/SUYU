---
name: video-fusion-production-director
description: Build regulator-controlled video fusion production packages after character, prop/item, and scene base assets are ready. Use when video-asset-regulator routes BLEND work for character-scene, character-item, item-scene, or full character-item-scene integration; keyframe, first-last frame, or multi-frame reference planning; Seedance reference readiness; pre-output fusion self-checks; fusion prompt QA; generated fusion image QA; and two-attempt prompt rebuild decisions before video generation.
---

# Video Fusion Production Director

## Purpose

Use this skill as the video-production fusion executor controlled by `video-asset-regulator`. Convert approved character, prop/item, and scene base assets into shot-level fusion production packages for keyframe generation, first-last frame planning, Smart multi-frame continuity, and Seedance reference mapping.

This skill is not the top-level controller. It must be invoked from a regulator task package or clearly marked provisional when used without one. It does not replace `image-blending` for general image-compositing requests; it adds video-specific production design, QA, and Seedance readiness rules.

When regulator-controlled work is received, read `video-asset-regulator/references/video-production-handoff-contract.md`. Prompt approval does not authorize generation. Return approved fusion prompts to regulator for the required user choice between Codex `$imagegen`, external ChatGPT, or deferred generation.

## Output Boundary

Produce:

- regulator task recognition
- fusion module decision
- source asset readiness check
- shot function and motion goal
- production design integration notes
- character identity locks
- prop/item interaction locks
- scene staging and lighting locks
- placement, scale, contact, and occlusion plan
- keyframe, first-last, or multi-frame recommendation
- OpenAI fusion prompt pack
- pre-output fusion self-check
- fusion prompt QA gate
- generated fusion image QA when images are returned
- Seedance reference mapping
- return report to `video-asset-regulator`

Do not produce:

- final video clips
- final Seedance shot packages
- independent character, prop, or scene base asset design
- scene-only production packages
- generic non-video fusion responses when `image-blending` is a better fit
- model-specific parameter recipes, numeric priority syntax, tag stacks, or paired legacy prompt formats

## Required Inputs

Prefer a `video-asset-regulator` fusion task package:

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

Also accept approved character reports, prop readiness reports, scene readiness reports, generated fusion images, failed attempts, and Seedance packaging constraints.

If required A-level source assets are missing, block fusion and return the missing assets to `video-asset-regulator`.

## Required Output Structure

Use this structure unless the user asks for a narrower result:

```text
1. Regulator Task Recognition
2. Fusion Module Decision
3. Source Asset Readiness Check
4. Shot Function And Motion Goal
5. Production Design Integration Notes
6. Character Identity Locks
7. Prop / Item Interaction Locks
8. Scene Staging And Lighting Locks
9. Placement, Scale, Contact, And Occlusion Plan
10. Keyframe / First-Last / Multi-Frame Recommendation
11. OpenAI Fusion Prompt Pack
12. Pre-Output Fusion Self-Check
13. Fusion Prompt QA Gate
14. Generated Fusion Image QA, when images are returned
15. Seedance Reference Mapping
16. Return Report To Video Asset Regulator
17. Next Recommended Task
```

## Core Workflow

1. Read the regulator task package and preserve all upstream IDs.
2. Confirm the fusion module: Character-Scene, Character-Item, Item-Scene, or Character-Item-Scene Full Fusion.
3. Check source asset readiness before writing any final prompt.
4. Identify the shot function, frame role, motion goal, and Seedance reference role.
5. Extract character identity locks, item locks, and scene locks from approved upstream reports.
6. Define placement, scale chain, contact points, occlusion, camera, crop, and lighting authority.
7. Decide whether the output should support keyframe generation, first-last frames, multi-frame continuity, or weak reference planning.
8. Write the OpenAI fusion prompt pack in natural language.
9. Run the Pre-Output Fusion Self-Check before presenting the prompt as usable.
10. Run Fusion Prompt QA Gate before any A-level fusion prompt is used for image generation.
11. When generated fusion images are returned, run Generated Fusion Image QA.
12. If two attempts fail for the same fusion target, rebuild the prompt from source locks and observed failures instead of continuing small edits.
13. Return readiness, risk, and the next downstream action to `video-asset-regulator`.

## Fusion Modules

| Module | Use when | Production priority |
|---|---|---|
| Character-Scene | A character must appear inside a specific environment. | Preserve identity, scene staging, ground contact, lighting, and scale. |
| Character-Item | A character holds, wears, carries, uses, presents, leans on, or sits on an item. | Preserve hand/body contact, item scale, grip, occlusion, and pressure. |
| Item-Scene | An object must sit, hang, float, rest, reflect, weather, or belong inside a scene. | Preserve surface contact, perspective, scene scale, material response, and shadow. |
| Character-Item-Scene Full Fusion | A character interacts with an item and the combined unit belongs inside a scene. | Build character-item interaction first, then place the unit into the scene. |

For full fusion, use this order:

1. Preserve character identity anchors.
2. Preserve item/object identity anchors.
3. Define the character-item contact unit.
4. Place the unit into the scene with correct scale and camera.
5. Apply scene-led lighting unless the regulator gives another lighting authority.
6. Add contact shadows, cast shadows, ambient occlusion, foreground overlap, and material interaction.

## Source Asset Readiness Check

Before final prompt output, check:

```text
Character readiness: ready / partial / missing / not applicable
Prop/item readiness: ready / partial / missing / not applicable
Scene readiness: ready / partial / missing / not applicable
Reference roles declared: yes/no
A-level gaps:
Conflicting references:
Proceed to prompt writing: yes/no
```

Block when:

- a required A-level character design master or face identity anchor is missing
- a required A-level prop/item design or prompt QA approval is missing
- a required A-level scene package, camera view, action space, or prop placement zone is missing
- reference roles conflict or are unclear enough to change identity, scale, or scene layout
- the shot asks for fusion before base assets are complete

## OpenAI Fusion Prompt Pack

Use this contract for fusion prompt output:

```text
Prompt intent:
Reference image roles:
Fusion module:
Shot usage:
Seedance reference role:
Style and lighting authority:
Character identity lock:
Item identity lock:
Scene identity lock:
Interaction and contact:
Placement, scale, and camera:
Lighting, shadows, and material integration:
Composition and depth:
Motion continuity notes:
Must preserve:
Must avoid:
Generation notes:
Suggested size:
```

Set irrelevant fields to `none`. Keep the prompt action-centered and reference-role-centered. Use an OpenAI natural-language prompt pack only.

## Pre-Output Fusion Self-Check

Run this before presenting a fusion prompt as usable or before recommending keyframe generation.

```text
Pre-Output Fusion Self-Check:
Fusion ID:
Prompt target:
Decision: Approved / Needs revision / Blocked
Source asset readiness:
Reference role clarity:
Identity preservation:
Prop interaction logic:
Scene placement logic:
Scale chain:
Camera and crop:
Lighting and shadow:
Occlusion and contact:
Motion continuity:
Seedance usability:
Failures:
Required revision:
Use this prompt for generation: yes/no
```

Decision rules:

- `Approved`: the prompt may advance to Fusion Prompt QA Gate. It must not advance directly to image generation.
- `Needs revision`: revise the prompt before use; do not pass it downstream unchanged.
- `Blocked`: return missing or conflicting inputs to `video-asset-regulator`.

After both the Pre-Output Fusion Self-Check and Fusion Prompt QA return `Approved`, return the prompt to regulator with `Generation choice status: user-confirmation-required`. Do not invoke an image tool from this skill.

Approve only when the prompt clearly protects identity, object design, scene layout, interaction/contact, scale chain, lighting, shadow, occlusion, crop, and intended video use.

## Fusion Prompt QA Gate

Run this gate before any A-level fusion prompt is used for image generation.

```text
Fusion Prompt QA:
Fusion ID:
Prompt target:
Decision: Approved / Needs revision / Blocked
Passes:
Failures:
Risk notes:
Use this prompt for generation: yes/no
Required revision:
Rewritten prompt pack:
Return to video-asset-regulator:
```

Approve only when:

- the prompt uses the OpenAI natural-language fusion prompt pack structure
- source reference roles are explicit and non-conflicting
- character identity, item identity, and scene identity are separately protected
- hand/body/item contact and scene placement are physically plausible
- scale chain is explicit when character, item, and scene appear together
- lighting, shadow, ambient occlusion, and occlusion are specified
- `Must avoid` blocks face drift, item drift, scene drift, wrong scale, floating subjects, bad grip, no contact shadow, pasted-on cutout edges, collage look, duplicated characters, unwanted people, readable text/logos, and source contamination
- the prompt states whether the result can serve as keyframe, first-last frame, multi-frame continuity, full fusion reference, or weak reference

## Generated Fusion Image QA And Two-Attempt Rule

When a generated fusion image is returned, audit the image against the regulator task, source locks, fusion prompt, and intended video use.

```text
Generated Fusion Image QA:
Fusion ID:
Asset checked:
Generation ID:
Prompt version:
Generation source: codex-imagegen / external-chatgpt
Saved project path:
Attempt number:
Decision: Approved / Needs revision / Reject and rebuild prompt
Passes:
Failures:
Production risks:
Can use as:
Required next action:
Prompt action: keep / revise / rebuild from source locks
Return to video-asset-regulator:
```

Decision rules:

- `Approved`: the image may become the intended keyframe, first/last frame, multi-frame reference, full fusion reference, interaction reference, placement reference, or weak reference.
- `Needs revision`: allow one focused revision when the failure is narrow and the prompt direction is still sound.
- `Reject and rebuild prompt`: use this when the same fusion target has failed twice, or when the output shows wrong identity, wrong item category, wrong scene layout, impossible contact, wrong scale chain, scene takeover, source contamination, bad hands, missing item, floating subject, or unusable video reference quality.

After two unsatisfactory generated attempts for the same fusion target, stop incremental prompt edits. Rebuild the complete prompt from:

```text
regulator fusion task package
character identity locks
prop/item identity and interaction locks
scene DNA and staging locks
shot objective
motion continuity need
Seedance reference role
observed failures from both attempts
```

The rebuilt prompt must pass `Pre-Output Fusion Self-Check` and `Fusion Prompt QA Gate` and receive a new user generation choice before another generation attempt.

## Keyframe And Seedance Readiness

Classify each fusion output as one of:

```text
primary keyframe candidate
first frame candidate
last frame candidate
Smart multi-frame continuity candidate
character-item interaction reference
item-scene placement reference
full fusion reference
weak planning reference only
rejected
```

A fusion output is Seedance-ready only when:

- it uses approved source assets
- reference roles are clear
- it does not replace independent A-level identity references
- it has acceptable composition for the shot
- character, item, and scene scale are believable
- contact, shadows, and occlusion are credible
- no grid, panel, caption, table, watermark, UI, readable text, or unintended duplicated subject contaminates the image
- motion risks and fallback split notes are reported when needed

## Seedance Reference Mapping

Map references using Seedance-compatible roles:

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
style reference
weak storyboard planning reference
```

Do not mark a fusion image as a primary identity source unless the regulator explicitly approves it. Prefer independent character, prop, and scene assets for identity locks; use fusion outputs to control relationship, placement, contact, and frame composition.

## Return Report To Video Asset Regulator

End every regulator-routed task with:

```text
Return to video-asset-regulator:
Fusion ID:
Relevant shot IDs:
Fusion readiness: ready / partial / blocked / rejected
Fusion prompt readiness: planned / prompt-approved / blocked
Fusion asset readiness: not-required / missing / generated-pending-qa / ready / rejected
Approved fusion outputs:
Prompt QA status:
Generated image QA status:
Attempt count:
Keyframe generation readiness: yes/no
First-last frame readiness: yes/no
Multi-frame continuity readiness: yes/no
Seedance reference role:
Best Seedance mode implication:
Missing source assets:
Main production risks:
Must preserve:
Must avoid:
Recommended next downstream task:
Generation choice status:
Video Shot Director readiness:
Supported continuity decisions:
Supported edit decisions:
Limitations:
Next mandatory target: video-asset-regulator
```

Keep the next task small: one prompt revision, one missing source asset, one generated image QA, or one regulator handoff ready for `video-shot-director`.

Do not use `Fusion readiness: ready` to mean only that a prompt package is complete. When the shot requires a fusion visual, first/last frame, keyframe, or multi-frame relationship reference, `Fusion asset readiness: ready` requires a generated file, Generated Fusion Image QA `Approved`, and regulator Asset Registration.

## Relationship To Other Skills

| Need | Route |
|---|---|
| Missing character base asset | Return to regulator, then `video-character-design-director` |
| Missing prop/item base asset | Return to regulator, then `video-prop-design-director` |
| Missing scene base asset | Return to regulator, then `video-scene-design-director` |
| Generic non-video image fusion | `image-blending` |
| Video shot fusion package | `video-fusion-production-director` |
| Final per-shot video package | Return to regulator, then `video-shot-director`; use `seedance-shot-packager` only after a ready director package exists |

This skill may borrow fusion language from `image-blending`, but the output must remain video-production oriented and regulator-ready.

## Shot Usage Roles For Video Shot Director

When returning fusion outputs, classify each output by shot usage role:

```text
keyframe
first frame
last frame
multi-frame reference
action bridge
edit bridge
character-item interaction reference
item-scene placement reference
full fusion reference
weak planning reference only
rejected
```

Also report whether the fusion image can support `video-shot-director` decisions for cut-in, cut-out, match action, screen direction, visual style authority, and edit handoff. Do not mark a fusion output as ready for final platform packaging until its shot usage role and limitations are clear.
