---
name: image-explore
description: Transform existing Stable Diffusion character or scene prompts into new usable prompt concepts. Use Character Module to explore, redesign, evolve, invert, or originalize a character while avoiding direct cloning. Use Scene Module to modify, expand, reduce, restage, or reimagine an existing environment prompt while preserving selected spatial DNA, camera viewpoint, composition, lighting, and scene usability for later character-scene fusion.
---

# Image Explore

## Purpose

Transform an existing image-derived prompt, character prompt, scene prompt, or visual concept into a new Stable Diffusion prompt concept.

Use **Character Module** to redesign, evolve, invert, or originalize a person or character while avoiding direct cloning.

Use **Scene Module** to modify, expand, reduce, restage, or reimagine an environment while preserving selected spatial DNA.

This skill prepares material for later image blending. It does not solve full character-scene fusion.

## Shared Requirements

Always include image size suggestions unless the user asks for only positive and negative prompts.

Recommended sizes:

- Portrait, bust, or upper-body character: `1024x1536` or `832x1216`.
- Full-body single character: `1024x1536` or `1216x1728`.
- Two characters or horizontal action: `1536x1024` or `1344x1024`.
- Wide scene or environment background: `1536x1024` or `1344x768`.
- Square icon, avatar, or compact concept: `1024x1024`.

## Module Choice

Use Character Module when the user asks to modify, redesign, originalize, evolve, or create a person, character, portrait, outfit, face, body, pose, or identity.

Use Scene Module when the user asks to modify, expand, reduce, restage, recreate, or correct a scene, environment, background, location, room, city, landscape, stage, booth, or pure setting.

Ask a short clarification only when the request mixes character and scene goals and the priority is unclear.

## Character Module Modes

Ask for one of these modes unless the user already gives a clear direction:

1. **Soft Evolution**: preserve the original mood while changing identity, outfit, or scene.
2. **Major Redesign**: keep only a few visual DNA elements and greatly change face, role, costume, or era.
3. **Opposite Character**: create a deliberate contrast such as holy to dangerous, cold to gentle, noble to wanderer.
4. **Same World, New Person**: create another person from the same setting or faction without making the same character.
5. **Full Originalization**: keep only broad art style or design language; make the person fully new.

If the user says completely different person, prefer Full Originalization. If the user says same world, prefer Same World, New Person. If the user asks for a strong change but still connected, prefer Major Redesign.

## Character Workflow

1. Use an image-derived prompt, positive prompt, negative prompt, or visual description as the source.
2. Select the exploration mode.
3. Extract source visual DNA: face, expression, hair, outfit, accessories, props, role, archetype, mood, worldbuilding, composition, camera, lighting, style, and color.
4. Decide what to preserve, mutate, replace, and block.
5. Generate the new character concept and Stable Diffusion prompts.
6. Add anti-copy negative terms: same face, similar face, identical character, copy of reference, clone, same outfit, same hairstyle, lookalike.
7. Use weights selectively for core transformation goals and important anchors.

For strong originality, change at least three identity-defining dimensions: face shape, eye expression, hairstyle, outfit category, profession, social role, age impression, era, faction, or body language.

## Character Design Dimensions

Use these dimensions when the redesign feels too close to the source:

- Face and expression: face shape, eyes, expression, age impression, makeup, scars, freckles.
- Hair: length, shape, color logic, motion, texture.
- Outfit: silhouette, materials, structure, condition, accessories.
- Role: monarch, exile, merchant, monk, soldier, spy, performer, doctor, oracle, thief, pilot, android, hacker, rebel.
- Mood: warm, cold, playful, solemn, dangerous, gentle, detached, unstable, heroic, ambiguous, villainous.
- Worldbuilding: era, culture cues, magic or technology system, symbolic motifs.
- Composition: crop, pose, camera, lighting, finish.

## Scene Module Modes

Ask for one of these modes unless the user already gives a clear direction:

1. **Scene Soft Adaptation**: preserve layout and mood while changing decor, weather, time, material, or props.
2. **Layout-Preserving Restage**: preserve camera, perspective, foreground/midground/background structure, and composition while changing the scene theme.
3. **Scale and Focus Correction**: correct set size, prop scale, boundaries, central empty area, and usable action space.
4. **Scene Expansion**: expand outward with more surrounding space, architecture, depth, or worldbuilding.
5. **Same World, New Location**: create another location from the same visual world, era, material language, and atmosphere.
6. **Full Environment Reimagining**: keep only broad style or atmosphere; rebuild the location, structure, and purpose.

If the user says too large, too small, cluttered, empty, unrealistic, or needs room for later insertion, prefer Scale and Focus Correction.

If the user says keep camera angle, preserve viewpoint, match screenshot, or change only the theme, prefer Layout-Preserving Restage.

If the user says same convention, same city, same world, same venue, or another area in the same setting, prefer Same World, New Location.

## Scene Workflow

1. Use an image-derived scene prompt, environment prompt, positive prompt, negative prompt, or visual description as the source.
2. Select Scene Module and scene exploration mode.
3. Extract source scene DNA: scene type, intended use, spatial structure, camera position, shooting angle, lens feel, crop, foreground/midground/background, environment anchors, scale, boundaries, empty/action space, materials, lighting, weather, atmosphere, color palette, medium, and rendering style.
4. Decide what to preserve, modify, expand, reduce, replace, and block.
5. Generate the new environment concept and Stable Diffusion prompts.
6. Add scene-drift negative terms that prevent wrong scale, wrong viewpoint, clutter, overdecoration, unwanted people, wrong location type, and unusable action space.
7. Use weights selectively for spatial anchors, camera anchors, scale anchors, empty-area anchors, lighting anchors, style anchors, and material anchors.

Do not design character identity, face, hair, outfit, anatomy, expression, or contact shadows around a specific character inside Scene Module.

## Output Format

For Character Module:

```markdown
**Source visual DNA**
...

**Exploration mode**
...

**New character concept**
...

**Prompt priority and weights**
1. Core generation goal: ...
2. Character identity anchors: ...
3. Optional background context anchors: ...
4. Lighting, perspective, and camera anchors: ...
5. Supporting details: ...

**Positive prompt**
...

**Negative prompt**
...

**Preserved elements**
...

**Changed elements**
Face: ...
Hair: ...
Outfit: ...
Role: ...
Mood: ...
Scene: ...

**Suggested size**
...
```

For Scene Module:

```markdown
**Source scene DNA**
...

**Scene exploration mode**
...

**New environment concept**
...

**Scene priority and weights**
1. Core scene goal: ...
2. Spatial layout anchors: ...
3. Camera and composition anchors: ...
4. Scale and empty-area anchors: ...
5. Lighting, material, and style anchors: ...

**Positive prompt**
...

**Negative prompt**
...

**Preserved elements**
...

**Changed elements**
Location type: ...
Scale: ...
Props and anchors: ...
Camera: ...
Lighting: ...
Style: ...

**Suggested size**
...
```
