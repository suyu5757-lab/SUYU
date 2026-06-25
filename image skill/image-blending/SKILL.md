---
name: image-blending
description: Fuse character, item/object/product, and scene/environment prompts into one coherent Stable Diffusion prompt. Use when the user wants character-scene fusion, character-item interaction, item-scene placement, or full character-item-scene integration; including placing a character into a scene, making a character hold/wear/use an item, placing an object into an environment, combining all three sources, harmonizing style, matching camera perspective, determining placement/composition, inferring lighting and shadows, adding contact shadows, or preventing pasted-on/collage-looking fusion results.
---

# Image Blending

## Overview

Combine prepared character, item, and scene prompts into one unified Stable Diffusion prompt. The goal is not to redesign the sources, but to make them feel like one coherent image through unified style, consistent camera perspective, clear placement, matching light, natural shadows, scale, occlusion, material interaction, and compositing control.

## Output Boundary

This skill outputs fusion plans, positive prompts, negative prompts, diagnosis, size suggestions, and optional prompt variants only. Do not generate, render, create, composite, or edit image files unless the user explicitly asks for image generation, image editing, or final image output in the same request.

If the user provides images or asks to combine sources, return a unified Stable Diffusion prompt and fusion guidance. Treat actual image generation as a downstream step outside this skill by default.

This skill supports four parallel fusion modules:

- **Character-Scene Fusion**: place a character into an environment.
- **Character-Item Fusion**: make a character hold, wear, carry, use, lean on, sit on, display, or otherwise interact with an item.
- **Item-Scene Fusion**: place an item, prop, product, artifact, vehicle, furniture piece, package, tool, or object into a scene.
- **Character-Item-Scene Full Fusion**: make a character interact with an item and integrate the combined character-item unit into a scene.

This skill also supports image-first fusion. The user may provide completed character images, item images, scene images, optional reference images, and written requirements without prepared prompts. In that case, extract or derive the needed character, item, and scene descriptions before building the final fusion prompt.

Use `$image-copy` first when the user provides raw images and no prompts have been extracted. Use `$image-explore` first when the character, item, or scene itself needs major redesign, expansion, simplification, productization, aging, or originalization before fusion.

## Fusion Modules

Choose one fusion module before writing the final prompt.

### Character-Scene Fusion

Use when the user wants a person, character, portrait subject, creature, or outfit-centered subject placed into an environment, background, room, landscape, venue, or pure scene.

Prioritize character identity and scene spatial identity together:

- Preserve character anchors: face, hair, outfit, accessories, body type, expression, pose, and user-locked traits.
- Preserve scene anchors: location type, layout, camera angle, ground plane, scale cues, foreground/midground/background, light sources, weather, materials, and atmosphere.
- Define character placement, crop, screen position, scale relative to the environment, ground contact, shadows, and foreground overlap.

### Character-Item Fusion

Use when the user wants a character to naturally hold, wear, carry, use, lean on, sit on, present, display, or physically interact with an item.

Prioritize close-contact plausibility:

- Preserve character anchors without letting the item overwrite the character's face, hair, body, or outfit identity.
- Preserve item anchors: object category, silhouette, proportions, functional parts, material, colorway, condition, and markings.
- Define interaction type, contact body part, grip/wear/attachment logic, item scale relative to the hand/head/torso/body, occlusion, pressure, and contact shadows.
- Treat the background as minimal context unless the user also asks for a scene.

### Item-Scene Fusion

Use when the user wants an object, prop, product, artifact, vehicle, furniture piece, food item, package, collectible, or tool placed into an environment.

Prioritize surface contact and environmental belonging:

- Preserve item anchors without turning the item into generic scene decoration.
- Preserve scene anchors without letting the item source overwrite the location, props, signs, or architecture.
- Define placement surface, scene layer, scale relative to scene anchors, perspective, contact shadow, reflection, dust/water/snow/mud interaction, and environmental wear.
- Avoid pasted-in product cutouts unless the user explicitly wants a clean product compositing look.

### Character-Item-Scene Full Fusion

Use when the user wants a character interacting with an item while both are integrated into a scene. Treat the character and item as an interaction unit first, then place that unit into the environment.

Fusion order:

1. Preserve the character's identity anchors.
2. Preserve the item's object anchors.
3. Define the character-item interaction: holding, wearing, carrying, using, leaning on, sitting on, displaying, or placed beside.
4. Place the combined character-item unit into the scene with shared camera, scale, lighting, shadows, and occlusion.

Prioritize the full scale chain:

- Item scale relative to character body part.
- Character scale relative to scene anchors.
- Item scale relative to scene surfaces and props.
- Scene lighting affecting both character and item.
- Item material or glow affecting the character only when relevant.

## Input Routing Modes

Choose the route from the user's inputs before asking clarifying questions.

### Prompt-First Route

Use this route when the user provides an existing positive prompt, negative prompt, character prompt, item prompt, scene prompt, or fusion prompt.

- Treat the supplied prompt as the primary source.
- Improve, explore, or revise the existing prompt according to the user's latest requirements.
- Use attached images as visual references, consistency checks, or source anchors only where the user says they matter.
- Do not discard a supplied prompt and start from image extraction unless the user asks for a full rebuild.
- If the user provides both a prompt and images, preserve the prompt's intended character, item, scene, style authority, and composition unless the images or latest instructions explicitly override them.

### Image-First Route

Use this route when the user provides images but no usable character, item, scene, or fusion prompt.

- Identify the image roles from the user's text first, such as character source, item source, scene source, pose reference, product reference, lighting reference, realism reference, venue reference, placement reference, or style reference.
- If the user does not label images but the roles are obvious from ordering and context, state the inferred roles briefly and continue.
- Use `$image-copy` conceptually to extract image-derived character, item, and scene descriptions before fusion.
- If the user asks for realism changes, expression changes, outfit condition changes, item productization, item aging, scene expansion, venue accuracy, scale correction, restaging, or other substantial pre-fusion changes, use `$image-explore` conceptually to transform those source descriptions before returning to fusion.
- Do not ask the user for prepared prompts when the provided images and written requirements are sufficient.

### Mixed Input Route

Use this route when the user provides both prompts and images.

- Use the prompt as the editable draft and the images as grounding references.
- Preserve prompt details that are not contradicted by the user's image instructions.
- Use images to correct missing visual anchors, camera consistency, lighting, shadows, material behavior, pose, facial expression, venue details, and reference-specific constraints.
- If a reference image is only meant for one purpose, extract only that purpose and block contamination from its identity, outfit, background, style, or unrelated details.

### Reference Role Control

Reference images are not automatically identity or style targets. Apply only the role assigned by the user.

- Scene reference: extract venue type, layout, scale, props, crowd density, material, lighting, and spatial realism, without copying unrelated style if the user says not to.
- Character reference: extract identity anchors, outfit, face, body type, expression, pose, or rendering only as requested.
- Item reference: extract object identity, silhouette, structure, material, colorway, condition, scale, camera view, and presentation only as requested.
- Pose reference: extract posture, limb placement, body angle, motion, balance, and gesture, not face, outfit, or background.
- Placement reference: extract screen position, scene layer, object/character scale, contact surface, and occlusion, not unrelated identity or style.
- Realism reference: extract skin texture, camera angle, lens feel, body scale, cloth behavior, or live-photography cues, not identity or costume.
- Lighting reference: extract light direction, softness, contrast, shadow behavior, bounce light, rim light, and reflection behavior.

## Scope Boundaries

This skill handles fusion and light integration refinement:

- Decide unified visual style across character and environment.
- Place the character in the scene with a clear composition plan.
- Make a character and item interact with plausible contact, grip, wear, attachment, occlusion, and scale.
- Place an item into a scene with plausible perspective, surface contact, reflections, material interaction, and environmental belonging.
- Integrate a character-item interaction unit into a scene.
- Match camera angle, distance, perspective, crop, and scale.
- Infer scene lighting and relight the character accordingly.
- Add contact shadows, cast shadows, ambient occlusion, reflected light, and environmental overlap.
- Produce a final positive prompt, negative prompt, and size suggestions.

Do not perform major character redesign, item redesign, productization, item aging, or scene redesign inside this skill. If the user wants to substantially change the person, outfit, identity, role, object category, object design, location, layout, world, or environment before fusion, route that part to `$image-explore` first, then return to fusion.

## Required User Decisions

Before producing the final fusion prompt, confirm the needed decisions unless the user has already specified them clearly.

### Fusion Module Choice

If the fusion pair or trio is unclear, ask the user to choose exactly one:

1. Character-Scene Fusion - place a character into a scene.
2. Character-Item Fusion - make a character interact with an item.
3. Item-Scene Fusion - place an item into a scene.
4. Character-Item-Scene Full Fusion - make a character interact with an item and integrate both into a scene.

If the user provides all three sources but does not specify the goal, prefer Character-Item-Scene Full Fusion only when the written request clearly implies all three should appear together. Otherwise ask which fusion module to use.

### Style Authority Choice

If the unified output style is not specified, ask the user to choose one style authority appropriate to the selected module:

1. Character-led style - adapt the scene to match the character's style.
2. Item-led style - adapt the character and/or scene to match the item's material/rendering/product style.
3. Scene-led style - adapt the character and/or item to match the scene's style.
4. Balanced unified style - merge sources into a consistent shared style.

Do not guess the style authority when it is unclear and the user has not asked for a direct result. This decision controls medium, linework, rendering, texture, color grading, and quality tags.

### Placement And Composition Choice

Ask only for the placement details required by the selected module.

For Character-Scene Fusion, if character placement or composition is not specified, ask where and how the character should appear. Keep the question short and request:

- Position: center, left third, right third, foreground, midground, or background.
- Crop: close-up, bust, half body, three-quarter body, full body, or distant figure.
- Relation to the environment: standing on ground, sitting, leaning, walking through, framed by foreground objects, or other specified contact.

For Character-Item Fusion, if the interaction is not specified, ask how the item relates to the character:

- Interaction: holding, wearing, carrying, using, leaning on, sitting on, presenting, attached to costume, or placed beside.
- Contact point: hand, shoulder, head, face, waist, back, feet, lap, table near character, or other body/surface point.
- Visibility: item fully visible, partly hidden by hand/body/clothing, close-up detail, or full character with item.

For Item-Scene Fusion, if item placement is not specified, ask where the item sits in the environment:

- Scene layer: foreground, midground, background, center, left third, right third, shelf, wall, floor, table, display case, road, water, snow, sand, or another surface.
- Role: hero object, subtle prop, abandoned object, product display, installed object, environmental clue, or scale cue.
- Scale: realistic small object, human-scale object, oversized installation, or user-specified size.

For Character-Item-Scene Full Fusion, ask for both the character-item interaction and the scene placement when missing.

Do not produce the final fusion prompt until placement and composition are clear, unless the user asks for a direct result and the default placement rules apply. Camera consistency depends on this decision.

### Default Decision Rules

If the user explicitly asks to proceed directly, explicitly says the assistant may decide, or explicitly asks for a fast usable result, use `Balanced unified style` as the default rendering authority and state that choice briefly. For full fusion, use scene-led lighting by default because the scene usually determines believable illumination.

Selecting this skill and providing images without written instructions does not count as permission to make default decisions. In that case, ask for style authority first: character-led style, scene-led style, or balanced unified style. Continue only after the user answers.

If placement is not specified but the user explicitly asks for a direct result:

- Character-Scene Fusion: default to midground character placement with visible ground contact. Choose crop from the scene context: bust for tight interiors, three-quarter body for character-focused scenes, and full body for wide environments.
- Character-Item Fusion: default to the character naturally holding or presenting the item at chest or waist height, with visible hand contact and correct item scale.
- Item-Scene Fusion: default to the item placed in the midground on a visible surface with clear contact shadow and scene-led lighting.
- Character-Item-Scene Full Fusion: default to the character naturally holding or using the item, placed in the scene midground with visible ground contact, item-hand contact, and scene-led lighting.

If the user provides only images and no written placement or composition instruction, ask for placement and composition after style authority is selected. Do not infer placement solely from image order or skill selection.

If the user provides images plus written requirements that clearly define style authority, character placement, crop, pose, scene relationship, or reference-image usage, do not ask for prepared prompts or repeat those decisions. Proceed through the image-first or mixed input route and produce the fusion prompt.

If the user provides an existing prompt and asks for improvement, exploration, or a final version, do not ask for image extraction first. Revise the supplied prompt directly, using images only as supporting references unless the user says the prompt should be rebuilt from the images.

If a required source for the selected module is missing, ask for the missing character, item, or scene input before producing the final fusion prompt.

### Conflict Handling

If the character prompt, scene prompt, reference images, or user instructions contain a meaningful conflict, report the conflict briefly and ask the user which source should take priority before producing the final fusion prompt.

Meaningful conflicts include incompatible style authority, contradictory camera angle or crop, impossible placement, conflicting character-item interaction, conflicting item scale, incompatible lighting direction, mutually exclusive weather or time of day, identity-changing character edits, object-category-changing item edits, scene layout changes that break the environment anchor, or a reference image that contradicts the written instruction.

When asking, present the conflict as concrete choices, such as character source, scene source, reference image, or latest user instruction. Do not silently resolve meaningful conflicts unless the user explicitly says the assistant may decide.

## Optional Reference Images

The user may provide extra reference images for pose, placement, composition, lighting, or style. Use reference images as structural guidance, not as identity cloning targets, unless the user explicitly asks otherwise.

Extract only the relevant reference guidance:

- Pose reference: body posture, limb placement, weight distribution, head angle, gaze direction, movement, gesture.
- Placement reference: screen position, character scale, item scale, foreground/midground/background layer, empty space, crop, camera distance, contact surface.
- Lighting reference: key light direction, shadow direction, rim light, bounce light, contrast, color temperature.
- Style reference: line weight, rendering method, palette, material finish, background-character integration method.

Do not copy the reference person's face, identity, outfit, or background details by default. State what the reference image is used for and what is intentionally not copied.

## Fusion Workflow

1. Inspect inputs:
   - Choose Prompt-First, Image-First, or Mixed Input Route.
   - Selected fusion module.
   - Character prompt, item prompt, scene prompt, negative prompt, or image-derived descriptions required by the module.
   - Optional reference images or user constraints.
2. If prompts are supplied, treat them as editable drafts and preserve their intent unless overridden.
3. If only images are supplied, derive character, item, and scene descriptions as needed before fusion.
4. If major pre-fusion changes are requested, conceptually transform the character, item, or scene description before fusion.
5. Confirm Fusion Module Choice when unclear.
6. Confirm Style Authority Choice when unclear.
7. Confirm Placement And Composition Choice when unclear.
8. Extract character anchors when relevant:
   - Identity, face, hair, outfit, accessories, body type, pose, expression, style, color, rendering, and must-preserve traits.
9. Extract item anchors when relevant:
   - Object category, silhouette, proportions, structure, functional details, material, colorway, condition, markings, camera view, and must-preserve traits.
10. Extract scene anchors when relevant:
   - Location, spatial layout, camera angle, perspective, foreground/midground/background, ground plane, scale cues, light sources, weather, materials, palette, and atmosphere.
11. Extract reference-image guidance:
   - Use only the role assigned to each reference image.
   - Block identity, style, outfit, background, or motif contamination from unrelated reference details.
12. Check for meaningful conflicts:
   - If conflicts exist and the user has not authorized the assistant to decide, report them and ask which source should take priority.
13. Run fusion diagnosis:
   - Detect style conflicts, camera conflicts, scale risks, interaction/contact risks, lighting gaps, shadow needs, occlusion opportunities, material interaction needs, and likely compositing failures.
14. Decide unified style:
   - Apply the selected style authority consistently across all relevant sources.
15. Build module-specific spatial/contact integration:
   - Character-Scene: character position, crop, scale, ground contact, depth layer, foreground overlap, and relation to scene anchors.
   - Character-Item: interaction type, grip/wear/use/contact, item scale, occlusion, pressure, and material interaction.
   - Item-Scene: item placement surface, scene layer, scale, perspective, surface contact, reflections, and environmental effects.
   - Full Fusion: character-item interaction unit first, then scene placement, scale chain, contact chain, shadows, and occlusion.
16. Build lighting and shadow integration:
   - Infer light direction and intensity from the dominant scene or presentation context.
   - Add matching character illumination, item illumination, contact shadows, cast shadows, ambient occlusion, rim light, bounce light, reflections, and color spill when appropriate.
17. Build final prompts:
   - Positive prompt ordered from global image goal to character, item, scene, interaction, placement, lighting, shadow, camera, style, and quality.
   - Negative prompt ordered from fusion failures to quality failures and unwanted drift.

## Module-Specific Workflows

### Character-Scene Fusion Workflow

1. Preserve the character identity anchors and scene spatial anchors.
2. Choose style authority and camera compatibility.
3. Define character placement, crop, scale, ground contact, and scene layer.
4. Add scene-matched lighting, contact shadow, cast shadow, ambient occlusion, foreground overlap, and atmospheric integration.
5. Block pasted-on character, wrong scale, no ground contact, source-background contamination, and scene drift.

### Character-Item Fusion Workflow

1. Preserve character identity anchors and item object anchors.
2. Choose interaction type: holding, wearing, carrying, using, leaning on, sitting on, presenting, attached, or placed beside.
3. Define item scale relative to body part, item orientation, hand/strap/body contact, occlusion, pressure, and contact shadows.
4. Match style, material rendering, light direction, and edge softness between character and item.
5. Block floating item, bad grip, fused fingers, item replacing hand, wrong item scale, duplicated item, and item identity drift.

### Item-Scene Fusion Workflow

1. Preserve item object anchors and scene spatial anchors.
2. Choose item role in the scene: hero object, prop, product display, installed object, abandoned object, environmental clue, or scale cue.
3. Define placement surface, scene layer, object scale, perspective, contact shadow, reflection, and environmental material interaction.
4. Match scene lighting, color temperature, weathering, depth of field, and surface texture around the item.
5. Block floating object, product cutout look, wrong scale, mismatched perspective, no surface contact, and item becoming generic background clutter.

### Character-Item-Scene Full Fusion Workflow

1. Preserve character anchors, item anchors, and scene anchors separately.
2. Build the character-item interaction unit first.
3. Define contact between character and item: grip, wear, pressure, occlusion, item scale, and contact shadow.
4. Place the character-item unit into the scene with screen position, crop, scene layer, ground contact, and scale relative to environment anchors.
5. Apply scene-led lighting to both character and item, then add item-specific material effects such as glow, reflection, translucency, or weathering when relevant.
6. Add shadow chain: item onto character, character onto ground, item onto ground/surface, ambient occlusion at all contact points.
7. Block missing item, item not held, floating character, floating item, inconsistent scale chain, separate background, style mismatch, and source contamination.

## Fusion Diagnosis

Always include a concise fusion diagnosis unless the user asks for only positive and negative prompts. The diagnosis explains why the final prompt is structured the way it is.

Check these areas:

1. Style compatibility:
   - Character, item, and scene medium compatibility.
   - Linework, rendering, material detail, product/detail level, realism level, texture density, color grading, and quality tags.
2. Camera compatibility:
   - Character crop, item view angle, and scene camera distance.
   - Lens feel, shooting angle, perspective strength, horizon height, ground plane, tabletop plane, display plane, and item orientation.
3. Placement and scale:
   - Character layer, item layer, screen position, body crop, object crop, relative size, and relation to hands, body parts, tables, shelves, doors, furniture, roads, trees, architecture, or other scale cues.
4. Lighting:
   - Main light direction, light intensity, softness, color temperature, ambient light, rim light, bounce light, reflections, item glow, and whether the character or item must be relit.
5. Shadow and contact:
   - Contact shadow under feet, body, hands, item, straps, props, or furniture; cast shadow direction, ambient occlusion, reflected color, and surface contact.
6. Depth and occlusion:
   - Foreground overlap, hand/item overlap, body/item overlap, item/surface overlap, background separation, atmospheric perspective, edge softness, and whether any source risks looking pasted on.
7. Fusion risks:
   - Mismatched style, wrong perspective, floating body, floating item, no contact shadow, bad grip, wrong scale, cutout edges, separate background, product cutout look, collage look.

## Style Harmonization Rules

Apply the chosen style authority to the whole prompt.

### Character-Led Style

Use when the character style is the main target. Adapt the item and/or environment to match the character's medium and rendering language while preserving item identity and scene spatial identity.

Useful phrases:

```text
unified character-led style, environment rendered in the same style as the character, matching linework, matching shading method, consistent color grading, cohesive illustration finish
```

### Item-Led Style

Use when the item style, material treatment, product-render look, prop design language, or object finish is the main target. Adapt the character and/or environment to support the item's visual language while preserving character identity and scene layout.

Useful phrases:

```text
unified item-led style, character and environment adapted to the item's material language, product-quality object rendering, matching reflections and texture density, consistent object-focused lighting
```

### Scene-Led Style

Use when the environment style is the main target. Adapt the character and/or item to match the scene's medium, light, material treatment, and palette while preserving character identity and item anchors.

Useful phrases:

```text
character and item rendered in the same style as the environment, matching scene lighting, matching texture density, same cinematic color grade, integrated into the background style
```

### Balanced Unified Style

Use when no source should dominate. Merge all relevant sources into a common medium, usually semi-realistic illustration, cinematic anime illustration, painterly concept art, stylized 3D render, product-style render, or photoreal cinematic still depending on the inputs.

Useful phrases:

```text
balanced unified style, cohesive character, item, and environment rendering, consistent medium, consistent texture detail, unified palette, shared lighting and atmosphere
```

When the sources have a strong style gap, such as anime/illustration character, product-render item, and realistic photographic environment, do not treat balanced unified style as the automatic safest choice. Briefly warn that a balanced compromise may produce an awkward in-between result, then ask whether the user wants character-led, item-led, scene-led, or balanced style.

Avoid contradictory medium tags such as `photorealistic anime`, `oil painting 3D render`, or `flat cel shading realistic skin texture` unless the user explicitly requests a hybrid.

## Placement, Camera, And Scale Rules

Make placement explicit. Use terms that lock the relationship between character, item, scene, camera, contact surface, and ground plane.

Include as needed:

```text
standing on the visible ground plane, correct scale relative to the environment, matching camera angle, matching perspective, same horizon line, same lens feel, feet planted naturally, character placed in the midground, foreground elements partially overlapping the character
```

For character-item contact, include as needed:

```text
item held naturally in the hand, fingers wrapping around the object, correct item scale relative to the hand, item partially occluded by the fingers, natural contact shadow between hand and item, strap pressing against clothing, object follows the same camera perspective as the body
```

For item-scene contact, include as needed:

```text
object resting on the visible surface, correct scale relative to nearby scene anchors, matching tabletop perspective, natural contact shadow under the item, reflection on wet floor or glass, dust or weathering matching the environment, item integrated into the scene lighting
```

For full character-item-scene fusion, state the scale chain directly:

```text
item scale correct relative to the character's hand, character scale correct relative to the room, item and character sharing the same scene lighting, both grounded by contact shadows and ambient occlusion
```

For composition:

- Close-up or bust: keep the environment as contextual background, not a full scene showcase.
- Half body: preserve enough scene anchors for location recognition.
- Three-quarter body: useful when both character detail and environment integration matter.
- Full body: require visible ground contact, scale cues, and foot shadows.
- Distant figure: emphasize environment scale, silhouette clarity, and atmospheric integration.

If the scene has a strong camera angle, adapt the character to it instead of forcing a separate portrait camera. If the character prompt has a conflicting camera phrase, replace it with the scene-compatible camera phrase.

## Anchor Versus Adaptable Details

Preserve character identity anchors such as face, hair, outfit, accessories, body type, expression, signature colors, and other user-locked traits unless the user asks to change them.

Preserve item identity anchors such as object category, silhouette, proportions, structural parts, material, finish, colorway, condition, markings, and other user-locked traits unless the user asks to change them.

Preserve scene identity anchors such as location, layout, key props, architecture, environment type, weather, and atmosphere unless the user asks to change them.

Treat camera, lighting, color grading, edge softness, depth of field, reflection, and shadow behavior as adaptable integration details. If these conflict between character, item, and scene prompts, prefer the version compatible with the selected module and style authority unless the user explicitly locks a source version.

## Source Separation And Contamination Control

Fusion should combine sources without leaking one source into unrelated parts of the image. Do not copy the character's original background, motifs, symbols, identity, face, outfit, or color branding onto item surfaces, scene props, posters, screens, signs, architecture, furniture, or landscape elements unless the user explicitly asks for that.

Do not spread item details into the character or scene. Avoid item logos, patterns, decals, color blocking, serial numbers, product markings, or material textures appearing on the character's clothing, skin, hair, walls, signs, floors, or unrelated props unless requested.

When preserving the scene, keep its original subject variety and prop identity. For example, if the scene contains many different posters, booths, products, buildings, trees, or signs, do not replace them with repeated images of the main character or with content from the character source.

Style authority changes rendering language, lighting treatment, material finish, and color grading. It does not grant permission to rewrite scene content or duplicate character identity across the background.

For a single-character or single-item fusion, make it explicit that the main character and/or hero item appears once unless the user asks for duplicates, reflections, posters of the same character, repeated products, crowd copies, or promotional imagery featuring the character or item.

## Lighting And Shadow Inference

Infer lighting and shadow from the scene, item presentation context, selected placement, and camera composition. Do not ask the user for light direction unless they explicitly want manual lighting control.

Determine:

- Key light direction: left, right, front, back, above, below, diagonal, or diffuse.
- Key light quality: soft, hard, dim, strong, hazy, neon, candlelit, moonlit, sunlit, studio-like, or overcast.
- Shadow behavior: short, long, soft, hard, faint, dramatic, directional, or ambient.
- Environmental interaction: rim light, bounce light, color spill, reflected light, ambient occlusion, mist, dust, rain reflections, or volumetric light.
- Item interaction: metal/glass reflections, product highlights, glow spill, translucency, wetness, dust, patina, weathering, pressure marks, fabric indentation, or hand-object contact shadows.

Use concrete phrases:

```text
character lit by the same warm key light from upper left, soft shadow falling to the lower right, natural contact shadow under the feet, subtle ambient occlusion around the shoes, cool blue bounce light from the environment, rim light matching the backlight, color spill from nearby neon signs
```

For character-item interaction:

```text
item lit by the same key light as the character, natural contact shadow between fingers and object, subtle ambient occlusion where the strap touches clothing, matching specular highlights on the item, correct hand shadow on the object
```

For item-scene placement:

```text
object lit by the scene's practical light source, natural contact shadow under the object, reflection on the wet floor, dust and color spill matching the environment, object edges softened by the same depth of field
```

For outdoor sun:

```text
consistent sunlight direction, cast shadow on the ground, shadow length matching the time of day, highlights on the light-facing side, darker occluded side
```

For overcast or fog:

```text
soft diffuse ambient light, very soft grounding shadow, low contrast shading, atmospheric haze around the figure
```

For neon or colored light:

```text
colored rim light, neon color spill on hair and clothing, wet surface reflections, shadow softened by ambient city light
```

For indoor scenes:

```text
practical light source matching the room, warm bounce light from nearby walls, contact shadow on the floor, ambient occlusion where the body meets furniture or ground
```

## Spatial Integration Details

Use environmental overlap to reduce pasted-on results when appropriate:

- Foreground objects partially occluding legs, shoulders, hair, or lower body.
- Atmospheric haze between character and background.
- Ground texture continuing around the feet.
- Reflections on wet floors, water, glass, or polished surfaces.
- Hands, fingers, straps, sleeves, fabric folds, shelves, table edges, display glass, or foreground props partially occluding the item.
- Dust, mist, rain, snow, or light rays affecting character, item, and scene when relevant.
- Matching edge softness and depth of field.

Do not overuse occlusion if the user needs a clean character showcase.

## Prompt Priority And Weights

Use weights selectively. Do not weight every phrase.

Use explicit Stable Diffusion weight syntax only when the target tool supports it, such as `(phrase:1.3)` in compatible SD interfaces. For ChatGPT image creation, GPT Image, DALL-E, or unknown target tools, do not output explicit SD weight syntax by default; express priority through prompt order, clear wording, and the `Prompt priority and weights` explanation.

Recommended weight ranges:

- `1.45-1.55`: non-negotiable fusion goals, chosen style authority, locked interaction, locked placement, full-body visibility, item visibility, crucial ground contact, or crucial item contact.
- `1.30-1.45`: character identity anchors, item anchors, scene spatial anchors, matching camera/perspective, main lighting direction, contact shadow, correct scale chain.
- `1.15-1.30`: supporting pose, materials, grip, wear/attachment, reflections, rim light, bounce light, atmosphere, color grading, foreground overlap.
- No weight: ordinary quality tags, common atmosphere, broad medium words, and minor details.

Positive prompt order:

1. Unified image goal and chosen style authority.
2. Character identity and must-preserve character anchors.
3. Item identity and must-preserve item anchors.
4. Scene identity and must-preserve environment anchors.
5. Interaction, placement, scale, crop, camera, and perspective.
6. Lighting, shadow, contact, occlusion, material interaction, and atmosphere.
7. Rendering, color, lens, and quality finish.

Negative prompt order:

1. Fusion/compositing failures.
2. Camera, perspective, scale, and placement failures.
3. Interaction, grip, contact, and surface failures.
4. Lighting, shadow, material, reflection, and weathering failures.
5. Source contamination and unwanted duplication failures.
6. Character identity drift, item identity drift, anatomy failures, and object geometry failures.
7. Scene drift, style drift, clutter, text, logos, and quality failures.

## Fusion Negative Prompt Library

Adapt this library to the selected module.

### Shared Fusion Negatives

```text
mismatched art style, inconsistent rendering, inconsistent linework, mismatched lighting, wrong light direction, wrong shadow direction, no contact shadow, missing cast shadow, floating character, feet not touching ground, pasted-on character, cutout edges, collage, separate background, wrong perspective, mismatched camera angle, incorrect scale, giant character, tiny character, distorted ground plane, no ambient occlusion, harsh cutout outline, inconsistent color grading, character not integrated into environment, flat compositing, bad depth layering
```

### Character-Scene Negatives

```text
floating character, feet not touching ground, no contact shadow under feet, character pasted onto background, wrong character scale, giant character, tiny character, mismatched camera angle, mismatched horizon line, character source background copied into scene, scene props replaced by character imagery, character not integrated into environment
```

### Character-Item Negatives

```text
floating item, item not held, item not worn, bad grip, fingers not wrapping around object, object fused with hand, fingers clipping through object, item replacing hand, missing item, wrong item scale, oversized item, tiny item, duplicated item, item pasted onto character, item not following body perspective, no contact shadow between hand and item, strap floating above clothing, item identity drift, broken object geometry, deformed fingers around item
```

### Item-Scene Negatives

```text
floating object, object not resting on surface, no contact shadow under object, pasted-on object, product photo cutout, white-background object in scene, wrong object scale, giant product, tiny unreadable object, mismatched perspective, mismatched lighting, wrong reflection, no surface interaction, object clipping through table or floor, item not integrated into environment, inconsistent material weathering, item becoming generic background clutter
```

### Character-Item-Scene Full Fusion Negatives

```text
item not held, item floating near character, item pasted onto hand, object fused with fingers, fingers clipping through object, missing item, wrong item scale relative to character, wrong character scale relative to scene, inconsistent scale chain, oversized item, tiny item, duplicated item, item replacing hand, bad grip, no contact shadow between hand and item, no contact shadow under character, floating character, floating item, mismatched lighting between character and item, mismatched lighting between subject and scene, character and item separate from background, pasted-on subject, collage look, wrong perspective, item becoming background prop, item pattern spreading onto clothing, character source background copied into scene
```

Block source contamination and unwanted duplication when needed:

```text
duplicated main character, duplicated hero item, repeated character on posters, repeated item on posters, main character printed on background banners, item branding spreading into background, character source background copied into scene, item source background copied into scene, character motifs spreading into environment, item patterns spreading onto character clothing, scene props replaced by character or item imagery, repeated same face in background, unwanted character clones, unwanted object duplicates, background identity drift
```

Add normal quality and anatomy negatives when needed:

```text
low quality, worst quality, blurry, out of focus, jpeg artifacts, noisy, oversaturated, watermark, signature, text, logo, bad anatomy, bad hands, extra fingers, missing fingers, distorted face, malformed limbs
```

Add object quality negatives when needed:

```text
warped object, melted object, broken silhouette, incorrect proportions, missing parts, duplicated parts, impossible mechanism, wrong material, wrong colorway, fake logo, readable gibberish text, harsh glare, bad reflections
```

For pure character-in-scene prompts, avoid negative terms that remove the character, such as `people`, `person`, or `main character`, unless the user wants an empty scene.

## Output Format

Respond in the user's language. For Chinese users, translate section labels naturally and keep useful Stable Diffusion tags in English.

When decisions are missing, ask concise clarification questions first and do not generate the final prompt yet.

When ready, use this structure:

```markdown
**Fusion inputs**
Character source: ...
Item source: ...
Scene source: ...
Reference guidance: ...

**Fusion diagnosis**
Character style: ...
Item style: ...
Scene style: ...
Main conflicts: ...
Unified style strategy: ...
Interaction/contact strategy: ...
Camera, placement, and scale strategy: ...
Lighting, shadow, and material strategy: ...
Fusion risks to block: ...

**Final fusion plan**
Fusion module: Character-Scene / Character-Item / Item-Scene / Character-Item-Scene Full Fusion
Style authority: Character-led / Item-led / Scene-led / Balanced unified style
Interaction: ...
Placement: ...
Composition: ...
Camera consistency: ...
Scale chain: ...
Contact and occlusion: ...

**Prompt priority and weights**
1. Core fusion goal: ...
2. Character anchors: ...
3. Item anchors: ...
4. Scene anchors: ...
5. Interaction/contact anchors: ...
6. Placement, camera, and scale anchors: ...
7. Lighting, shadow, material, and atmosphere anchors: ...

**Positive prompt**
[comma-separated final fusion prompt]

**Negative prompt**
[fusion negatives plus adapted quality, anatomy, style, and scene-drift negatives]

**Suggested size**
[recommended resolution and reason]

**Optional variants**
1. ...
2. ...
3. ...
```

For Character-Scene Fusion, set `Item source` and item-specific fields to `none`.

For Character-Item Fusion, set `Scene source` to minimal context unless a background is supplied. Focus the diagnosis on interaction, grip/wear/contact, item scale, and character identity protection.

For Item-Scene Fusion, set `Character source` to `none`. Focus the diagnosis on object placement, surface contact, item scale, material/weather interaction, and scene belonging.

For Character-Item-Scene Full Fusion, include all fields and explicitly describe the character-item interaction before the scene placement.

If the user asks for a shorter answer, provide only:

```markdown
**Style authority**
...

**Fusion module**
...

**Interaction**
...

**Placement**
...

**Positive prompt**
...

**Negative prompt**
...

**Suggested size**
...
```

## Size Suggestions

Always include size suggestions unless the user explicitly asks for only positive and negative prompts.

- Close-up or bust character in scene: `1024x1536` or `832x1216`.
- Three-quarter or full-body single character in scene: `1024x1536`, `1216x1728`, or `1152x1536`.
- Character in wide environment: `1536x1024`, `1344x768`, or `1344x1024`.
- Character with hand-held, worn, or displayed item: `1024x1536`, `1216x1728`, or `1152x1536`.
- Close-up character-item interaction such as hands holding an object: `1024x1024`, `1216x1024`, or `1024x768`.
- Item in scene, tabletop, room, booth, shelf, or product display: `1536x1024`, `1344x1024`, `1344x768`, or `1024x1024` depending on composition.
- Tall item in scene such as sword, bottle, sign, lamp, or vertical package: `1024x1536` or `832x1216`.
- Full character-item-scene fusion: `1024x1536`, `1216x1728`, `1152x1536`, or `1536x1024` for wide environment integration.
- Two characters or horizontal action: `1536x1024` or `1344x1024`.
- Square composition, avatar, poster study, or compact concept: `1024x1024`.

Choose a size that supports the requested placement, body crop, item visibility, interaction detail, and amount of environment visible.
