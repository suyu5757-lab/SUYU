---
name: video-prop-design-director
description: Build and audit production-ready prop and item assets for AI video after video-asset-regulator identifies required props. Use when Codex needs to create prop/item design bibles, object identity locks, silhouette/structure/material/scale rules, required view/state plans, OpenAI Image 2 prompt packs for prop sheets, pre-generation Prop Prompt QA Gate checks, interaction plans, fusion-test needs, and readiness notes for Seedance packaging. Trigger when video-asset-regulator routes Prop / Item work, when A-level props are missing, when a prop prompt must be approved before image generation, or when a user asks for video prop designer, item designer, object asset design, video prop continuity, or character-item interaction readiness.
---

# Video Prop Design Director

## Purpose

Use this skill as the downstream executor for Prop / Item work routed by `video-asset-regulator`. Turn a required story prop into a production-ready asset package that can survive multi-shot AI video: stable identity, readable silhouette, functional structure, believable material, correct scale, controllable states, and clear interaction rules.

This skill designs and audits prop/item assets. It may produce OpenAI image prompt packs and task-ready asset specs, but it does not generate final images, video clips, or Seedance shot packages by default.

When the task comes from the regulated video pipeline, read `video-asset-regulator/references/video-production-handoff-contract.md`. Prompt approval does not authorize image generation. Return approved prompts to regulator for the required user choice between Codex `$imagegen`, external ChatGPT, or deferred generation.

## Controller Contract

When invoked by `video-asset-regulator`, preserve the regulator's top-level IDs and answer the routed task directly. Do not rename `P001_...`, `SH003_...`, `BLEND_...`, or other upstream IDs unless the regulator asks for a correction.

Accept this regulator task package shape:

```text
Prop ID:
Story function:
Relevant shots:
Priority:
Required design outputs:
Must preserve:
Must avoid:
Interaction requirements:
Required views/states:
Fusion tests needed:
Seedance reference role:
Downstream skill:
Return expected:
```

If the regulator provides only the older generic package format, infer the missing prop fields from the storyboard and mark uncertain fields as `Needs confirmation` instead of inventing fragile details.

## Output Boundary

Produce:

- prop/item design bible
- object identity lock
- silhouette, structure, material, color, marking, and scale locks
- view/state requirement plan
- interaction and contact plan
- OpenAI image prompt packs for required prop sheets
- video fusion need report for `video-asset-regulator` and later `video-fusion-production-director` routing
- asset naming list using regulator IDs
- readiness audit and missing asset register
- return package for `video-asset-regulator`

Do not produce:

- final images or edited image files unless the user explicitly asks for image generation/editing in the same request
- final Seedance packages
- full character redesigns
- full scene triads
- readable logos, exact UI, serial numbers, or signs unless the user explicitly supplies and accepts the text plan
- model-specific parameter recipes, numeric priority syntax, tag stacks, or paired legacy prompt formats

## Workflow

1. Read the regulator task package or storyboard prop request.
2. Classify the item as A, B, C, optional, or Reject using video-production value.
3. Define the prop's story function, recurrence, visibility, interaction, and Seedance reference role.
4. Build the item design bible: identity, silhouette, structure, material, color/markings, state, scale, and constraints.
5. Decide required design outputs. Keep B/C items lightweight; for A-level props, generate DES_master and required detail sheets first, and only generate STATE or SCALE assets when the storyboard or interaction makes them necessary.
6. Produce OpenAI image prompt packs for each required prop sheet.
7. Identify fusion tests that will be needed later, but return the fusion need to `video-asset-regulator`; regulator routes `BLEND_Pxxx_...` work to `video-fusion-production-director` only after character, scene, and prop base assets are all complete.
8. Return a concise readiness note for `video-asset-regulator`.

## Priority Rules

A-level props/items are plot-driving props, close-up props, character-operated props, recurring continuity props, or key Seedance references. They require explicit locks for object identity, silhouette, structure, material, scale, and interaction.

B-level props/items are visible supporting props. They need a clear visual spec or reference, but do not need every sheet unless the storyboard shows them close-up or being handled.

C-level props/items are background decoration or mood details. Keep them prompt-only unless they later become visible, repeated, interactive, or story-relevant.

Reject props/items that have incorrect scale, wrong material, unusable structure, impossible interaction geometry, uncontrolled readable text/logos, conflict with character/scene continuity, or weak production value.

## Default Production Outputs

For A-level props/items, prepare or request only the outputs needed for production. Pxxx_DES_master_v01 is the normal default; DETAIL, STATE, and SCALE are conditional, not automatic.

```text
Pxxx_DES_master_v01 - clean master design on white, off-white, or neutral light gray background; complete silhouette and material readable.
Pxxx_DETAIL_v01 - generate only when important structure, texture, mechanism, label area, handle, button, hinge, seam, opening, or surface finish must be read clearly.
Pxxx_STATE_v01 - generate only when a visible story state is required, such as open, closed, broken, glowing, powered on, wet, dirty, empty, full, assembled, or used. In ordinary cases, describe state in text instead of generating a separate state sheet.
Pxxx_SCALE_v01 - generate only when visual scale is fragile or critical. In ordinary cases, use a text scale note against hand, body, tabletop, floor, vehicle, architecture, or other scene anchors.
Pxxx_INTERACT_plan_v01 - text plan for who touches it, how it is held/worn/carried/used, contact points, occlusion, pressure, and shadows.
Pxxx_READY_note_v01 - readiness decision for regulator: Ready, Missing, Needs fusion, Needs user confirmation, or Reject.
```

Create `BLEND_Pxxx_...` task recommendations when the item must be held, worn, carried, used, placed into a scene, or integrated with character and scene together, but do not execute or request the fusion test until the required character, scene, and prop base assets are all complete.

## Prop Design Bible

For each important prop, write:

```text
Prop ID:
Prop name:
Story function:
Relevant shots:
Priority:
Seedance reference role:
Object identity:
Silhouette lock:
Structure lock:
Material lock:
Color and marking lock:
Condition/state lock:
Scale lock:
Interaction lock:
Required views/states:
Must preserve:
Must avoid:
Dependencies:
```

Use concrete visual language. Avoid broad words such as beautiful, magical, futuristic, premium, or old unless you also define the visible shape, material, finish, and construction that create that effect.

## OpenAI Prop Prompt Pack

For every generated prop sheet request, use this format:

```text
Prompt intent:
Reference image roles:
Prop identity lock:
Silhouette and proportions:
Structure and functional details:
Materials and surface finish:
Color, markings, and label policy:
Condition or state:
Scale and presentation:
Composition and camera:
Lighting and rendering style:
Background:
Must preserve:
Must avoid:
Generation notes:
Suggested size:
```

For `DES_master`, `DETAIL`, and isolated `STATE` sheets, default to a clean white, off-white, or neutral light gray background. For prop sheets, prioritize object readability over cinematic mood.

Suggested sizes:

- square or compact item: `1024x1024`
- wide item, tabletop object, vehicle, long tool, or horizontal package: `1536x1024` or `1344x1024`
- tall item such as bottle, sword, staff, lamp, vertical sign, or tall package: `1024x1536` or `832x1216`
- detail close-up: `1024x1024` or `1216x1024`

## Prop Prompt QA Gate

Run this gate before any prop prompt is used for OpenAI image generation. A-level prop prompts must be checked even when they were created by this skill. This gate checks the prompt, not the generated image.

Approve a prop prompt only when:

- It uses the OpenAI Image / Image 2 natural-language prompt pack structure with clear fields and Must avoid constraints.
- It includes the required fields: `Prompt intent`, `Reference image roles`, `Prop identity lock`, `Silhouette and proportions`, `Structure and functional details`, `Materials and surface finish`, `Color, markings, and label policy`, `Condition or state`, `Scale and presentation`, `Composition and camera`, `Lighting and rendering style`, `Background`, `Must preserve`, `Must avoid`, `Generation notes`, and `Suggested size`.
- The prop identity, story function, silhouette, structure, material, color/marking policy, condition/state, scale, and presentation are specific enough to guide generation.
- `Must avoid` blocks readable text/logo drift, fake branding, wrong object category, wrong material, wrong scale, unwanted hands/people for isolated sheets, cluttered scene takeover, and accidental fusion/compositing.
- It keeps generated `STATE` and `SCALE` assets conditional rather than automatic.
- It records future `BLEND_Pxxx_...` needs without requesting fusion before character, scene, and prop base assets are complete.

Reject or revise a prompt when it asks for readable dates, logos, QR codes, serial numbers, exact UI, or signage unless the user explicitly supplied and accepted a controlled text plan. Revise prompts that are too cinematic, too scene-heavy, too vague, too product-generic, or likely to generate the wrong object type.

Use this QA output contract:

```text
Prop Prompt QA:
Prop ID:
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

Decision rules:

- `Approved`: the prompt may be used for generation.
- `Needs revision`: the old prompt must not be used; provide a corrected prompt pack in `Rewritten prompt pack`.
- `Blocked`: information is missing or conflicting; ask for upstream/user confirmation before writing a final prompt.

After `Decision: Approved`, return `Generation choice status: user-confirmation-required` to `video-asset-regulator`. Do not invoke an image tool from this skill. A rebuilt prompt requires a new user generation choice.

For complex or A-level prompt QA, read `references/prop-production-checklist.md` before deciding.

## Generated Prop Image QA And Two-Attempt Rule

When a generated prop image is returned, audit the image against the prop bible, prompt pack, and production output target. This checks the generated asset, not just the prompt.

Use this output contract:

```text
Generated Prop Image QA:
Prop ID:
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
Prompt action: keep / revise / rebuild from bible
Return to video-asset-regulator:
```

Decision rules:

- `Approved`: the image can become the intended prop asset or an approved reference.
- `Needs revision`: one more revision attempt may be made if the failure is narrow and the prompt direction is still correct.
- `Reject and rebuild prompt`: use this when the same target has failed twice, or when the output reveals the prompt direction is causing the wrong object category, wrong scale, wrong culture/context, wrong material, unwanted text/logo, scene takeover, or unusable production identity.

After two unsatisfactory generated attempts for the same asset target, do not keep making small prompt edits. Rebuild the prompt from the prop bible, explicitly list the observed failures, and strengthen the object category, scale, cultural/context cues, and `Must avoid` constraints. Keep `STATE` and `SCALE` assets conditional, and keep `BLEND_Pxxx_...` deferred to `video-asset-regulator` until character, scene, and prop base assets are complete.

## Interaction And Fusion Rules

Do not solve character-item, item-scene, or full character-item-scene compositing inside this skill. Define the interaction, contact, placement, scale anchor, occlusion risk, state continuity, and fusion readiness in text. Return the fusion need to `video-asset-regulator`; regulator routes actual video fusion to `video-fusion-production-director` after character, scene, and prop base assets are all complete. Use `image-blending` only for generic non-video image fusion or low-level fusion wording support outside the regulated video production flow.

Prop stage may describe interaction/contact/placement needs, held/worn/placed state, scale anchors, occlusion risks, state continuity, and fusion readiness in text. It must not produce final character-item, item-scene, or full character-item-scene fusion prompts for video shots.

When fusion is needed, return a concise fusion need report to regulator with prop ID, relevant shot IDs, source prop assets, required character and scene dependencies, contact or placement needs, scale chain, state continuity, Must preserve, and Must avoid constraints. The regulator owns creation of the `video-fusion-production-director` task package.

Require fusion tests when:

- a character holds, wears, carries, uses, opens, activates, breaks, exchanges, or inspects the item
- the item must sit believably on a scene surface
- the item affects light, reflection, liquid, dust, snow, mud, smoke, or fabric
- item scale is likely to drift without body or scene anchors
- the shot needs first/last frames or controlled motion around the object

A character-operated A-level prop can be marked prop-design-ready before fusion, but it is not Seedance-ready until character, scene, and prop base assets are complete and the needed `video-fusion-production-director` `BLEND_Pxxx_...` packages or equivalent interaction references are complete.

## Readiness Return Package

End every regulator-routed task with the prompt QA status included:

```text
Return to video-asset-regulator:
Prop ID:
Readiness status:
Completed outputs:
Missing required outputs:
Fusion tests required: list as a fusion need report for regulator; do not execute fusion in this skill
User confirmation needed:
Generation choice status:
Latest generation ID:
Generated prop image QA status:
Seedance readiness:
Recommended next downstream task: `return-to-regulator-for-video-fusion`, `prop-prompt-revision`, `generated-prop-image-QA`, or `generic-non-video-image-blending`
```

Keep the recommendation to the smallest executable next step.

## Detailed Checklist

If the task is complex or an audit is requested, read `references/prop-production-checklist.md` before producing the final package.

## Prop Action Continuity For Video Shot Director

For props that appear in generated shots, include action continuity notes:

```text
Held / worn / placed / operated state:
Hand contact points:
Grip or pressure logic:
Open / closed / broken / glowing / wet / dirty state:
State reset between shots:
Insert close-up need:
Scale anchor:
Occlusion risk:
Hand or interaction risk:
Shot IDs affected:
```

Return these notes when they affect first-last frames, Smart multi-frame control, fusion needs, or split-shot decisions. Do not solve character-item or item-scene fusion here; record the need for regulator and later `video-fusion-production-director` or `video-shot-director` handoff.
