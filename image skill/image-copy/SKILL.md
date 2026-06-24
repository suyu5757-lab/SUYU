---
name: image-copy
description: Generate Stable Diffusion positive and negative prompts from user-provided images, photos, screenshots, references, or visual descriptions. Use when the user sends an image and asks for prompt extraction, image-to-prompt, SD/SDXL prompts, positive prompts, negative prompts, tags, keyword extraction, style replication, character reproduction prompts, or scene reproduction prompts based on the image.
---

# Image Copy

## Purpose

Convert a reference image into practical Stable Diffusion prompts. Focus on reusable visual keywords rather than literal captions: subject or scene identity, composition, medium, style, lighting, camera cues, color, quality tags, and failure-prevention negative prompts.

## Modes

Use **Character Model Mode** for portraits, people, outfits, faces, full-body images, fashion references, and character reproduction.

Use **Scene Model Mode** for environments, backgrounds, architecture, landscapes, interiors, rooms, cities, venues, and pure scene reproduction.

Ask which mode to use only when the user's intent is ambiguous.

## Multi-Image Logic

When multiple images show the same target, treat them as one combined reference. Preserve recurring traits as stable anchors. Treat one-off details as optional unless the user says they must be preserved. If one image is marked as main, use it for crop, pose, expression, lighting, and composition; use the others to reinforce identity, outfit, materials, or spatial details.

If an image is only a reference for pose, style, lighting, or scene, extract only that purpose and avoid copying unrelated identity, outfit, background, or style.

## Character Workflow

1. Identify broad subject, medium, style, face, expression, hair, outfit, accessories, pose, composition, background, lighting, camera, color, and render quality.
2. Prioritize facial likeness and living expression before costume complexity or background detail.
3. For face prompts, include concrete cues: face shape, eyes, eyelids, catchlights, gaze direction, brow shape, lips, skin tone, makeup, micro-expression, and emotional temperature.
4. Use selective weights only for important anchors such as eye color, veil, hairstyle, signature accessories, outfit silhouette, full-body crop, or required expression.
5. Add negative prompt terms that block likely identity drift: wrong eye color, missing accessory, wrong outfit category, dead eyes, blank expression, doll face, over-smiling, seductive expression, cropped body, missing feet, and anatomy failures.

## Scene Workflow

1. Identify location type, spatial layout, camera viewpoint, foreground/midground/background layers, fixed anchors, materials, lighting, weather, color palette, mood, and medium.
2. Preserve spatial identity before small decoration: layout, viewpoint, depth, environment anchors, lighting, and palette matter most.
3. Do not invent major unseen story elements, characters, buildings, vehicles, crowds, fantasy elements, or readable text unless requested.
4. Use selective weights for fragile scene anchors such as a central road, red gate, circular window, wet alley, tram tracks, symmetrical courtyard, or exact camera perspective.
5. Add negative prompt terms that block spatial drift: wrong location type, wrong time of day, wrong weather, dry pavement, missing foreground layer, flat background, bad perspective, distorted architecture, people, portrait, face focus, and clutter.

## Output Format

When the mode is clear, respond in the user's language with:

```markdown
**Mode**
Character Model Mode / Scene Model Mode

**Positive prompt**
[comma-separated prompt]

**Negative prompt**
[comma-separated prompt]

**Keyword breakdown**
Identity target: character / scene
Primary anchors: ...
Weighted anchors: ...
Composition: ...
Style: ...
Lighting: ...
Color/mood: ...
Stable anchors: ...
Variable or optional details: ...
Do not copy from references: ...
```

For shorter requests, provide only positive and negative prompts.

## Default Negatives

Character base: low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, text, logo, cropped, duplicate, deformed, distorted, bad anatomy, bad proportions, extra limbs, extra fingers, missing fingers, fused fingers, bad hands, malformed hands, distorted face, asymmetrical eyes, oversaturated, noisy, messy background.

Scene base: low quality, worst quality, blurry, out of focus, jpeg artifacts, watermark, signature, text, logo, messy composition, cluttered scene, flat background, no depth, bad perspective, warped perspective, distorted architecture, impossible geometry, inconsistent scale, floating objects, duplicated structures, random objects, inconsistent style, wrong location type, wrong time of day, wrong weather, wrong color palette, overdecorated, oversaturated, people, person, portrait, face focus, close-up character, main character, detailed human figure.
