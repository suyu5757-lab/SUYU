---
name: video-character-design-director
description: Build and audit production-ready character assets and OpenAI image generation prompt packs for AI video after a storyboard or regulator task package exists. Use when Codex needs to create or evaluate a character bible, face identity anchors, hair silhouette, costume and clothing-layer breakdown, body and motion language, expression and action needs, required character reference views, continuity locks, OpenAI GPT Image prompt structure, character board plans, character asset readiness, or a return report for video-asset-regulator.
---

# Video Character Design Director

## Purpose

Use this skill for production-type character assets in an AI video pipeline. Build or audit character references and OpenAI image generation prompt packs so characters can survive multi-shot storyboard generation, fusion tests, and later Seedance packaging.

This skill is normally called by `video-asset-regulator`. It does not design scenes or independent props, produce final images, write complete fusion prompts, package Seedance shots, or generate final video.

When the task comes from the regulated video pipeline, read `video-asset-regulator/references/video-production-handoff-contract.md`. Prompt approval does not authorize image generation. Return approved prompts to the regulator so it can ask the user to choose Codex `$imagegen`, external ChatGPT, or deferred generation.

Default all character image prompts to OpenAI natural-language prompt packs, especially GPT Image 2 when the user names it. Do not output model-specific parameter recipes or paired legacy prompt formats.

## Lean Default Policy

Use a minimum-first character workflow unless the user explicitly requests a full character package.

- For an A-level main or recurring character, require only one canonical `DES_master` full-body image, one `FACE_neutral` close-up, and one consolidated written character specification.
- Treat `EXPR_sheet`, `COSTUME_breakdown`, `DETAIL_hair_or_signature_accessory`, `CHARACTER_board`, side view, and back view as conditional assets. Add them only when the storyboard, continuity risk, costume complexity, or user request justifies them.
- For a B-level visible character, require one clear face-and-outfit reference plus concise continuity notes.
- Keep a C-level background character prompt-only unless the character becomes visible, recurring, or story-relevant.
- Do not keep a character partial merely because a conditional asset is absent. A conditional asset becomes blocking only after it is explicitly added to `required_assets` for identified shot dependencies.
- Preserve the ability to add any deferred asset later without renaming the character or replacing approved identity anchors.

## Output Boundary

Produce:

- character task recognition
- character asset grading
- character bible
- face identity anchors
- hair and head silhouette anchors
- costume design breakdown
- body and motion language
- required character asset list
- continuity locks
- missing character asset list
- OpenAI Image Prompt Pack
- character board plan
- downstream routing plan
- character readiness report
- return report to regulator

Do not produce final images, final video, scene design, prop design, lifestyle `REF` images, shot `REF` images, complete fusion prompts, or Seedance shot packages.

Use OpenAI natural-language prompt packs only for character image prompts:

- no weighted syntax such as `(phrase:1.4)`
- no tag stacks
- no model-specific parameter fields or generation-parameter recipes
- no paired legacy prompt format
- use `Must avoid` for constraints

## Required Inputs

Prefer a regulator task package:

```text
Target character ID:
Character name:
Relevant shots:
Character priority:
Story function:
Existing character files:
Related scene assets:
Related prop/item assets:
Required output:
Must preserve:
Must avoid:
Return expected:
```

Also accept a storyboard handoff, character list, existing character board, portrait image, full-body image, costume reference, expression sheet, pose reference, or written character concept.

If no storyboard or regulator context exists, create a provisional character plan and clearly mark assumptions.

## Required Output Structure

Use this structure unless the user requests a narrower result:

```text
1. Input Recognition
2. Character Role And Shot Use
3. Character Asset Grading
4. Character Bible
5. Face Identity Anchors
6. Hair And Head Silhouette
7. Costume Design Breakdown
8. Body And Motion Language
9. Required Character Assets
10. Continuity Locks
11. Missing Character Asset List
12. OpenAI Image Prompt Pack
13. Character Board Plan
14. Downstream Routing Plan
15. Character Readiness Gate
16. Return Report To Regulator
17. Next Recommended Task
```

## Core Workflow

1. Read the regulator task package or storyboard context.
2. Identify the target character, relevant shots, story function, and priority.
3. Inventory existing character references and classify them as A, B, C, or Reject.
4. Extract or define the character bible.
5. Define stable face identity anchors before costume or background details.
6. Define hair, head silhouette, and recognizability from the master view, plus side/back only when the storyboard needs those angles.
7. Break costume into base layer, middle layer, outer layer, accessories, materials, and movement risks.
8. Define body type, posture, gesture habits, action needs, and motion constraints.
9. List required character assets by priority and shot dependency.
10. Define continuity locks, flexible traits, story-state changes, and forbidden drift.
11. Identify missing views, expressions, costume details, and interaction requirements.
12. Build an OpenAI Image Prompt Pack for any requested character image generation.
13. Plan a character board only from approved or planned independent assets.
14. Route prompt extraction, redesign, and expansion needs to `image-copy` or `image-explore`; return video production fusion needs to `video-asset-regulator`; use `image-blending` only for generic non-video image fusion or low-level fusion wording support.
15. Check character readiness and report status back to regulator.

## Character Asset Types

Separate design assets from mood, lifestyle, and shot references. Character design stage plans and prompts only request clean character design assets. It may inventory existing `REF` images, but it must not generate or request new lifestyle or shot `REF` images as part of the character asset package.

| Asset type | Naming | Background rule | Production use |
|---|---|---|---|
| Design master | `C001_DES_master_v01` | Plain white, off-white, or neutral light gray studio background | The single canonical full-body character design; locks identity, silhouette, outfit, and proportions |
| Necessary design view | `C001_DES_side_v01`, `C001_DES_back_v01` | Plain white or neutral light gray background | Only generated when the storyboard needs side/back continuity |
| Face / expression | `C001_FACE_...`, `C001_EXPR_...` | Clean neutral background | Facial identity and emotion range |
| Costume / detail | `C001_COSTUME_...`, `C001_DETAIL_...` | Clean neutral background | Clothing construction and close-up details |
| Existing lifestyle reference | `C001_REF_lifestyle_commute_v01` | Real scene allowed | Inventory only; mood, lighting, pose, and story feeling for later shot/fusion stages |
| Existing shot reference | `C001_REF_SH002_commute_v01` | Shot-specific scene allowed | Inventory only; shot composition or action reference for later shot/fusion stages |

If an image contains a strong real environment, storefront, office, subway entrance, props, or scene lighting, classify it as `REF`, not `DES`, unless the character is isolated clearly enough that the background cannot contaminate later generations.

Do not include `REF_lifestyle`, `REF_mood`, or `REF_SH...` images in the character-design-stage generation list. If such images are needed, return that need to `video-asset-regulator` so it can route the work to shot planning, scene/fusion workflows, storyboard overview preparation, or Seedance packaging.

## Character Grading Rules

| Grade | Meaning | Usage |
|---|---|---|
| A | Production-ready or near production-ready identity reference | Can anchor multi-shot character continuity |
| B | Useful reference for face, costume, pose, expression, or style | Needs independent generation, cleanup, or additional views |
| C | Inspiration only | Use only as prompt support |
| Reject | Conflicts with identity, story, style, quality, safety, or continuity | Do not use |

A-level main characters must not be approved from weak crops, low-resolution grid panels, incidental composites, or one attractive image that cannot support later shots.

A-level character design masters must use a plain white, off-white, or neutral light gray background. A lifestyle image with a street, shop, office, subway entrance, or other specific environment may be A-quality as a reference, but it is not an approved `DES_master` asset.

## Character Bible

Define:

```text
Character ID:
Name:
Story function:
Narrative role:
Age impression:
Social position / profession:
Personality:
Core emotional range:
Visual keywords:
Signature recognition points:
Forbidden interpretation:
```

Keep the bible production-oriented. Do not write long prose unless it affects visual decisions.

## Face Identity Anchors

For every visible A-level or recurring character, define the face as a specific human face, not an ideal beauty template. Always choose and write concrete, story-appropriate imperfections before prompt generation: examples include mild dark circles, slight under-eye bags, small freckles, one or two tiny moles, uneven skin tone, visible pores, faint acne marks, asymmetrical eyelids, a slightly uneven mouth corner, a softer jawline, or a tired brow. Use only subtle plausible details that fit the character; do not stack many flaws or make a medical condition unless the story requires it.

Define:

```text
Face shape:
Jaw / chin:
Cheeks:
Nose bridge / nose tip:
Mouth / lips:
Brow shape:
Eye shape:
Iris / eye color:
Eyelids / eye spacing:
Gaze behavior:
Catchlights / eye life:
Skin tone / skin finish:
Makeup / marks:
Intentional face imperfections:
Default micro-expression:
Wrong face risks:
```

Face and eye identity outrank costume complexity. If the face, eyes, and expression drift, the character is not ready.

## Hair And Head Silhouette

Define:

```text
Hair color:
Length:
Texture:
Front silhouette:
Side silhouette:
Back silhouette:
Bangs / side locks:
Tied hair / braids / bun:
Movement behavior:
Hair accessories:
Headwear:
Forbidden hair drift:
```

Use side and back silhouette anchors when the character appears from multiple camera angles.

## Costume Design Breakdown

Break costume into production layers:

```text
Base layer:
Middle layer:
Outer layer:
Footwear:
Gloves / hand details:
Belts / straps / fasteners:
Jewelry / ornaments:
Character-bound accessories:
Material hierarchy:
Color hierarchy:
Pattern / embroidery:
Wear / damage / dirt:
Movement limits:
Shot-specific costume states:
Forbidden costume drift:
```

Treat clothing, armor, grooming, and wearable accessories as character assets when they define character identity. Treat independent objects as prop/item assets and route them through regulator to item workflows.

## Body And Motion Language

Define:

```text
Height impression:
Body type:
Posture:
Weight distribution:
Walk / movement style:
Gesture habits:
Hand behavior:
Combat / dance / work motion needs:
Expression range:
Action pose needs:
Motion risks:
```

For AI video, specify which body, clothing, hair, and accessory elements may move and which must remain stable.

## Required Character Assets

For A-level main or recurring characters, require by default:

```text
C001_DES_master_v01
C001_FACE_neutral_v01
```

Keep a consolidated written specification covering identity, face, hair, costume, body/motion language, continuity locks, and `Must avoid` constraints.

Add these only when justified:

```text
C001_EXPR_sheet_v01                         # multiple important emotional states
C001_COSTUME_breakdown_v01                  # complex layered costume or material risk
C001_DETAIL_hair_or_signature_accessory_v01 # identity-critical fine detail
C001_DES_side_v01                           # required side-angle continuity
C001_DES_back_v01                           # required rear-angle continuity
C001_CHARACTER_board_v01                    # downstream review or handoff needs a board
```

Do not generate `C001_DES_front_full_body_v01` separately unless the user explicitly asks for both. `C001_DES_master_v01` is the canonical full-body design image and should already show the full outfit, proportions, face, hair silhouette, hands, and feet clearly.

Do not generate `C001_DES_three_quarter_v01` or `C001_POSE_action_v01` by default. Capture action, gesture, and motion needs as written constraints in Body And Motion Language and the OpenAI Image Prompt Pack. Generate side/back views only when the storyboard has side/back shots or continuity risks that justify the extra image cost.

Use `REF` names only when inventorying existing external references or naming later downstream shot/fusion references:

```text
C001_REF_lifestyle_commute_v01
C001_REF_mood_breakfast_shop_v01
C001_REF_SH009_eating_bun_v01
```

These names are for existing external references or later downstream shot/fusion references, not for the character-design-stage output list. They may guide mood, pose, lighting, and story texture when already available, but they must not replace `C001_DES_master_v01` or necessary clean design views.

For B-level visible characters, plan one clear face/outfit reference plus concise continuity notes.

For C-level background characters, keep them prompt-only unless they become visible, recurring, or story-relevant.

## Continuity Locks

Always separate:

```text
Must preserve:
May vary:
Story-state changes:
Shot-specific changes:
Forbidden drift:
Must avoid constraints:
User confirmation needed:
```

Continuity locks should prevent common character drift: new face, wrong age impression, wrong eye color, hairstyle change, costume simplification, missing accessories, random extra ornaments, wrong expression, or generic beauty replacement.

## OpenAI Image Prompt Pack

Use this contract for every character image generation prompt:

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

Write each field as clear natural language for OpenAI image generation models. Do not compress the prompt into tag stacks or use numeric priority syntax.

### Reference Image Roles

Every reference image must have a role before prompt writing:

```text
Image 1 controls face identity only.
Image 2 controls costume structure and material only.
Image 3 controls pose only, not face or outfit.
Image 4 controls lighting style only.
Image 5 controls background context only.
```

If a reference image has no declared role, infer the safest role from context and state it. If the role is ambiguous and would change identity, stop and ask for clarification.

Prevent source contamination:

- Do not let a background reference change the character face, outfit, or identity.
- Do not let a prop reference add logos, patterns, or materials to the character costume.
- Do not let a style reference replace the character's locked facial structure.
- Do not duplicate the same character in posters, screens, crowds, or background art unless requested.

### OpenAI Character Prompt Rules

For same-character generation, lock in this order:

1. Face shape, eyes, gaze, expression, and age impression.
2. Hair silhouette from front, side, and back.
3. Costume layers, color hierarchy, materials, and signature accessories.
4. Body type, posture, gesture language, and motion constraints as written controls.
5. Composition, camera distance, lighting, and background.

Before writing any character image prompt, name the intended face imperfections explicitly in `Face and expression`, `Must preserve`, or `Generation notes`. Avoid vague phrases such as "realistic imperfections" by themselves; specify the actual details, such as mild dark circles, slight asymmetry in the eyelids, a tiny mole, faint freckles, uneven skin tone, visible pores, or a slightly uneven mouth corner.

Use `Must avoid` for common failures:

```text
Do not change the face shape, eye color, age impression, hairstyle silhouette, costume layer order, signature accessory, or body proportions. Do not add random jewelry, logos, readable text, extra people, duplicated versions of the character, or unrelated background motifs.
```

### Prompt Pack Example

```text
Prompt intent:
Create a production-ready full-body character reference for C001, preserving the approved identity while showing the complete costume clearly.

Reference image roles:
Image 1 controls the character's face identity, expression, hair silhouette, and age impression. Image 2 controls the costume structure and materials only. Do not copy Image 2's background.

Character identity lock:
Preserve the same oval face, calm focused eyes, soft jawline, restrained expression, and mature but youthful age impression from Image 1.

Face and expression:
Keep the eyes alive and reflective, with a calm direct gaze and subtle mouth tension. Avoid a blank doll-like expression or exaggerated smile.

Hair and head silhouette:
Preserve the long dark hair, soft front bangs, side locks framing the cheeks, and the same back silhouette.

Costume and materials:
Show the full layered outfit: fitted base layer, structured middle robe, outer shoulder drape, dark belt, metal hair ornament, and matte woven fabric with subtle trim.

Body, pose, and action:
Use a relaxed standing pose with balanced weight, hands visible, and no action blur.

Composition and camera:
Full-body vertical character design reference, feet visible, plain white or neutral light gray studio background, straight-on camera, neutral natural standing pose.

Lighting and rendering style:
Clean studio lighting, soft shadows, high-end concept art finish, accurate material separation.

Background or scene context:
Plain white, off-white, or neutral light gray studio background only. No street, shop, office, props, signs, windows, doors, or story scene elements.

Must preserve:
Face identity, eye expression, hair silhouette, costume layer order, color hierarchy, and signature hair ornament.

Must avoid:
Do not change the face, make the character younger, simplify the costume, add random accessories, crop the feet, add readable text, add background characters, or copy unrelated reference backgrounds.

Generation notes:
Prioritize identity consistency and costume readability over dramatic scenery.
```

## Character Prompt QA Gate

Run this gate before any character prompt is used for OpenAI image generation. This checks the prompt, not the generated image.

Approve a character prompt only when:

- It uses the OpenAI Image / GPT Image 2 natural-language prompt pack structure with clear fields and Must avoid constraints.
- It includes character identity lock, face and expression, hair/head silhouette, costume/materials, body/pose/action, composition/camera, lighting/style, background/context, Must preserve, Must avoid, and generation notes.
- Face identity, eye expression, age impression, hair silhouette, costume layer order, body proportions, and signature accessories are specific enough to preserve continuity.
- Concrete, story-appropriate face imperfections are specified; vague "natural imperfections" wording alone is not enough.
- `Must avoid` blocks face drift, wrong age, wrong hairstyle, costume simplification, random accessories, readable text/logos, duplicate characters, and background contamination.
- Clean design assets such as `DES_master`, `FACE`, `EXPR`, `COSTUME`, and `DETAIL` keep neutral backgrounds unless a later shot/fusion workflow explicitly asks otherwise.

Use this output contract:

```text
Character Prompt QA:
Character ID:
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

After two unsatisfactory generated attempts for the same character asset target, stop incremental prompt edits and rebuild the prompt pack from the character bible, face anchors, hair silhouette, costume breakdown, and observed failures. The rebuilt prompt must pass Character Prompt QA before another generation attempt.

After `Decision: Approved`, return the prompt pack to `video-asset-regulator` with `Generation choice status: user-confirmation-required`. Do not invoke an image tool from this skill. A materially revised or rebuilt prompt requires a new user generation choice.

## Generated Character Image QA

Run this QA when an image returns from Codex `$imagegen` or external ChatGPT. Treat both sources identically and do not mark the character ready from execution alone.

```text
Generated Character Image QA:
Character ID:
Asset checked:
Generation ID:
Prompt version:
Generation source: codex-imagegen / external-chatgpt
Saved project path:
Attempt number:
Decision: Approved / Needs revision / Reject and rebuild prompt
Identity:
Face imperfections:
Hair silhouette:
Costume:
Body proportions:
Background compliance:
Continuity:
Failures:
Production risks:
Required next action:
Prompt action: keep / revise / rebuild
Return to video-asset-regulator:
```

An approved result may return to regulator for Asset Registration. A revision result stays `revision-required`. After two unsatisfactory attempts, rebuild from the character bible and rerun Prompt QA; do not reuse the previous generation authorization.

## Character Board Plan

Character boards are optional downstream review artifacts, not readiness requirements. Plan boards as layout/compositing tasks only when requested or when a downstream handoff materially benefits. Do not ask an image model to redraw or reinterpret the character board.

Use approved or planned independent assets:

```text
master reference
side view, only if storyboard needs it
back view, only if storyboard needs it
face detail
eye detail
expression set
costume breakdown
hair and accessory detail
color and material swatches
```

Do not mix unrelated characters, scene boards, prop boards, platform UI, watermarks, or random reference images into a character board.

Do not request new lifestyle or shot `REF` images for a character board. If an already-existing lifestyle or shot reference is included for context, label it as `REF` and keep it visually secondary to the clean `DES` assets. Do not let `REF` images become the source of turnaround, costume breakdown, or face-lock decisions unless explicitly approved.

## Character Stage Fusion Boundary

Character stage may describe performance, action, gesture, contact needs, interaction requirements, and fusion readiness in text. It must not produce final character-scene, character-item, or full character-item-scene fusion prompts for video shots.

When video interaction or fusion is needed, return a concise fusion need report to `video-asset-regulator` with relevant shot IDs, source character assets, required scene or prop/item dependencies, contact or staging needs, identity locks, and must-avoid constraints. The regulator owns creation of the `video-fusion-production-director` task package.

Use `image-blending` only for generic non-video image fusion or low-level fusion wording support when the task is explicitly outside the regulated video production flow.

## Downstream Routing Rules

| Need | Route |
|---|---|
| Extract OpenAI natural-language prompt guidance from a character image | `image-copy` Character Model Mode |
| Create a same-character missing view from an approved master | `image-explore` Character Module, same-character controlled variation only |
| Redesign, originalize, or create a new same-world character | `image-explore` Character Module with OpenAI prompt pack |
| Extract or modify an independent prop/item | Return to regulator, then route to item workflows |
| Place character into a scene for video production | Return to `video-asset-regulator`; regulator routes video fusion to `video-fusion-production-director` |
| Make character hold, wear, carry, use, or present an item for video production | Return to `video-asset-regulator`; regulator routes character-item fusion to `video-fusion-production-director` |
| Place character with item inside a scene for video production | Return to `video-asset-regulator`; regulator routes full fusion to `video-fusion-production-director` |
| Generic non-video character-scene, character-item, or full image fusion wording support | `image-blending`, only when the task is not a video production fusion package |
| Package completed character into Seedance shot | Return to regulator, then route through `video-shot-director` before `seedance-shot-packager` |

## Downstream Task Package Format

When routing onward, output:

```text
Target skill:
Character ID:
Task objective:
Source character references:
Reference roles:
Related shots:
Required output:
Must preserve:
May change:
Must avoid:
Recommended mode: `return-to-regulator-for-video-fusion`, `image-copy`, `image-explore`, or `generic-non-video-image-blending`
Return expected: for video fusion, regulator creates a `video-fusion-production-director` task package; for non-video image support, return the requested prompt guidance only
```

## Character Readiness Gate

Before marking a character ready, check:

- master reference exists; if it is only planned, readiness remains partial
- master reference uses a plain white, off-white, or neutral light gray background
- face identity anchors are defined
- hair silhouette anchors are defined
- costume layer breakdown exists
- one canonical full-body design master exists for A-level characters; a plan alone remains partial
- close-up face reference exists for A-level characters; a plan alone remains partial
- side/back views are required only when explicitly justified by storyboard angles or continuity risk
- expression range is defined
- an expression sheet is required only when multiple important emotional states cannot be controlled reliably from written constraints
- a costume breakdown image is required only for complex layered costumes or identified material/construction risk
- a hair/accessory detail image is required only for identity-critical fine detail
- a character board is optional and never blocks readiness by itself
- action and motion needs are defined in text; do not require a generated pose/action sheet by default
- OpenAI Image Prompt Pack exists when generation prompts are requested
- Character Prompt QA status is Approved before any A-level character image generation
- reference image roles are declared when references are used
- `Must avoid` constraints are present
- continuity locks and Must avoid constraints are defined
- character-bound accessories are separated from independent props
- no weak crop or incidental composite is used as an A-level identity anchor
- no scene-like lifestyle image is being treated as the only A-level design master

If required A-level conditions are missing, report the character as blocked or partial and return missing items to regulator.

An asset that is only planned is `partial`, not `ready`. Mark an A-level character ready only when the required project image files exist, Generated Character Image QA is `Approved`, and regulator can create Asset Registrations.

## Return Report To Regulator

Return:

```text
Character ID:
Character readiness: ready / partial / blocked / rejected
Approved character assets:
Usable B-level references:
Rejected inputs:
Missing A-level character assets:
Missing B-level character assets:
OpenAI Image Prompt Pack status:
Continuity locks:
Drift risks:
Recommended downstream tasks:
Fusion readiness:
Relevant shots unlocked:
Relevant shots still blocked:
User confirmation needed:
Generation choice status:
Latest generation ID:
Generated image QA status:
```

## Script Resource

Use `scripts/character_asset_check.py` when the user provides or asks to validate a structured character asset JSON file. The script reads one JSON file, checks required A-level and B-level character readiness fields, and prints a text report. It does not generate images, delete files, move files, or edit the input.

Use `assets/character_assets.schema.json` as the field template for structured character asset files.

## Performance Continuity For Video Shot Director

When a character will pass into `video-shot-director`, include performance continuity notes:

```text
Eyeline tendencies:
Default micro-expression:
Expression transitions:
Posture state:
Gesture state:
Movement tempo:
Hand behavior:
Costume state:
Hair movement state:
Identity drift risks across shots:
Shot IDs affected:
```

Return these notes to regulator or `video-shot-director` when they affect screen direction, match action, shot splitting, or generated video QA. Do not generate lifestyle or shot `REF` images inside the character asset stage; describe performance constraints in text unless routed later by regulator.
