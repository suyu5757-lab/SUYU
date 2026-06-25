---
name: image-copy
description: Generate Stable Diffusion positive and negative prompts from user-provided images, photos, screenshots, references, or visual descriptions. Use when the user sends an image and asks for prompt extraction, image-to-prompt, SD/SDXL prompts, positive prompts, negative prompts, tags, keyword extraction, style replication, character reproduction prompts, item/object/product reproduction prompts, or scene reproduction prompts based on the image.
---

# Image Copy

## Overview

Convert an image into practical Stable Diffusion prompts. Focus on reusable visual keywords, not a literal caption: subject or scene identity, composition, medium, style, lighting, camera cues, color, quality tags, and likely failure-prevention negative prompts.

## Output Boundary

This skill outputs prompts, keyword breakdowns, mode decisions, and parameter suggestions only. Do not generate, render, create, or edit image files unless the user explicitly asks for image generation or image editing in the same request.

If the user provides an image, analyze it and return Stable Diffusion prompt text. Treat image generation as a downstream step outside this skill by default.

This skill has three operating modes:

- **Character Model Mode**: reproduce a person-centered reference image as a reusable character prompt.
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
4. Produce a positive prompt, a negative prompt, and optional short notes.
5. Keep prompts comma-separated and directly usable in Stable Diffusion.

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
- For older SD 1.5/anime workflows, tag-like keywords are acceptable.
- Use weights only when helpful and sparingly, such as `(sharp focus:1.2)` or `(bad hands:1.3)`.
- Do not overload the prompt with every visible detail; prioritize terms that affect generation.

## Character Model Block

Use this block for portraits, character references, fashion portraits, full-body person images, and any person-centered image. The original portrait rules below belong to Character Model Mode.

## Character Prompt Rules

When the image is a portrait, character reference, fashion portrait, full-body person image, or any person-centered image, generate prompts as a character-reproduction template rather than a simple caption. The goal is to preserve the person's reusable visual identity, outfit structure, pose, lighting, and style across future generations.

For character reproduction, the face is the first identity check. If the face, eyes, and expression are weak, the whole image fails even when the clothing and background are correct. Prioritize facial likeness and living expression before costume complexity or scene decoration.

### Face And Expression Priority

When generating prompts for any person-centered image, always extract a dedicated face-and-expression block before costume or background details:

1. Face structure: face shape, cheek softness, jawline, chin, nose bridge, nose tip, lips, brow shape, and any visible facial proportions.
2. Eye identity: eye shape, iris color, eyelid shape, eye spacing, gaze direction, catchlights, moist reflection, eyelash style, and whether the eyes feel calm, sharp, distant, lively, shy, sad, proud, or restrained.
3. Expression and life: micro-expression, mouth tension, slightly parted or closed lips, subtle smile or sadness, breathing life, alertness, emotional focus, and whether the face should feel natural rather than doll-like.
4. Skin and makeup: skin tone, blush, under-eye softness, lip color, eyeliner, eyeshadow, and whether the finish is stylized 3D, anime, photographic, painterly, or matte.

Use specific eye and expression cues instead of only broad mood words. Terms like `gentle`, `cold`, `beautiful`, or `elegant` are not enough for likeness. Add concrete cues such as `clear moist reflective eyes`, `bright catchlights in both eyes`, `soft focused gaze`, `slightly downcast eyes`, `subtle breathing life in the face`, `natural face micro-expression`, or `restrained emotional expression` when visible or desired.

Avoid generic beauty drift. If the reference has a restrained, quiet, melancholic, sharp, innocent, mature, or distant expression, state that expression directly and add negative prompts that reject the wrong expression direction, such as `dead eyes`, `empty stare`, `blank expression`, `doll face`, `overly smiling`, or `seductive expression` when those would harm likeness.

### Positive Prompt Blocks

Build the positive prompt from these blocks, in this order:

1. Character identity: broad subject, gender presentation when visible, age range when visually relevant, genre, archetype, and overall temperament.
2. Medium and style: photo, cinematic still, anime, 3D render, donghua render, illustration, fashion editorial, concept art, or other visible medium.
3. Face and expression: face shape, eyes, iris color, eyelids, catchlights, gaze direction, eyebrows, skin tone, lips, micro-expression, makeup, and other stable facial identifiers. This block should be richer than the background block for any character-reproduction task.
4. Hair: color, length, texture, hairstyle, bangs, side locks, braids, ponytail, bun, hair flow, and visible hair accessories.
5. Headwear and signature accessories: crowns, hats, veils, masks, jewelry, gemstones, earrings, pendants, glasses, or other identity anchors.
6. Clothing body: garment category, silhouette, color layers, collars, sleeves, skirt/pants, fabric transparency, pattern, embroidery, and tailoring.
7. Armor, props, and structural costume details: shoulder pieces, chest ornaments, belts, weapons, tools, bags, gloves, buckles, badges, and other non-ordinary defining elements.
8. Body, pose, and composition: body type, posture, hand placement, action, close-up, bust shot, half body, full body, camera angle, framing, and subject placement.
9. Scene and background: room, street, landscape, architecture, props, foreground/background elements, time of day, weather, and atmosphere.
10. Lighting and color: key light, backlight, rim light, ambient light, color temperature, palette, contrast, grading, mood, and atmospheric effects.
11. Camera and depth: lens, focal length, aperture, bokeh, shallow depth of field, macro, wide angle, motion blur, or film grain when useful.
12. Materials and render quality: skin shader, hair strands, fabric texture, metal reflections, subsurface scattering, global illumination, ambient occlusion, sharp focus, and high-detail finish.

For portraits with multiple images of the same character, prioritize recurring traits across images over one-off scene details. If two backgrounds appear in the images, keep only the background requested by the user or provide clearly separated scene variants.

Do not let scenery and costume outvote the face. If the prompt is becoming long, keep facial identity, eye life, hairstyle, signature accessories, and outfit silhouette; shorten background props, generic quality words, and repeated material details first.

### Portrait Weighting Rules

Use weights to preserve identity and prevent the model from replacing the character's defining traits. Do not weight every phrase. Weight only traits that are visually important, easy for the model to omit, or central to the requested reproduction.

- `1.50-1.60`: must-keep identity anchors, such as a distinctive veil, mask, unusual armor, rare hairstyle, signature prop, or required eye color. Use this range sparingly.
- `1.35-1.45`: strong recognition traits, such as hairstyle, hair ornament, eye color, key jewelry, chest ornament, special clothing structure, or unusual costume silhouette.
- `1.20-1.30`: important but flexible traits, such as face shape, expression, skin tone, garment color, collar shape, sleeves, belt, skirt shape, or secondary accessories.
- `1.10-1.15`: minor refinements, such as lip color, small decorative details, subtle makeup, delicate texture, or slight expression cues.
- No weight: general quality tags, common scene terms, camera terms, ordinary lighting, and broad atmosphere unless the user specifically asks to lock them.

Prefer one strong weighted phrase over several overlapping weighted phrases. For example, use `(translucent purple face veil:1.5)` instead of weighting every word related to the veil. Avoid stacking many weights above `1.45`, because it can reduce composition flexibility and cause artifacts.

For face likeness, weight required eye color, gaze type, and living expression when they are central to the character. Use `1.35-1.45` for traits such as `misty gray-blue eyes`, `clear moist reflective eyes`, `calm restrained gaze`, or `bright catchlights in both eyes`. Use `1.20-1.30` for face shape, lip softness, blush, eyelid shape, and subtle makeup. Avoid pushing many facial traits to `1.55+`, because it can make the face stiff or artificial.

### Portrait Composition Control

When the user asks for a specific crop, include the crop early in the positive prompt and block conflicting crops in the negative prompt. Composition must be explicit for portrait generation because models often default to close-up or half-body images to preserve face detail.

- For headshots: use `close-up portrait`, `face focus`, `head and shoulders`, and avoid full-body terms.
- For bust or half body: use `bust shot`, `upper body`, `hands visible when needed`, and avoid full-body terms.
- For three-quarter body: use `(three-quarter full body portrait:1.5)`, `show body from head to below knees`, `medium-long shot`, `full costume visible`, and add negatives such as `headshot`, `bust shot`, `half body only`, `cropped body`, `missing lower body`.
- For full body: use `(full body:1.5)`, `feet visible`, `standing on visible ground`, `more distance from camera`, and block `close-up`, `portrait crop`, and `cropped feet`.

When both face likeness and full-body composition matter, prefer `three-quarter full body` or `medium-long shot` over extreme full body, because it preserves more facial detail.

### Portrait Negative Prompt Blocks

For person-centered images, build the negative prompt from these blocks:

1. Base quality failures: low quality, worst quality, blurry, out of focus, jpeg artifacts, noisy, oversaturated, overexposed.
2. Image pollution: watermark, signature, text, logo, captions, UI elements, unwanted borders.
3. Anatomy and face failures: bad anatomy, bad proportions, extra limbs, bad hands, extra fingers, missing fingers, fused fingers, distorted face, asymmetrical eyes, malformed eyes.
4. Identity drift prevention: missing or incorrect versions of the character's must-keep traits, such as missing veil, ordinary face mask, wrong iris color, short hair, missing crown, missing gemstone, missing armor, modern clothes, wrong outfit category, or wrong material.
5. Expression and face-life failures: dead eyes, dull eyes, empty stare, lifeless expression, blank expression, stiff face, doll face, mannequin, wax figure look, emotionless face, wrong emotion, overly smiling, seductive expression, or any expression that contradicts the reference.
6. Crop and composition failures when relevant: headshot, close-up portrait, bust shot, half body only, cropped body, missing lower body, cropped feet, or wrong camera distance.

Whenever a positive prompt uses a high-weight identity anchor, add a matching negative prompt that prevents omission or substitution. Examples:

```text
Positive: (translucent purple face veil:1.5)
Negative: (missing veil:1.55), (ordinary face mask:1.45)

Positive: (amethyst violet eyes:1.45)
Negative: (wrong iris color:1.5), (black eyes:1.4), (blue eyes:1.35)

Positive: (dark purple-gray layered feather pauldrons:1.5)
Negative: (missing shoulder armor:1.55), (incorrect feather pauldrons:1.45)
```

For portraits, the negative prompt should not only prevent bad image quality; it should also close the most likely ways the character can drift away from the reference.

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

When the user sends an image and the mode is clear, respond with this structure:

```markdown
**Mode**
Character Model Mode / Item Model Mode / Scene Model Mode

**Positive prompt**
[comma-separated positive prompt]

**Negative prompt**
[comma-separated negative prompt]

**Keyword breakdown**
Identity target: character / item / scene
Primary anchors: ...
Weighted anchors: ...
Composition: ...
Style: ...
Lighting: ...
Color/mood: ...
Stable anchors: ...
Variable or optional details: ...
Do not copy from references: ...

**Optional parameter suggestions**
Model/size/sampler/CFG: ...
```

If the user asks for a shorter answer, provide only positive and negative prompts.

If the mode is ambiguous, ask a concise clarification before writing prompts:

```markdown
请选择模式：人物模型板块、物品模型板块，还是场景模型板块？
```

## Default Negative Prompts

For Character Model Mode, start from this base and adapt it to the image:

```text
low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, text, logo, cropped, duplicate, deformed, distorted, bad anatomy, bad proportions, extra limbs, extra fingers, missing fingers, fused fingers, bad hands, malformed hands, distorted face, asymmetrical eyes, oversaturated, noisy, messy background
```

For Scene Model Mode, start from this base and adapt it to the image:

```text
low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, text, logo, messy composition, cluttered scene, flat background, no depth, bad perspective, warped perspective, distorted architecture, impossible geometry, inconsistent scale, floating objects, duplicated structures, random objects, inconsistent style, wrong location type, wrong time of day, wrong weather, wrong color palette, overdecorated, oversaturated, people, person, portrait, face focus, close-up character, main character, detailed human figure
```

For Item Model Mode, start from this base and adapt it to the image:

```text
low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, readable text, fake logo, incorrect logo, warped object, melted shape, broken silhouette, incorrect proportions, duplicated parts, missing parts, floating parts, impossible mechanism, wrong object type, wrong material, wrong colorway, overdecorated design, simplified design, cluttered background, cropped object, cut off item, wrong camera angle, harsh glare, no contact shadow, people, person, hands, face, model wearing the item, busy environment
```

For landscapes, products, architecture, abstract images, or pure scenes, remove anatomy-related negatives unless people or bodies are present and relevant.

## Examples

User: "Extract Stable Diffusion prompts from this portrait."

Response:

```markdown
**Mode**
Character Model Mode

**Positive prompt**
cinematic portrait of a young woman standing in a rainy city street at night, reflective wet pavement, neon signs, soft rim light, shallow depth of field, 85mm lens, natural skin texture, moody atmosphere, high detail, sharp focus

**Negative prompt**
low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, text, logo, bad anatomy, bad hands, extra fingers, distorted face, oversaturated, noisy

**Keyword breakdown**
Identity target: character
Primary anchors: young woman, portrait, standing
Weighted anchors: none
Composition: centered composition, shallow depth of field
Style: cinematic photo, night street photography
Lighting: neon light, rim light, reflections
Color/mood: cool colors, rainy, moody
Stable anchors: young woman, rainy night street, neon reflections
Variable or optional details: exact storefront signs, background pedestrians, rain intensity
Do not copy from references: none
```

User: "Extract a scene reproduction prompt from this image."

Response:

```markdown
**Mode**
Scene Model Mode

**Positive prompt**
pure environment background, cinematic environment concept art of a narrow rain-soaked neon alley at night, deep one-point perspective, wet reflective pavement in the foreground, dense storefronts and glowing signs in the midground, dark high-rise silhouettes in the background, cluttered cables and pipes along the walls, blue and magenta neon reflections, humid rainy air, mist and light haze, detailed urban textures, coherent perspective, sharp focus

**Negative prompt**
low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, readable text, logo, messy composition, flat background, no depth, bad perspective, warped perspective, distorted architecture, floating objects, random props, wrong time of day, dry pavement, people, person, portrait, face focus, main character

**Keyword breakdown**
Identity target: scene
Primary anchors: narrow neon alley, wet pavement, storefronts, high-rise background
Weighted anchors: narrow rain-soaked neon alley with deep perspective
Composition: wide environment view, deep one-point perspective
Style: cinematic environment concept art
Lighting: blue and magenta neon light, rainy reflections
Color/mood: cool night palette, humid, moody
Stable anchors: narrow alley, wet reflective pavement, neon-lit storefront depth
Variable or optional details: exact sign shapes, cable placement, distant building silhouettes
Do not copy from references: readable text, logos, people as main subjects
```
