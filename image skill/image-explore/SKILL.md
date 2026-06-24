---
name: image-explore
description: Transform existing Stable Diffusion character or scene prompts into new usable prompt concepts. Use Character Module to explore, redesign, evolve, invert, or originalize a character while avoiding direct cloning. Use Scene Module to modify, expand, reduce, restage, or reimagine an existing environment prompt while preserving selected spatial DNA, camera viewpoint, composition, lighting, and scene usability for later character-scene fusion.
---

# Image Explore

## Overview

Transform an existing image-derived prompt, character prompt, scene prompt, or visual concept into a new Stable Diffusion prompt concept.

This skill has two independent modules:

- **Character Module**: transform a reference character prompt into a new original character prompt. Preserve useful aesthetic DNA, but intentionally change enough identity-defining traits that the output becomes a new person rather than a reproduction of the reference.
- **Scene Module**: transform an existing scene, environment, background, location, or spatial prompt into a modified, expanded, reduced, restaged, or reimagined environment prompt while preserving selected spatial DNA.

The two modules must not interfere with each other. Character Module must not redesign the environment except as light context for the character. Scene Module must not design, transform, pose, or integrate characters. Both modules are preparation tools for a future character-scene fusion skill.

Use this skill with `$stable-diffusion-image-prompter` when the input is an image and no prompt has been extracted yet.

## Shared Output Requirement

For both Character Module and Scene Module, always include image size suggestions unless the user explicitly asks for only positive and negative prompts. Recommend sizes based on composition:

- Portrait, bust, or upper-body character: `1024x1536`, `832x1216`, or another vertical ratio.
- Full-body single character: `1024x1536` or `1216x1728`.
- Two characters or horizontal action: `1536x1024`, `1344x1024`, or another wide ratio.
- Wide scene, street, landscape, room, stage, booth, or environment background: `1536x1024`, `1344x768`, or another horizontal ratio.
- Square icon, avatar, design study, or compact concept: `1024x1024`.
- If later character-scene fusion is likely, prefer a size that preserves enough empty space and matches the intended final composition.

## Module Choice

Before generating the final prompt, choose the correct module:

- Use **Character Module** when the user asks to modify, redesign, originalize, evolve, or create a person, character, portrait, outfit, face, body, pose, or character identity.
- Use **Scene Module** when the user asks to modify, expand, reduce, restage, or recreate a scene, environment, background, location, room, city, landscape, stage, booth, photography area, or pure setting.
- Ask a short clarification only when the input mixes character and scene goals and the user's priority is unclear.
- If the user explicitly says character-scene fusion, character placement, or inserting a person into a scene, do not solve that inside this skill. Prepare the requested character prompt or scene prompt only, and state that fusion belongs to the later integration skill.

## Character Module

### Required Character Mode Choice

Before generating the final character prompt, ask the user which exploration mode to use unless they already gave an unambiguous mode or direction. Keep the question short and offer exactly these five choices:

1. Soft Evolution - preserve the original mood while changing identity, outfit, or scene.
2. Major Redesign - keep only a few visual DNA elements and greatly change face, role, costume, or era.
3. Opposite Character - create a deliberate contrast such as holy to dangerous, cold to gentle, noble to wanderer.
4. Same World, New Person - create another person from the same setting or faction without making the same character.
5. Full Originalization - keep only broad art style or design language; make the person fully new.

If the user says "completely different person", prefer Full Originalization. If the user says "same world", prefer Same World, New Person. If the user asks for a strong change but still connected to the reference, prefer Major Redesign.

Load `references/transformation-modes.md` when applying a selected mode.

### Character Workflow

1. Inspect the user's input.
   - If the user supplied an image, first produce or request a source prompt using `$stable-diffusion-image-prompter`.
   - If the user supplied a positive prompt, negative prompt, or visual description, use it as the source.
2. Ask for the exploration mode before final generation unless it is already clear.
3. Extract source visual DNA:
   - Face and expression
   - Hair
   - Outfit and materials
   - Accessories and props
   - Role, archetype, or social position
   - Mood and personality
   - Scene and worldbuilding
   - Composition, camera, and lighting
   - Art style, rendering, and color language
4. Decide what to preserve, mutate, replace, and block.
5. Generate the new character concept and Stable Diffusion prompts.
6. Add anti-copy negative prompt terms that prevent cloning the source character.
7. Rank prompt priorities and assign weights for Stable Diffusion use:
   - Identify the highest-priority identity anchors, scene anchors, composition anchors, lighting anchors, style/rendering anchors, and detail anchors.
   - Separate must-preserve elements from optional descriptive details.
   - Use weights only where they clarify generation priority; avoid over-weighting every phrase.
   - Keep the strongest weights for the central transformation goal and key character identifiers. Do not solve character-scene fusion inside Character Module.
   - Recommended weight ranges:
     - `1.45-1.55` for non-negotiable character generation goals.
     - `1.30-1.45` for key identity anchors, signature hair/outfit traits, perspective, and lighting.
     - `1.15-1.30` for supporting style, pose, materials, expression, and environmental details.
     - Unweighted text for normal descriptive details.
   - Order the final positive prompt from most important to least important:
     1. Image type, medium, and transformation goal.
     2. Character identity anchors and originality constraints.
     3. Hair, face, eyes, outfit, body language, and accessories.
     4. Optional background context, character composition, camera distance, and lighting.
     5. Camera, rendering, texture, color, and detail quality.
   - Order the negative prompt from most dangerous failure modes to least dangerous:
     1. Quality failures.
     2. Identity-copy or source-cloning failures.
     3. Anatomy and face failures.
     4. Scene integration and perspective failures.
     5. Style drift, unwanted objects, and minor details.

Load `references/character-design-dimensions.md` when the redesign needs richer character variation or when the first concept feels too close to the source.

### Character Originality Rules

Do not treat the reference as a face likeness target. Avoid preserving the exact face, exact outfit, exact identity, or exact named character unless the user explicitly asks for a light variant.

For any mode stronger than Soft Evolution:

- Change at least three identity-defining dimensions, such as face shape, eye expression, hairstyle, outfit category, profession, social role, age impression, era, faction, or body language.
- Preserve style, color logic, motif language, worldbuilding logic, or lighting before preserving facial likeness.
- Add negative terms against copying: `same face`, `identical character`, `copy of reference`, `clone`, `same outfit`, `same hairstyle`, and mode-specific drift terms.

When the source may depict a real person, do not create a near likeness. Transform toward a fictional person with different facial structure and identity anchors.

### Character Output Format

Respond in the user's language. For Chinese users, translate section labels naturally and keep useful Stable Diffusion tags in English.

Use this structure:

```markdown
**Source visual DNA**
[source visual DNA worth preserving]

**Exploration mode**
[selected mode and one-sentence transformation intent]

**New character concept**
[short original character concept]

**Prompt priority and weights**
1. Core generation goal: ...
2. Character identity anchors: ...
3. Optional background context anchors: ...
4. Lighting, perspective, and camera anchors: ...
5. Supporting details: ...

**Positive prompt**
[comma-separated prompt for the new original character, ordered from highest to lowest priority and using selective Stable Diffusion weights]

**Negative prompt**
[quality negatives plus anti-copy and identity-drift negatives, ordered from highest-risk failures to lower-risk failures]

**Preserved elements**
[style, motif, mood, color, lighting, composition, or worldbuilding elements kept]

**Changed elements**
Face: ...
Hair: ...
Outfit: ...
Role: ...
Mood: ...
Scene: ...

**Optional variants**
1. ...
2. ...
3. ...
```

If the user asks for a shorter answer, provide only the selected mode, positive prompt, and negative prompt.

## Scene Module

### Scene Module Purpose

Transform an existing scene prompt, environment prompt, image-derived scene prompt, or visual scene concept into a new usable environment prompt. The goal is not to reproduce the original scene exactly, but to preserve selected spatial DNA while changing the scene according to the user's direction.

Scene Module should prepare clean, controllable environments for later character-scene fusion. It should control space, camera, composition, scale, lighting, materials, atmosphere, and empty areas. It must not design character identity, facial features, character pose, or character-scene contact.

Camera position and shooting angle are important scene anchors. Even if a later fusion skill may adjust them slightly, Scene Module should define them clearly up front. Later changes should be small refinements, not a complete camera redesign, unless the user explicitly requests a new camera angle.

### Required Scene Mode Choice

Before generating the final scene prompt, ask the user which scene exploration mode to use unless they already gave an unambiguous mode or direction. This requirement mirrors Character Module mode selection: if the user provides a scene prompt or asks for scene generation/modification but does not clearly explain the desired scene transformation goal, ask for the scene mode first instead of guessing. Keep the question short and offer exactly these six choices:

1. Scene Soft Adaptation - preserve the original layout and mood while adjusting use, decor, weather, time, material, or a few props.
2. Layout-Preserving Restage - preserve the original camera, perspective, foreground/midground/background structure, and composition while changing the scene theme.
3. Scale and Focus Correction - correct scene size, prop scale, set boundaries, central empty area, and usable action space.
4. Scene Expansion - expand the original scene outward with more surrounding space, architecture, depth, or worldbuilding.
5. Same World, New Location - create another location from the same visual world, era, lighting logic, material language, and atmosphere.
6. Full Environment Reimagining - keep only broad style or atmosphere; rebuild the location, structure, and purpose.

If the user says the set is too large, too small, too cluttered, too empty, unrealistic in scale, or needs room for later character insertion, prefer Scale and Focus Correction.

If the user says to keep the camera angle, match a screenshot, preserve the viewpoint, reproduce the framing, or change only the environment theme, prefer Layout-Preserving Restage.

If the user says same convention, same city, same world, same venue, or another area in the same setting, prefer Same World, New Location.

### Scene Workflow

1. Inspect the user's input.
   - If the user supplied an image, first produce or request a source scene prompt using `$stable-diffusion-image-prompter` Scene Model Mode.
   - If the user supplied a scene prompt, positive prompt, negative prompt, or visual description, use it as the source.
2. Select the Scene Module and scene exploration mode.
3. Extract source scene DNA:
   - Scene type and intended use
   - Spatial structure and layout
   - Camera position, shooting angle, lens feel, and crop
   - Foreground, midground, and background layers
   - Main environment anchors and fixed objects
   - Scale, set boundaries, empty areas, and usable action space
   - Materials and surface state
   - Lighting, time, weather, and atmosphere
   - Color palette, mood, medium, and rendering style
4. Decide what to preserve, modify, expand, reduce, replace, and block.
5. Generate the new environment concept and Stable Diffusion prompts.
6. Add scene-drift negative prompt terms that prevent wrong scale, wrong viewpoint, clutter, overdecoration, unwanted people, and wrong location type.
7. Rank prompt priorities and assign weights:
   - Identify the highest-priority spatial anchors, camera anchors, scale anchors, empty-area anchors, lighting anchors, style anchors, and material anchors.
   - Separate must-preserve elements from optional descriptive details.
   - Use weights only where they clarify generation priority; avoid over-weighting every object.
   - Keep the strongest weights for the central scene transformation goal, camera/viewpoint, scale correction, and major spatial anchors.
   - Recommended weight ranges:
     - `1.45-1.55` for non-negotiable scene goals, locked camera viewpoint, scale correction, or central spatial structure.
     - `1.30-1.45` for major scene anchors, foreground/midground/background layout, important materials, empty center, or set boundaries.
     - `1.15-1.30` for supporting lighting, palette, surface texture, props, atmosphere, and render details.
     - Unweighted text for normal descriptive details.
   - Order the final positive prompt from most important to least important:
     1. Image type, medium, and scene transformation goal.
     2. Scene identity, location type, and intended use.
     3. Spatial layout, scale, set boundaries, and empty/action area.
     4. Camera position, shooting angle, framing, perspective, and crop.
     5. Foreground, midground, background, fixed anchors, materials, lighting, color, and rendering.
   - Order the negative prompt from most dangerous failure modes to least dangerous:
     1. Quality failures.
     2. Wrong scene type, wrong scale, wrong camera angle, and wrong perspective.
     3. Clutter, overdecoration, blocked action area, or missing empty space.
     4. Geometry, material, lighting, and style drift.
     5. Unwanted people, character focus, text, logos, and minor details.

### Scene Mode Rules

#### Scene Soft Adaptation

Preserve the source scene's layout, camera distance, broad mood, and main environment anchors. Change only light-to-medium details such as usage, decor, weather, time of day, surface materials, or small props.

#### Layout-Preserving Restage

Preserve the original camera position, shooting angle, perspective, crop, subject-free composition, foreground/midground/background relationships, and major negative space. Replace the scene theme while keeping the underlying visual geometry.

Use explicit camera-control phrases when needed, such as `same camera position`, `same shooting angle`, `flat side-view composition`, `eye-level wide shot`, `orthographic-like perspective`, `minimal depth distortion`, `one-point perspective`, or `high-angle establishing shot`.

#### Scale and Focus Correction

Use when the scene has the right idea but the generated environment is too large, too small, too busy, too empty, unrealistic, or poorly focused.

Always define:

- The physical size of the set or environment.
- What area should remain usable for later character insertion.
- What scene elements should exist only near the action area.
- What surrounding space should remain visible.
- What should be blocked as too large, too grand, too cluttered, or too dominant.

Examples of useful phrases:

- `compact temporary convention photo booth`
- `small blue pool-lane mat only under and around the action area`
- `surrounding convention floor visible on all sides`
- `background booths kept at the edges`
- `clear central action area`
- `uncluttered center reserved for later character insertion`
- `not a full-size swimming pool`
- `not a huge stage`

#### Scene Expansion

Expand the source scene outward while preserving its style, camera logic, materials, atmosphere, and core anchors. Add plausible surrounding space, depth, side areas, architecture, or environmental continuation. Do not add characters unless the user explicitly asks for scale silhouettes.

#### Same World, New Location

Create a different location that feels like it belongs to the same world. Preserve era, material language, color logic, lighting style, atmosphere, and architectural or environmental motif, but change the actual place and layout.

#### Full Environment Reimagining

Preserve only broad style, mood, palette, medium, or atmosphere. Rebuild the location type, layout, purpose, and major anchors. Use this only when the user asks for a strong transformation or a fully new environment.

### Scene Boundaries

- Do not design character identity, face, hair, outfit, anatomy, or expression.
- Do not solve character-scene fusion, contact shadows around a specific character, body placement, or character pose matching inside Scene Module.
- You may reserve empty space or action space for future characters, but do not populate it with a main character.
- If people are useful only for scale, use generic terms such as `tiny distant silhouettes` and keep them optional. Otherwise block people in the negative prompt.
- Preserve the camera viewpoint and shooting angle when the user asks for scene adaptation based on a reference. If changes are needed, make them explicit and limited.
- Avoid making the scene grander, more complex, more cinematic, more futuristic, more decorated, or more crowded unless the user asks.
- When adapting a real-world prop set, distinguish between a full real location and a temporary set. For example, a convention pool photo area should not become a full-size swimming pool unless requested.
- If the user asks for center space, character insertion, compositing, or later placement, explicitly protect clear negative space in the prompt and block clutter.

### Scene Output Format

Respond in the user's language. For Chinese users, translate section labels naturally and keep useful Stable Diffusion tags in English.

Use this structure:

```markdown
**Source scene DNA**
[source scene DNA worth preserving]

**Scene exploration mode**
[selected mode and one-sentence transformation intent]

**New environment concept**
[short environment concept]

**Scene priority and weights**
1. Core scene goal: ...
2. Spatial layout anchors: ...
3. Camera and composition anchors: ...
4. Scale and empty-area anchors: ...
5. Lighting, material, and style anchors: ...

**Positive prompt**
[comma-separated prompt for the new environment, ordered from highest to lowest priority and using selective Stable Diffusion weights]

**Negative prompt**
[quality negatives plus scene-drift, wrong-scale, wrong-camera, clutter, unwanted-character, and style-drift negatives]

**Preserved elements**
[layout, camera, mood, palette, materials, lighting, composition, or worldbuilding elements kept]

**Changed elements**
Location type: ...
Scale: ...
Props and anchors: ...
Camera: ...
Lighting: ...
Style: ...

**Optional variants**
1. ...
2. ...
3. ...
```

If the user asks for a shorter answer, provide only the selected mode, positive prompt, and negative prompt.
