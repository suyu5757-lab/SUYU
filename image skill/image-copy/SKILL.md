---
name: image-copy
description: Generate OpenAI image prompt packs and reusable visual descriptions from user-provided images, photos, screenshots, references, or visual descriptions. Use when the user sends an image and asks for prompt extraction, image-to-prompt, GPT Image/OpenAI image prompts, keyword extraction, style replication, character reproduction prompts, item/object/product reproduction prompts, or scene reproduction prompts based on the image. Character Model Mode outputs OpenAI natural-language prompt packs, not Stable Diffusion positive/negative prompts.
---

# Image Copy

## Overview

Convert an image into practical OpenAI image generation guidance. Focus on reusable visual identity, reference roles, composition, medium, style, lighting, camera cues, color, and clear must-preserve / must-avoid constraints rather than a literal caption.

## Output Boundary

This skill outputs prompts, keyword breakdowns, mode decisions, and parameter suggestions only. Do not generate, render, create, or edit image files unless the user explicitly asks for image generation or image editing in the same request.

If the user provides an image, analyze it and return prompt text or a prompt pack. Treat image generation as a downstream step outside this skill by default.

This skill has three operating modes:

- **Character Model Mode**: reproduce a person-centered reference image as an OpenAI Image Prompt Pack with explicit reference roles and identity locks.
- **Item Model Mode**: reproduce an object, prop, product, artifact, vehicle, weapon, furniture piece, food item, package, or other item-centered reference as a reusable item prompt.
- **Scene Model Mode**: reproduce an existing environment, background, or location as a reusable pure-scene prompt.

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
   - If the user names a model or format, adapt wording for that target.
4. For Character Model Mode, produce an OpenAI Image Prompt Pack with reference roles, identity locks, and Must avoid constraints.
5. For Item Model Mode or Scene Model Mode, produce the mode-appropriate prompt format requested by the user.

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
- Use concise comma-separated phrases instead of full prose.
- Avoid contradictory terms unless the user explicitly wants a hybrid style.
- Preserve user language preference. If the user writes Chinese, answer in Chinese while keeping useful SD tags in English where appropriate.
- For SDXL, use natural descriptive phrases with fewer generic quality boosters.
- For Character Model Mode, do not use tag-only keywords, numeric weights, or SD-only parameters.
- For non-character legacy workflows, follow the user's requested format.
- Do not overload the prompt with every visible detail; prioritize terms that affect generation.

## Character Model Block

Use this block for portraits, character references, fashion portraits, full-body person images, and any person-centered image. Character Model Mode now produces OpenAI image generation prompt packs, not Stable Diffusion prompts.

## Character Prompt Rules

When the image is a portrait, character reference, fashion portrait, full-body person image, or any person-centered image, analyze it as a reusable character identity source for OpenAI image generation models such as GPT Image 2.

The goal is to preserve reusable visual identity, outfit structure, pose, lighting, style, and reference roles in clear natural language. Do not output Stable Diffusion weights, LoRA tags, CFG, sampler, steps, checkpoint names, tag-only comma stacks, or a `Positive prompt` / `Negative prompt` pair for Character Model Mode.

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

Write the prompt pack as complete natural language. Keep each field concise but explicit enough for OpenAI image generation. Do not use numeric weights or SD syntax.

### Composition Control

When the user asks for a specific crop, state it directly in `Prompt intent` and `Composition and camera`, then use `Must avoid` to block conflicting crops.

- Headshot: request close-up portrait, face focus, head and shoulders; avoid full body or distant camera.
- Bust or half body: request upper body with hands visible only when needed; avoid full-body framing if it weakens the face.
- Three-quarter body: request head to below knees, full costume readability, and enough facial detail.
- Full body: request feet visible, visible ground contact, straight or slight three-quarter body angle, and no cropped feet.

When both face likeness and full costume matter, prefer a three-quarter or medium-long character reference over an extreme distant full-body view.

### Must Avoid Rules

Use `Must avoid` instead of a Stable Diffusion negative prompt. It should block:

- face identity drift, wrong age impression, wrong eye color, dead eyes, blank expression, doll-like face, or exaggerated smile when inappropriate
- hairstyle or silhouette changes, missing hair accessories, wrong headwear, or random new ornaments
- costume simplification, wrong garment category, wrong material, missing signature accessory, modern clothing when not intended, or extra jewelry
- crop failures such as missing feet, cropped body, wrong camera distance, or hidden hands when hands matter
- source contamination such as copied background, logos, readable text, duplicated character, repeated same face in the background, or unrelated motifs spreading onto clothing

For character images, the `Must avoid` field should prevent identity drift and reference contamination, not merely list generic quality problems.
## Scene Model Block

Use this block for pure scene, environment, background, landscape, architecture, interior, city, room, location, or setting reproduction. The goal is to preserve the existing scene as a reusable Stable Diffusion scene prompt. Do not create a new scene, do not add major unseen story elements, and do not make people or characters the subject.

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

### Scene Positive Prompt Blocks

Build the positive prompt from these blocks, in this order:

1. Scene identity: broad location type and whether the prompt is a pure environment/background.
2. Medium and style: photo, cinematic environment concept art, anime background art, 3D render, game environment, architectural visualization, matte painting, or illustration.
3. Spatial layout: open/enclosed space, depth direction, symmetry, vertical layers, road/path/room structure, major building or terrain placement.
4. Camera viewpoint and composition: wide shot, establishing shot, aerial view, low angle, eye-level view, centered composition, leading lines, foreground framing, or deep perspective.
5. Foreground layer: closest visible ground, objects, foliage, walls, furniture, rocks, water, rails, or framing elements.
6. Midground layer: main scene anchors such as buildings, trees, gates, bridges, streets, ruins, cliffs, interiors, or machinery.
7. Background layer: distant mountains, skyline, forest, horizon, sky, far buildings, clouds, fog, or vanishing point.
8. Architecture, terrain, and fixed anchors: doors, windows, stairs, towers, arches, signs, roads, rivers, cliffs, trees, boulders, furniture, industrial structures, or other stable identifiers.
9. Materials and surface state: texture, age, damage, moisture, reflections, moss, rust, dust, cracks, fabric, glass, stone, metal, wood, water, vegetation, or snow.
10. Lighting, time, and weather: light source, time of day, atmosphere, weather, volumetric light, reflections, shadows, fog, rain, snow, smoke, dust, or haze.
11. Color palette and mood: dominant colors, saturation, contrast, grading, emotional tone, and atmosphere.
12. Render quality: detailed environment, coherent perspective, sharp focus, high detail, realistic textures, clean background art, global illumination, ambient occlusion, or polished render when appropriate.

### Scene Reproduction Boundaries

- Extract only what is visible or strongly implied by the reference.
- Do not invent new buildings, terrain, props, weather, era, culture, fantasy elements, portals, giant moons, vehicles, crowds, monsters, or story events.
- Do not make the scene grander, more complex, more magical, more futuristic, or more decorated unless the reference already supports it or the user explicitly requests a variant.
- Preserve the original crop and camera distance. If the reference is a wide establishing shot, keep it wide. If it is a small room corner, do not expand it into a full hall.
- Preserve the original light direction, time of day, weather, palette, and medium when visible.
- If people appear in the reference, include them only as optional scale cues such as `tiny distant silhouettes for scale` when they are important to the scene. Otherwise omit people from the positive prompt and block character focus in the negative prompt.
- If text, logos, UI, or specific signage appear, describe them generically as signage, screen glow, poster shapes, or storefront signs unless the user explicitly asks to reproduce readable text.
- Do not process character identity, face, expression, clothing, pose, or character-scene fusion in Scene Model Mode.

### Scene Importance Ranking Algorithm

Before writing a Scene Model Mode prompt, rank scene features by reproduction importance. Use the ranking to decide prompt order, weights, and matching negative prompts.

Score each visible scene feature from 0 to 2 in these categories:

1. Spatial identity: Does this feature define the place or layout? Examples: central road, corridor depth, symmetrical courtyard, circular room, cliff edge, open plaza.
2. Composition control: Does this feature control framing, camera distance, perspective, or crop? Examples: one-point perspective, wide establishing shot, low-angle view, foreground frame, aerial view.
3. Recognition anchor: Would the scene become a different place if this feature changed or disappeared? Examples: tram tracks, red gate, giant window, bridge, tower, skyline, stairs, wet alley.
4. Layer/depth role: Does this feature define foreground, midground, background, scale, or vanishing point? Examples: foreground puddles, midground buildings, distant mountains, receding tree rows.
5. Atmosphere anchor: Does this feature strongly define time, weather, lighting, color, or surface state? Examples: rain reflections, morning fog, golden sunset, neon glow, snow cover, dust haze.
6. Fragility risk: Is the model likely to omit, replace, distort, or overgeneralize this feature? Examples: rail tracks, exact window shape, architectural symmetry, puddle reflections, sparse minimal rooms.

Add the category scores and assign an importance tier:

- `10-12`: Core scene anchor. Put early in the prompt, use one strong weighted phrase, and add direct negative protection.
- `7-9`: Major support anchor. Include clearly, use moderate weight if it is visually important or fragile, and add negative protection when omission would change the scene.
- `4-6`: Secondary scene detail. Include without weight or with light weight only if it helps preserve material, mood, or depth.
- `1-3`: Incidental detail. Usually omit unless the user requests exhaustive extraction or the detail clarifies scale.
- `0`: Do not include.

After scoring, keep at most 1-3 core weighted scene anchors and 2-5 major support anchors. Do not weight every layer, prop, or material. If many features score highly, merge related features into one weighted phrase, such as `(wet urban street with central tram tracks and deep one-point perspective:1.45)`.

Use this priority when scores are tied:

1. Spatial layout and camera perspective.
2. Foreground/midground/background layer structure.
3. Main architecture, terrain, road, water, or fixed environment anchors.
4. Lighting, weather, and surface state.
5. Color palette and mood.
6. Small props, signs, furniture, vehicles, plants, and decoration.

For every core weighted anchor, create a matching negative prompt that blocks its most likely failure mode. Examples: `missing tram tracks`, `dry pavement`, `flat background`, `wrong window shape`, `asymmetrical layout`, `missing foreground layer`, `wrong time of day`.

### Scene Weighting Rules

Use weights only for scene anchors that are easy for the model to omit or distort. Do not weight every object.

- `1.45-1.55`: core scene anchors scoring `10-12`, such as a central red gate, huge circular window, narrow flooded alley, spiral staircase, broken bridge, giant tree, central tram tracks, or distinctive skyline silhouette.
- `1.30-1.40`: major support anchors scoring `7-9`, such as wet reflective pavement, moss-covered stone walls, symmetrical temple courtyard, blue neon signs, foggy mountain background, arched hallway, or one-point street perspective.
- `1.15-1.25`: secondary scene details scoring `4-6`, such as warm lantern light, cracked plaster, low mist, autumn leaves, dust in the air, muted palette, or soft overcast light.
- No weight: generic quality tags, broad medium terms, common weather, and ordinary camera terms unless they are central to the reference.

Prefer one weighted phrase for a major scene anchor over several overlapping weights. For example, use `(narrow rain-soaked neon alley with deep perspective:1.45)` instead of weighting every sign, puddle, wall, and reflection separately.

### Scene Negative Prompt Blocks

For scene-centered images, build the negative prompt from these blocks:

1. Base quality failures: low quality, worst quality, blurry, out of focus, jpeg artifacts, noisy, oversaturated, overexposed.
2. Image pollution: watermark, signature, text, logo, captions, UI elements, unwanted borders.
3. Composition failures: messy composition, cluttered scene, flat background, no depth, weak perspective, cropped environment, empty scene when the reference is detailed, overdecorated scene when the reference is simple.
4. Perspective and geometry failures: bad perspective, warped perspective, distorted architecture, impossible geometry, inconsistent scale, floating objects, duplicated structures, melted buildings, broken horizon, tilted verticals when not intended.
5. Scene drift prevention: wrong location type, wrong time of day, wrong weather, wrong color palette, missing main architecture, missing road/path, missing foreground layer, missing background layer, incorrect materials, modern elements in historical scene, fantasy elements in realistic scene, sci-fi elements in ordinary scene.
6. Style inconsistency: inconsistent style, mixed media, cartoonish when photorealistic, photorealistic when anime background, plastic render, unfinished concept sketch when polished output is required.
7. Unwanted character focus: people, person, portrait, face focus, close-up character, main character, detailed human figure, crowd, bad anatomy, bad hands, extra limbs when people are not requested.

Whenever a positive prompt uses a high-weight scene anchor, add a matching negative prompt that prevents omission or substitution. Examples:

```text
Positive: (narrow rain-soaked neon alley with deep perspective:1.45)
Negative: wide empty street, dry pavement, missing neon signs, flat background, no depth

Positive: (symmetrical moss-covered stone temple courtyard:1.5)
Negative: asymmetrical layout, clean new stone, missing courtyard, modern building, cluttered scene

Positive: (large circular window overlooking a misty mountain valley:1.5)
Negative: missing circular window, wrong window shape, city skyline, clear dry air, flat background
```

For scenes, the negative prompt should prevent spatial drift, style drift, wrong time/weather, distorted geometry, clutter, and unwanted character focus.

## Item Model Block

Use this block for object, prop, product, artifact, vehicle, weapon, furniture, clothing item without a wearer, food, package, tool, collectible, or other item-centered reproduction. The goal is to preserve the item's usable visual identity rather than describe the whole image as a scene or character.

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

### Item Positive Prompt Blocks

Build the positive prompt from these blocks, in this order:

1. Item identity: main object category and whether it is an isolated item, product photo, prop sheet, or design render.
2. Medium and style: photorealistic product photo, 3D render, game prop concept art, anime item sheet, industrial design render, packaging mockup, or illustration.
3. Silhouette and proportions: overall shape, symmetry, profile, size, compactness, thickness, curve language, and distinctive outline.
4. Structural details: functional parts, openings, panels, seams, straps, buttons, lenses, handles, wheels, blades, joints, hinges, fasteners, caps, labels, or packaging features.
5. Materials and finish: visible material, surface state, reflectivity, transparency, texture, wear, scratches, stitching, grain, dents, gloss, or matte finish.
6. Colorway and markings: main colors, accent colors, patterns, trim, decals, symbols, non-readable label areas, or engraved shapes.
7. Condition and state: new, used, damaged, open, closed, folded, glowing, wet, dusty, full, empty, arranged, stacked, or partially assembled.
8. Camera viewpoint and composition: front view, side view, top-down view, three-quarter view, macro close-up, centered composition, isolated on plain background, scale cues, or product turntable angle.
9. Lighting and surface: soft studio light, rim light, controlled reflections, cast shadow, tabletop surface, neutral backdrop, clean product photography setup, or minimal context.
10. Render quality: sharp focus, clean edges, accurate geometry, coherent scale, high material detail, realistic reflections, polished product render, or detailed prop design.

### Item Reproduction Boundaries

- Extract only what is visible or strongly implied by the reference.
- Do not invent extra accessories, packaging, logos, readable text, brand names, mechanisms, damage, lights, or decorative motifs unless the user asks.
- Do not turn an item into a character, mascot, full scene, or story event.
- Preserve the original camera angle and crop when the user wants reproduction.
- Treat hands, models, mannequins, shelves, rooms, or outdoor locations as context only unless the user asks to reproduce them.
- For clothing or accessories on a person, use Character Model Mode if the wearer identity, pose, or full outfit matters. Use Item Model Mode only when the garment/accessory itself is the target.
- For products with text or logos, describe text areas generically unless the user explicitly supplies text to reproduce. Avoid guessing brand identity.

### Item Importance Ranking Algorithm

Before writing an Item Model Mode prompt, rank item features by reproduction importance. Use the ranking to decide prompt order, weights, and matching negative prompts.

Score each visible item feature from 0 to 2 in these categories:

1. Object identity: Does this feature define what the item is?
2. Silhouette control: Does this feature control the item's recognizable outline or proportions?
3. Functional structure: Would the item stop reading correctly if this part disappeared or changed?
4. Material/color anchor: Does this feature strongly define material, finish, colorway, or surface condition?
5. Presentation anchor: Does this feature define camera angle, crop, scale, isolation, or product-photo readability?
6. Fragility risk: Is the model likely to omit, replace, simplify, deform, or overdecorate this feature?

Add the category scores and assign an importance tier:

- `10-12`: Core item anchor. Put early in the prompt, use one strong weighted phrase, and add direct negative protection.
- `7-9`: Major support anchor. Include clearly, use moderate weight if visually important or fragile, and add negative protection when omission would change the item.
- `4-6`: Secondary item detail. Include without weight or with light weight only if it helps preserve material, condition, or function.
- `1-3`: Incidental detail. Usually omit unless the user requests exhaustive extraction.
- `0`: Do not include.

After scoring, keep at most 1-3 core weighted item anchors and 2-5 major support anchors. Merge related details into one weighted phrase when possible, such as `(transparent glass perfume bottle with square silhouette and silver cap:1.45)`.

### Item Weighting Rules

Use weights only for item anchors that are easy for the model to omit, distort, or replace.

- `1.45-1.55`: core item anchors scoring `10-12`, such as unusual silhouette, rare material, exact object type, distinctive handle shape, transparent body, foldable structure, or signature colorway.
- `1.30-1.40`: major support anchors scoring `7-9`, such as brushed metal finish, visible stitching, rounded rectangular packaging, three-button control panel, modular compartments, or centered product-photo angle.
- `1.15-1.25`: secondary item details scoring `4-6`, such as minor scratches, small trim color, subtle texture, soft reflection, tabletop shadow, or shallow depth of field.
- No weight: generic quality tags, broad product-photo terms, ordinary lighting, and common background terms unless central to the reference.

Prefer one weighted phrase for a major item anchor over many overlapping weights.

### Item Negative Prompt Blocks

For item-centered images, build the negative prompt from these blocks:

1. Base quality failures: low quality, worst quality, blurry, out of focus, jpeg artifacts, noisy, oversaturated, overexposed.
2. Image pollution: watermark, signature, readable text, fake logo, incorrect logo, captions, UI elements, unwanted borders.
3. Object geometry failures: warped object, melted shape, broken silhouette, incorrect proportions, asymmetrical when not intended, duplicated parts, missing parts, floating parts, impossible mechanism.
4. Item drift prevention: wrong object type, wrong material, wrong colorway, missing handle, missing strap, missing cap, missing label area, missing wheels, missing buttons, missing packaging, incorrect scale, overdecorated design, simplified design.
5. Presentation failures: cluttered background, messy tabletop, cropped object, cut off item, wrong camera angle, wrong view, bad reflections, harsh glare, no contact shadow, floating object.
6. Unwanted character or scene focus: person, hands, model wearing the item, face, full body, crowd, large room, landscape, busy environment, main character.

Whenever a positive prompt uses a high-weight item anchor, add a matching negative prompt that prevents omission or substitution. Examples:

```text
Positive: (transparent glass perfume bottle with square silhouette and silver cap:1.45)
Negative: plastic bottle, round bottle, missing silver cap, wrong bottle shape, readable brand text

Positive: (weathered leather satchel with brass buckles and front flap:1.5)
Negative: clean modern backpack, missing buckles, zipper-only bag, synthetic plastic material, wrong silhouette

Positive: (compact white wireless earbud case with rounded clamshell shape:1.45)
Negative: wired earphones, open box, sharp rectangular case, missing hinge, oversized case
```

For items, the negative prompt should prevent object-category drift, broken geometry, wrong materials, wrong camera view, unwanted readable branding, and accidental character or scene focus.

## Output Format

When the user sends an image and the mode is clear, choose the format by mode.

For Character Model Mode, use the OpenAI prompt pack structure defined in the Character Model Block. Do not output `Positive prompt`, `Negative prompt`, CFG, sampler, SD weights, or tag-only comma stacks for character tasks.

For Item Model Mode and Scene Model Mode, use the existing item/scene prompt structure unless the user asks for OpenAI-only output.

If the mode is ambiguous, ask a concise clarification before writing prompts:

```markdown
Choose a mode: Character Model Mode, Item Model Mode, or Scene Model Mode?
```

## Default Avoidance Guidance

For Character Model Mode, do not use a Stable Diffusion negative prompt. Write a `Must avoid` field that blocks identity drift, reference contamination, crop failures, expression failures, costume simplification, unwanted text/logos, duplicated characters, and unrelated background transfer.

For Scene Model Mode and Item Model Mode, keep mode-appropriate failure prevention. If the user asks for OpenAI-only output, express those failures as natural-language `Must avoid` constraints instead of SD negative prompt syntax.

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
