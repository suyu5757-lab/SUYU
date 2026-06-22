---
name: stable-diffusion-image-prompter
description: Generate Stable Diffusion positive and negative prompts from user-provided images, photos, screenshots, references, or visual descriptions. Use when the user sends an image and asks for prompt extraction, image-to-prompt, SD/SDXL prompts, positive prompts, negative prompts, tags, keyword extraction, style replication, or text-to-image prompt engineering based on the image.
---

# Stable Diffusion Image Prompter

## Overview

Convert an image into practical Stable Diffusion prompts. Focus on reusable visual keywords, not a literal caption: subject, composition, medium, style, lighting, camera cues, color, quality tags, and likely failure-prevention negative prompts.

## Workflow

1. Inspect the image carefully before writing prompts.
2. Identify the generation target:
   - If the user wants to recreate the image, preserve the subject, composition, style, lighting, palette, and camera/viewpoint.
   - If the user wants inspiration from the image, keep the core aesthetic and omit incidental details.
   - If the user names a model or format, adapt wording for that target.
3. Produce a positive prompt, a negative prompt, and optional short notes.
4. Keep prompts comma-separated and directly usable in Stable Diffusion.

## Image Analysis Checklist

Extract only what is visible or strongly implied:

- Subject: person, object, creature, place, clothing, expression, pose, action.
- Scene: environment, time of day, weather, background, foreground.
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

## Portrait Prompt Rules

When the image is a portrait, character reference, fashion portrait, full-body person image, or any person-centered image, generate prompts as a character-reproduction template rather than a simple caption. The goal is to preserve the person's reusable visual identity, outfit structure, pose, lighting, and style across future generations.

### Positive Prompt Blocks

Build the positive prompt from these blocks, in this order:

1. Character identity: broad subject, gender presentation when visible, age range when visually relevant, genre, archetype, and overall temperament.
2. Medium and style: photo, cinematic still, anime, 3D render, donghua render, illustration, fashion editorial, concept art, or other visible medium.
3. Face and expression: face shape, eyes, iris color, eyebrows, gaze, skin tone, lips, expression, makeup, and other stable facial identifiers.
4. Hair: color, length, texture, hairstyle, bangs, side locks, braids, ponytail, bun, hair flow, and visible hair accessories.
5. Headwear and signature accessories: crowns, hats, veils, masks, jewelry, gemstones, earrings, pendants, glasses, or other identity anchors.
6. Clothing body: garment category, silhouette, color layers, collars, sleeves, skirt/pants, fabric transparency, pattern, embroidery, and tailoring.
7. Armor, props, and structural costume details: shoulder pieces, chest ornaments, belts, weapons, tools, bags, gloves, buckles, badges, and other non-ordinary defining elements.
8. Body, pose, and composition: body type, posture, hand placement, action, close-up, bust shot, half body, full body, camera angle, framing, and subject placement.
9. Scene and background: room, street, landscape, architecture, props, foreground/background elements, time of day, weather, and atmosphere.
10. Lighting and color: key light, backlight, rim light, ambient light, color temperature, palette, contrast, grading, mood, and atmospheric effects.
11. Camera and depth: lens, focal length, aperture, bokeh, shallow depth of field, macro, wide angle, motion blur, or film grain when useful.
12. Materials and render quality: skin shader, hair strands, fabric texture, metal reflections, subsurface scattering, global illumination, ambient occlusion, sharp focus, and high-detail finish.

For portraits with multiple reference images of the same character, prioritize recurring traits across images over one-off scene details. If two backgrounds appear in the references, keep only the background requested by the user or provide clearly separated scene variants.

### Portrait Weighting Rules

Use weights to preserve identity and prevent the model from replacing the character's defining traits. Do not weight every phrase. Weight only traits that are visually important, easy for the model to omit, or central to the requested reproduction.

- `1.50-1.60`: must-keep identity anchors, such as a distinctive veil, mask, unusual armor, rare hairstyle, signature prop, or required eye color. Use this range sparingly.
- `1.35-1.45`: strong recognition traits, such as hairstyle, hair ornament, eye color, key jewelry, chest ornament, special clothing structure, or unusual costume silhouette.
- `1.20-1.30`: important but flexible traits, such as face shape, expression, skin tone, garment color, collar shape, sleeves, belt, skirt shape, or secondary accessories.
- `1.10-1.15`: minor refinements, such as lip color, small decorative details, subtle makeup, delicate texture, or slight expression cues.
- No weight: general quality tags, common scene terms, camera terms, ordinary lighting, and broad atmosphere unless the user specifically asks to lock them.

Prefer one strong weighted phrase over several overlapping weighted phrases. For example, use `(translucent purple face veil:1.5)` instead of weighting every word related to the veil. Avoid stacking many weights above `1.45`, because it can reduce composition flexibility and cause artifacts.

### Portrait Negative Prompt Blocks

For person-centered images, build the negative prompt from these blocks:

1. Base quality failures: low quality, worst quality, blurry, out of focus, jpeg artifacts, noisy, oversaturated, overexposed.
2. Image pollution: watermark, signature, text, logo, captions, UI elements, unwanted borders.
3. Anatomy and face failures: bad anatomy, bad proportions, extra limbs, bad hands, extra fingers, missing fingers, fused fingers, distorted face, asymmetrical eyes, malformed eyes.
4. Identity drift prevention: missing or incorrect versions of the character's must-keep traits, such as missing veil, ordinary face mask, wrong iris color, short hair, missing crown, missing gemstone, missing armor, modern clothes, wrong outfit category, or wrong material.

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

## Output Format

When the user sends an image, respond with this structure:

```markdown
**Positive prompt**
[comma-separated positive prompt]

**Negative prompt**
[comma-separated negative prompt]

**Keyword breakdown**
Subject: ...
Composition: ...
Style: ...
Lighting: ...
Color/mood: ...

**Optional parameter suggestions**
Model/size/sampler/CFG: ...
```

If the user asks for a shorter answer, provide only positive and negative prompts.

## Default Negative Prompt

Start from this base and adapt it to the image:

```text
low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, text, logo, cropped, duplicate, deformed, distorted, bad anatomy, bad proportions, extra limbs, extra fingers, missing fingers, fused fingers, bad hands, malformed hands, distorted face, asymmetrical eyes, oversaturated, noisy, messy background
```

For landscapes, products, architecture, or abstract images, remove anatomy-related negatives unless people or bodies are present.

## Examples

User: "Extract Stable Diffusion prompts from this photo."

Response:

```markdown
**Positive prompt**
cinematic portrait of a young woman standing in a rainy city street at night, reflective wet pavement, neon signs, soft rim light, shallow depth of field, 85mm lens, natural skin texture, moody atmosphere, high detail, sharp focus

**Negative prompt**
low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, text, logo, bad anatomy, bad hands, extra fingers, distorted face, oversaturated, noisy

**Keyword breakdown**
Subject: young woman, portrait, standing
Composition: centered composition, shallow depth of field
Style: cinematic photo, night street photography
Lighting: neon light, rim light, reflections
Color/mood: cool colors, rainy, moody
```
