---
name: image-copy
description: Generate OpenAI image prompt packs and reusable visual descriptions from user-provided images, photos, screenshots, references, or visual descriptions. Use when the user sends an image and asks for prompt extraction, image-to-prompt, GPT Image/OpenAI image prompts, keyword extraction, style replication, character reproduction prompts, item/object/product reproduction prompts, or scene reproduction prompts based on the image. Character, Item, and Scene modes all output OpenAI natural-language prompt packs.
---

# Image Copy

## Overview

Convert an image into practical OpenAI image generation guidance. Focus on reusable visual identity, reference roles, composition, medium, style, lighting, camera cues, color, and clear must-preserve / must-avoid constraints rather than a literal caption.

## Output Boundary

This skill outputs prompts, keyword breakdowns, mode decisions, and parameter suggestions only. Do not generate, render, create, or edit image files unless the user explicitly asks for image generation or image editing in the same request.

If the user provides an image, analyze it and return prompt text or a prompt pack. Treat image generation as a downstream step outside this skill by default.

For work routed from `video-asset-regulator` or another regulated video-production skill, output the OpenAI prompt pack only and return it to regulator. Do not invoke image generation. Regulator must run Prompt QA as required and ask the user to choose Codex `$imagegen`, external ChatGPT, or deferred generation.

This skill has three operating modes:

- **Character Model Mode**: reproduce a person-centered reference image as an OpenAI Image Prompt Pack with explicit reference roles and identity locks.
- **Item Model Mode**: reproduce an object, prop, product, artifact, vehicle, weapon, furniture piece, food item, package, or other item-centered reference as an OpenAI Item Prompt Pack.
- **Scene Model Mode**: reproduce an existing environment, background, or location as an OpenAI Scene Prompt Pack.

Before generating prompts, ask the user which mode to use unless they have already clearly specified character/person/portrait reproduction, item/object/product reproduction, or pure scene/environment/background reproduction.

## Multi-Image Reproduction Logic

When the user provides multiple images, first decide whether they describe one reproduction target or separate targets.

- If the user says the images show the same character, same person, same outfit, same scene, same location, or the same target in different angles, states, expressions, poses, lighting, crops, or moments, treat them as one combined reproduction target.
- For one combined target, prioritize stable features that appear repeatedly across the images. These recurring traits should become the main prompt anchors.
- Treat details that appear in only one image as variable or optional unless the user says they must be preserved.
- If one image is identified as the main image, use it as the primary source for composition, crop, pose, expression, and lighting. Use the other images to reinforce identity, outfit structure, material, and missing details.
- If the images conflict and no main image is specified, preserve the recurring shared traits and ask a short question only when the conflict would materially change the prompt.
- Do not assume every extra image is merely a reference image. A user may provide multiple state or angle images that all belong to the same reproduction target.
- If the user explicitly says an image is only a reference, extract only the stated reference purpose and do not copy its unrelated identity, outfit, background, style, or scene details.

## Workflow

1. Inspect the image or image set carefully before writing prompts.
2. Select the operating mode:
   - Ask "Use Character Model Mode, Item Model Mode, or Scene Model Mode?" when the user's intent is ambiguous.
   - Use Character Model Mode when the user asks for a person, portrait, character, outfit, face, or full-body prompt.
   - Use Item Model Mode when the user asks for an object, prop, product, artifact, vehicle, weapon, furniture, clothing item without a wearer, food, packaging, tool, collectible, or product-style prompt.
   - Use Scene Model Mode when the user asks for an environment, background, landscape, interior, architecture, city, room, location, or pure scene prompt.
3. Identify the reproduction target:
   - In Character Model Mode, preserve the person's visual identity, outfit structure, pose, lighting, style, and composition.
   - In Item Model Mode, preserve the item's silhouette, proportions, structure, materials, surface finish, functional details, markings, camera angle, scale cues, lighting, and presentation style.
   - In Scene Model Mode, preserve the original scene's spatial structure, viewpoint, foreground/midground/background layers, environment anchors, lighting, weather, materials, palette, and medium.
   - If the user wants inspiration rather than reproduction, keep the core aesthetic and omit incidental details.
   - If the user names an older or external prompt format, treat that wording as source material and convert the result into the OpenAI prompt pack contract.
4. Produce the mode-appropriate OpenAI prompt pack with reference roles, identity locks, and Must avoid constraints.
5. Do not output paired legacy prompt formats or model-parameter recipes.

## Image Analysis Checklist

Extract only what is visible or strongly implied:

- Subject: person, object, creature, place, clothing, expression, pose, action.
- Scene: environment type, spatial structure, time of day, weather, background, foreground, midground, depth.
- Composition: close-up, full body, portrait, wide shot, centered, symmetry, rule of thirds, depth of field.
- Style and medium: photo, cinematic still, anime, illustration, oil painting, concept art, 3D render, product photo, fashion editorial.
- Lighting: soft light, rim light, backlight, neon, studio lighting, golden hour, low key, high contrast.
- Color and mood: palette, saturation, contrast, atmosphere, emotion.
- Camera/render cues: lens length when inferable, macro, bokeh, shallow depth of field, ultra wide angle, film grain.
- Quality/finish: detailed, sharp focus, high detail, clean linework, realistic skin texture, intricate fabric, polished render.
- Problems to avoid: blur, bad anatomy, extra limbs/fingers, distorted face, text artifacts, watermark, low quality, jpeg artifacts, oversaturation.

Do not claim identity, private information, exact location, brand, artist, or copyrighted character unless the user supplies it or it is unambiguous and allowed by the task. Prefer generic visual descriptors over guessing.

## Prompt Writing Rules

- Put the most important subject and composition terms first.
- Use concise natural language fields instead of tag stacks.
- Avoid contradictory terms unless the user explicitly wants a hybrid style.
- Preserve user language preference. If the user writes Chinese, answer in Chinese while keeping prompt field intent clear.
- Do not output model-specific parameters, numeric priority syntax, or paired legacy prompt formats.
- If the user provides older prompt text, interpret it as source material and rewrite it as an OpenAI prompt pack.
- Do not overload the prompt with every visible detail; prioritize terms that affect generation.

## Character Model Block

Use this block for portraits, character references, fashion portraits, full-body person images, and any person-centered image. Character Model Mode produces OpenAI image generation prompt packs.

## Character Prompt Rules

When the image is a portrait, character reference, fashion portrait, full-body person image, or any person-centered image, analyze it as a reusable character identity source for OpenAI image generation models such as GPT Image 2.

The goal is to preserve reusable visual identity, outfit structure, pose, lighting, style, and reference roles in clear natural language. Do not output model-specific parameter blocks, numeric priority syntax, tag stacks, or paired legacy prompt formats.

For character reproduction, the face is the first identity check. If the face, eyes, and expression are weak, the whole image fails even when clothing and background are correct. Prioritize facial likeness and living expression before costume complexity or scene decoration.

### OpenAI Character Extraction Priority

Extract a dedicated identity block before writing the prompt pack:

1. Face structure: face shape, cheek softness, jawline, chin, nose bridge, nose tip, lips, brow shape, and visible facial proportions.
2. Eye identity: eye shape, iris color, eyelid shape, eye spacing, gaze direction, catchlights, moist reflection, eyelash style, and emotional quality of the gaze.
3. Expression and life: micro-expression, mouth tension, subtle smile or sadness, alertness, emotional focus, and whether the face should feel natural rather than doll-like.
4. Skin and makeup: skin tone, blush, under-eye softness, lip color, eyeliner, eyeshadow, and whether the finish is stylized 3D, anime, photographic, painterly, or matte.
5. Hair and head silhouette: color, length, front shape, side shape, back silhouette, bangs, side locks, tied hair, braids, buns, and visible accessories.
6. Costume and materials: garment layers, silhouette, collars, sleeves, belts, armor, jewelry, fabric, metal, transparency, trim, pattern, embroidery, wear, and material finish.
7. Body and composition: body type, posture, hand placement, action, crop, camera angle, framing, and subject placement.
8. Lighting and style: medium, rendering method, linework or texture density, palette, contrast, color grading, lens feel, and atmosphere.

Use specific eye and expression cues instead of broad mood words. Terms like `gentle`, `cold`, `beautiful`, or `elegant` are not enough for likeness. Prefer concrete language such as clear reflective eyes, bright catchlights in both eyes, soft focused gaze, slightly downcast eyes, subtle breathing life in the face, natural micro-expression, or restrained emotional expression when visible or desired.

### Reference Image Roles

When one or more images are provided, assign each image a role before writing the prompt pack:

```text
Image 1 controls face identity, expression, hair silhouette, and age impression.
Image 2 controls costume structure and materials only.
Image 3 controls pose only, not face, outfit, or background.
Image 4 controls lighting style only.
Image 5 controls background context only.
```

If the user labels the images, preserve those roles. If roles are obvious from context, state the inferred roles. If role ambiguity could change the face, costume identity, or character ownership, ask a short clarification before producing the final prompt pack.

Do not let one reference contaminate another role. A background reference must not change the face or outfit. A prop reference must not add logos, patterns, or materials to unrelated clothing. A style reference must not replace the locked character identity.

### OpenAI Prompt Pack Contract

For Character Model Mode, respond with this structure:

```markdown
**Mode**
Character Model Mode - OpenAI image prompt pack

**Reference image roles**
[Declare each image role and what it must not control]

**Character identity extraction**
Face identity: ...
Eye and expression identity: ...
Hair and head silhouette: ...
Costume and materials: ...
Body, pose, and composition: ...
Lighting and rendering style: ...
Stable anchors: ...
Variable or optional details: ...

**OpenAI Image Prompt Pack**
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

Write the prompt pack as complete natural language. Keep each field concise but explicit enough for OpenAI image generation.

### Composition Control

When the user asks for a specific crop, state it directly in `Prompt intent` and `Composition and camera`, then use `Must avoid` to block conflicting crops.

- Headshot: request close-up portrait, face focus, head and shoulders; avoid full body or distant camera.
- Bust or half body: request upper body with hands visible only when needed; avoid full-body framing if it weakens the face.
- Three-quarter body: request head to below knees, full costume readability, and enough facial detail.
- Full body: request feet visible, visible ground contact, straight or slight three-quarter body angle, and no cropped feet.

When both face likeness and full costume matter, prefer a three-quarter or medium-long character reference over an extreme distant full-body view.

### Must Avoid Rules

Use `Must avoid` to block:

- face identity drift, wrong age impression, wrong eye color, dead eyes, blank expression, doll-like face, or exaggerated smile when inappropriate
- hairstyle or silhouette changes, missing hair accessories, wrong headwear, or random new ornaments
- costume simplification, wrong garment category, wrong material, missing signature accessory, modern clothing when not intended, or extra jewelry
- crop failures such as missing feet, cropped body, wrong camera distance, or hidden hands when hands matter
- source contamination such as copied background, logos, readable text, duplicated character, repeated same face in the background, or unrelated motifs spreading onto clothing

For character images, the `Must avoid` field should prevent identity drift and reference contamination, not merely list generic quality problems.
## Scene Model Block

Use this block for pure scene, environment, background, landscape, architecture, interior, city, room, location, or setting reproduction. The goal is to preserve the existing scene as an OpenAI Scene Prompt Pack. Do not create a new scene, do not add major unseen story elements, and do not make people or characters the subject.

Scene reproduction is about preserving the scene's spatial identity. For scenes, the equivalent of character likeness is the combination of spatial layout, camera viewpoint, foreground/midground/background layers, environment anchors, lighting, weather, materials, color palette, and medium.

### Scene Reproduction Priority

When generating prompts for scene-centered images, prioritize these features in order:

1. Scene identity: the visible location type, such as forest path, palace hall, rainy alley, abandoned station, seaside cliff, mountain village, sci-fi corridor, bedroom, temple courtyard, or city skyline.
2. Spatial structure: open or enclosed space, corridor-like depth, central axis, left/right balance, layered elevation, stairs, road direction, room layout, building arrangement, entrances, exits, and major depth cues.
3. Camera viewpoint and composition: wide shot, establishing shot, aerial view, eye-level view, low angle, high angle, symmetrical composition, centered composition, rule of thirds, leading lines, or strong perspective.
4. Foreground, midground, and background layers: what sits closest to the camera, what defines the main space, and what appears in the distance.
5. Environment anchors: the major recognizable buildings, terrain, trees, roads, bridges, doors, windows, towers, cliffs, water, rails, signs, furniture, ruins, machines, or other fixed scene elements.
6. Lighting, time, and weather: light direction, softness, color temperature, time of day, rain, mist, snow, dust, smoke, haze, humid air, or clear atmosphere.
7. Materials and surface condition: wet pavement, cracked concrete, mossy stone, weathered wood, rusted metal, polished marble, reflective glass, rough bark, sand, mud, snow, or water reflections.
8. Color palette and atmosphere: cold blue night, warm golden sunset, muted earth tones, low saturation, high contrast, sacred, lonely, oppressive, serene, dreamlike, or cinematic mood.
9. Medium and finish: photorealistic environment, cinematic matte painting, anime background art, game environment concept art, architectural visualization, 3D render, or illustration.

If the prompt becomes too long, keep spatial structure, viewpoint, layer relationships, environment anchors, lighting, weather, and palette. Shorten generic decoration, repeated material terms, and broad quality boosters first.

### Scene Reproduction Boundaries

- Extract only what is visible or strongly implied by the reference.
- Do not invent new buildings, terrain, props, weather, era, culture, fantasy elements, portals, giant moons, vehicles, crowds, monsters, or story events.
- Do not make the scene grander, more complex, more magical, more futuristic, or more decorated unless the reference already supports it or the user explicitly requests a variant.
- Preserve the original crop and camera distance. If the reference is a wide establishing shot, keep it wide. If it is a small room corner, do not expand it into a full hall.
- Preserve the original light direction, time of day, weather, palette, and medium when visible.
- If people appear in the reference, include them only as optional scale cues such as `tiny distant silhouettes for scale` when they are important to the scene. Otherwise omit people and block character focus in `Must avoid`.
- If text, logos, UI, or specific signage appear, describe them generically as signage, screen glow, poster shapes, or storefront signs unless the user explicitly asks to reproduce readable text.
- Do not process character identity, face, expression, clothing, pose, or character-scene fusion in Scene Model Mode.

### Scene Importance Ranking

Before writing a Scene Model Mode prompt, rank scene features by reproduction importance. Use the ranking to decide prompt order and `Must avoid` protections.

Prioritize:

1. Spatial layout and camera perspective.
2. Foreground/midground/background layer structure.
3. Main architecture, terrain, road, water, or fixed environment anchors.
4. Lighting, weather, and surface state.
5. Color palette and mood.
6. Small props, signs, furniture, vehicles, plants, and decoration.

Mark features as core, major support, secondary, or incidental. Include core and major support features clearly in the OpenAI Scene Prompt Pack. Omit incidental details unless the user requests exhaustive extraction or the detail clarifies scale.

### OpenAI Scene Prompt Pack Contract

For Scene Model Mode, respond with this structure:

```markdown
**Mode**
Scene Model Mode - OpenAI scene prompt pack

**Reference image roles**
[Declare each image role and what it must not control]

**Scene identity extraction**
Scene identity: ...
Spatial layout and geography: ...
Foreground / midground / background: ...
Set dressing and fixed anchors: ...
Materials and surface state: ...
Lighting, weather, and atmosphere: ...
Camera and composition: ...
Stable anchors: ...
Variable or optional details: ...

**OpenAI Scene Prompt Pack**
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
Background depth:
Must preserve:
Must avoid:
Generation notes:
Suggested size:
```

Write the prompt pack as complete natural language. Use `Must avoid` to prevent spatial drift, wrong time or weather, distorted geometry, clutter, unwanted character focus, readable text, logos, and style drift.
## Item Model Block

Use this block for object, prop, product, artifact, vehicle, weapon, furniture, clothing item without a wearer, food, package, tool, collectible, or other item-centered reproduction. The goal is to preserve the item's usable visual identity as an OpenAI Item Prompt Pack rather than describe the whole image as a scene or character.

Item reproduction is about shape, construction, material, finish, and presentation. The equivalent of character likeness is the combination of recognizable silhouette, proportions, functional parts, surface details, colorway, scale cues, and camera angle.

### Item Reproduction Priority

When generating prompts for item-centered images, prioritize these features in order:

1. Item identity: object category, product type, prop role, artifact type, food type, furniture type, vehicle type, or tool type.
2. Silhouette and proportions: overall outline, size relationship, thickness, height, width, curves, angularity, symmetry, and distinctive profile.
3. Structural parts: handles, straps, hinges, buttons, lenses, wheels, blades, drawers, seams, panels, caps, fasteners, packaging flaps, or functional components.
4. Materials and surface finish: metal, plastic, glass, ceramic, leather, fabric, wood, paper, liquid, frosting, stone, rubber, matte, glossy, translucent, weathered, polished, worn, or scratched.
5. Colorway and markings: dominant colors, accents, patterns, labels, icons, symbols, decals, engraved details, stitching, trim, or printed areas.
6. Condition and use state: new, used, aged, damaged, folded, open, closed, assembled, disassembled, filled, empty, powered on, wet, dusty, or partially transparent.
7. Camera and presentation: product photo, catalog render, isolated object, tabletop shot, macro detail, orthographic view, three-quarter view, front view, side view, top-down view, scale reference, or turntable render.
8. Lighting and background support: studio lighting, softbox reflections, shadow under object, simple surface, neutral backdrop, showroom context, or minimal environmental context.
9. Medium and finish: photorealistic product photography, 3D product render, game prop concept art, anime item sheet, industrial design sketch, packaging mockup, or detailed illustration.

If the prompt becomes too long, keep item identity, silhouette, key structural parts, material, colorway, camera angle, and scale. Shorten decorative background, generic quality words, and incidental reflections first.

### Item Reproduction Boundaries

- Extract only what is visible or strongly implied by the reference.
- Do not invent extra accessories, packaging, logos, readable text, brand names, mechanisms, damage, lights, or decorative motifs unless the user asks.
- Do not turn an item into a character, mascot, full scene, or story event.
- Preserve the original camera angle and crop when the user wants reproduction.
- Treat hands, models, mannequins, shelves, rooms, or outdoor locations as context only unless the user asks to reproduce them.
- For clothing or accessories on a person, use Character Model Mode if the wearer identity, pose, or full outfit matters. Use Item Model Mode only when the garment/accessory itself is the target.
- For products with text or logos, describe text areas generically unless the user explicitly supplies text to reproduce. Avoid guessing brand identity.

### Item Importance Ranking

Before writing an Item Model Mode prompt, rank item features by reproduction importance. Use the ranking to decide prompt order and `Must avoid` protections.

Prioritize:

1. Object identity and category.
2. Silhouette and proportions.
3. Functional structure.
4. Materials, finish, colorway, and condition.
5. Camera angle, crop, scale, and product readability.
6. Fragile details that are likely to be omitted, simplified, deformed, or overdecorated.

Mark features as core, major support, secondary, or incidental. Include core and major support features clearly in the OpenAI Item Prompt Pack. Omit incidental details unless the user requests exhaustive extraction.

### OpenAI Item Prompt Pack Contract

For Item Model Mode, respond with this structure:

```markdown
**Mode**
Item Model Mode - OpenAI item prompt pack

**Reference image roles**
[Declare each image role and what it must not control]

**Item identity extraction**
Item identity: ...
Silhouette and proportions: ...
Structure and functional details: ...
Materials and surface finish: ...
Color, markings, and label policy: ...
Condition or state: ...
Scale and presentation: ...
Camera and composition: ...
Stable anchors: ...
Variable or optional details: ...

**OpenAI Item Prompt Pack**
Prompt intent:
Reference image roles:
Item identity lock:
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

Write the prompt pack as complete natural language. Use `Must avoid` to prevent object-category drift, broken geometry, wrong materials, wrong camera view, unwanted readable branding, accidental character focus, and scene takeover.
## Output Format

When the user sends an image and the mode is clear, choose the OpenAI prompt pack contract for that mode.

- Character Model Mode uses the OpenAI prompt pack structure defined in the Character Model Block.
- Item Model Mode uses the OpenAI item prompt pack structure defined in the Item Model Block.
- Scene Model Mode uses the OpenAI scene prompt pack structure defined in the Scene Model Block.

Do not output paired legacy prompt formats, model-parameter recipes, tag stacks, or numeric priority syntax. If the user asks for an older prompt format, explain briefly that this skill now maintains OpenAI prompt packs only, then provide the OpenAI prompt pack.

If the mode is ambiguous, ask a concise clarification before writing prompts:

```markdown
Choose a mode: Character Model Mode, Item Model Mode, or Scene Model Mode?
```

## Default Avoidance Guidance

For every mode, write a `Must avoid` field that blocks the likely failure modes for that target:

- Character: identity drift, reference contamination, crop failures, expression failures, costume simplification, unwanted text/logos, duplicated characters, and unrelated background transfer.
- Scene: spatial drift, wrong camera viewpoint, wrong time or weather, distorted geometry, clutter, unwanted character focus, readable text, logos, and style drift.
- Item: object-category drift, broken geometry, wrong materials, wrong camera view, unwanted readable branding, accidental character focus, and scene takeover.
## Examples

User: "Extract an OpenAI image prompt pack from this portrait."

Response:

```markdown
**Mode**
Character Model Mode - OpenAI image prompt pack

**Reference image roles**
Image 1 controls the character's face identity, expression, hair silhouette, outfit structure, and lighting mood.

**Character identity extraction**
Face identity: young woman with soft oval face, gentle jawline, natural skin texture, and restrained expression.
Eye and expression identity: focused reflective eyes, calm gaze, subtle mouth tension, not smiling broadly.
Hair and head silhouette: shoulder-length dark hair with soft loose strands framing the face.
Costume and materials: dark raincoat with simple collar and wet fabric highlights.
Body, pose, and composition: upper-body portrait, centered in a rainy night street.
Lighting and rendering style: cinematic night photography, neon rim light, wet reflections, shallow depth of field.
Stable anchors: face shape, calm reflective gaze, dark hair silhouette, raincoat, rainy neon street mood.
Variable or optional details: exact storefront signs, background pedestrians, rain intensity.

**OpenAI Image Prompt Pack**
Prompt intent: Create a cinematic upper-body portrait preserving the character identity from Image 1.
Reference image roles: Image 1 controls face identity, hair silhouette, outfit structure, and lighting mood.
Character identity lock: Preserve the same soft oval face, calm reflective eyes, dark hair silhouette, and restrained expression.
Face and expression: Keep the eyes alive with subtle catchlights and a focused gaze; keep the mouth relaxed with slight tension.
Hair and head silhouette: Preserve the shoulder-length dark hair and loose face-framing strands.
Costume and materials: Preserve the dark raincoat, simple collar, and wet fabric highlights.
Body, pose, and action: Upper-body portrait, standing still, relaxed shoulders.
Composition and camera: Centered portrait with shallow depth of field and visible rainy street context.
Lighting and rendering style: Cinematic night lighting with soft neon rim light and wet pavement reflections.
Background or scene context: Rainy city street at night, signs treated as unreadable light shapes.
Must preserve: Face identity, eye expression, hair silhouette, raincoat, and rainy neon mood.
Must avoid: Do not change the face, add a broad smile, crop the head, add readable text, duplicate the character, or copy unrelated background details.
Generation notes: Prioritize facial identity and living expression over background complexity.
```
