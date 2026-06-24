---
name: image-blending
description: Fuse character prompts and scene/environment prompts into one coherent Stable Diffusion prompt. Use when the user wants to place a character into a scene, combine a person and environment, harmonize character and background style, match camera perspective, determine placement/composition, infer lighting and shadows, add contact shadows, or prevent pasted-on/collage-looking character-scene results.
---

# Image Blending

## Purpose

Combine a prepared character prompt and a prepared scene prompt into one unified Stable Diffusion prompt. The goal is not to redesign the character or rebuild the scene, but to make them feel like one coherent image through unified style, camera perspective, placement, scale, lighting, shadows, contact, occlusion, depth, and compositing control.

## Input Routes

Use **Prompt-First Route** when the user provides an existing positive prompt, negative prompt, character prompt, scene prompt, or fusion prompt. Treat supplied prompts as the source of truth unless the user asks for a rebuild.

Use **Image-First Route** when the user provides images but no usable prompts. Identify each image role first: character source, scene source, pose reference, placement reference, lighting reference, realism reference, or style reference. Extract only the assigned purpose.

Use **Mixed Input Route** when the user provides prompts and images. Use the prompt as the editable draft and the images as grounding references for identity, scene, pose, camera, lighting, materials, or realism.

## Required Decisions

Before final fusion, confirm these only when missing:

1. **Style authority**: Character-led, Scene-led, or Balanced unified style.
2. **Placement and composition**: position, depth layer, crop, scale, pose relation, and ground contact.

If the user says to proceed directly, default to Balanced unified style and midground placement with visible ground contact.

## Fusion Workflow

1. Inspect all prompts, images, and user constraints.
2. Separate character anchors from scene anchors.
3. Preserve character identity anchors: face, hair, outfit, accessories, body type, expression, pose, signature colors, and locked traits.
4. Preserve scene identity anchors: location, layout, architecture, props, weather, lighting, materials, color palette, and atmosphere.
5. Diagnose conflicts in style, camera, scale, lighting, composition, and reference roles.
6. Choose unified style authority.
7. Define placement, crop, camera angle, lens feel, horizon line, perspective, scale, and ground contact.
8. Infer lighting from the scene: key light direction, softness, color temperature, ambient light, rim light, bounce light, reflections, and shadow direction.
9. Add contact shadow, cast shadow, ambient occlusion, foreground overlap, atmospheric haze, rain/snow/dust interaction, reflections, and depth-of-field integration when useful.
10. Build final positive and negative prompts.

## Reference Role Control

Do not copy reference images blindly. Use only the role assigned by the user:

- Scene reference: layout, venue type, scale, materials, lighting, props.
- Character reference: identity anchors, outfit, face, body, expression, pose.
- Pose reference: posture, limb placement, gesture, body angle, balance.
- Realism reference: camera feel, skin texture, cloth behavior, scale, live-photo cues.
- Lighting reference: direction, softness, contrast, color spill, shadow behavior.
- Style reference: line weight, rendering method, palette, finish.

Avoid copying unrelated identity, outfit, background, logos, readable text, or motifs.

## Prompt Construction

Positive prompt order:

1. Unified image goal and style authority.
2. Character identity and must-preserve anchors.
3. Scene identity and must-preserve anchors.
4. Placement, scale, crop, camera, horizon, and perspective.
5. Lighting, shadow, contact, occlusion, depth, reflections, and atmosphere.
6. Rendering, color grade, materials, lens, and quality finish.

Negative prompt order:

1. Fusion failures: pasted-on character, cutout edges, collage, separate background, flat compositing.
2. Camera and scale failures: wrong perspective, mismatched camera angle, floating body, incorrect scale, feet not touching ground.
3. Lighting failures: mismatched lighting, wrong light direction, missing contact shadow, missing cast shadow, no ambient occlusion.
4. Source contamination: duplicated main character, character source background copied into scene, repeated same face in background.
5. Character drift and anatomy failures.
6. Scene drift, clutter, readable text, logos, watermark, low quality.

## Useful Phrases

Style: unified character-led style, character rendered in the same style as the environment, balanced unified style, cohesive character and environment rendering, consistent texture density, unified palette.

Placement: standing on the visible ground plane, correct scale relative to the environment, matching camera angle, same horizon line, same lens feel, feet planted naturally, character placed in the midground, foreground elements partially overlapping the character.

Lighting: character lit by the same warm key light from upper left, natural contact shadow under the feet, cast shadow matching the scene light direction, ambient occlusion around the shoes, rim light matching the backlight, color spill from nearby neon signs.

## Output Format

Respond in the user's language:

```markdown
**Fusion inputs**
Character source: ...
Scene source: ...
Reference guidance: ...

**Fusion diagnosis**
Character style: ...
Scene style: ...
Main conflicts: ...
Unified style strategy: ...
Camera and placement strategy: ...
Lighting and shadow strategy: ...
Fusion risks to block: ...

**Final fusion plan**
Style authority: Character-led / Scene-led / Balanced unified style
Placement: ...
Composition: ...
Camera consistency: ...
Scale and contact: ...

**Positive prompt**
[comma-separated final fusion prompt]

**Negative prompt**
[fusion negatives plus adapted quality, anatomy, style, and scene-drift negatives]

**Suggested size**
[recommended resolution and reason]
```

For shorter requests, provide style authority, placement, positive prompt, negative prompt, and suggested size.
