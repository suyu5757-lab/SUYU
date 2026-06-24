---
name: image-blending
description: Fuse character prompts and scene/environment prompts into one coherent Stable Diffusion prompt. Use when the user wants to place a character into a scene, combine a person and environment, harmonize character and background style, match camera perspective, determine placement/composition, infer lighting and shadows, add contact shadows, or prevent pasted-on/collage-looking character-scene results.
---

# Image Blending

## Overview

Combine a prepared character prompt and a prepared scene prompt into one unified Stable Diffusion prompt. The goal is not to redesign the character or rebuild the scene, but to make them feel like one coherent image through unified style, consistent camera perspective, clear placement, matching light, natural shadows, scale, occlusion, and compositing control.

This skill also supports image-first fusion. The user may provide completed character images, completed scene images, optional reference images, and written requirements without prepared prompts. In that case, extract or derive the needed character and scene descriptions before building the final fusion prompt.

Use `$stable-diffusion-image-prompter` first when the user provides raw images and no prompts have been extracted. Use `$image-explore` first when the character or scene itself needs major redesign, expansion, simplification, or originalization before fusion.

## Input Routing Modes

Choose the route from the user's inputs before asking clarifying questions.

### Prompt-First Route

Use this route when the user provides an existing positive prompt, negative prompt, character prompt, scene prompt, or fusion prompt.

- Treat the supplied prompt as the primary source.
- Improve, explore, or revise the existing prompt according to the user's latest requirements.
- Use attached images as visual references, consistency checks, or source anchors only where the user says they matter.
- Do not discard a supplied prompt and start from image extraction unless the user asks for a full rebuild.
- If the user provides both a prompt and images, preserve the prompt's intended subject, scene, style authority, and composition unless the images or latest instructions explicitly override them.

### Image-First Route

Use this route when the user provides images but no usable character, scene, or fusion prompt.

- Identify the image roles from the user's text first, such as scene source, character source, pose reference, lighting reference, realism reference, venue reference, or style reference.
- If the user does not label images but the roles are obvious from ordering and context, state the inferred roles briefly and continue.
- Use `$stable-diffusion-image-prompter` conceptually to extract image-derived character and scene descriptions before fusion.
- If the user asks for realism changes, expression changes, outfit condition changes, scene expansion, venue accuracy, scale correction, restaging, or other substantial pre-fusion changes, use `$image-explore` conceptually to transform those source descriptions before returning to fusion.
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
- Pose reference: extract posture, limb placement, body angle, motion, balance, and gesture, not face, outfit, or background.
- Realism reference: extract skin texture, camera angle, lens feel, body scale, cloth behavior, or live-photography cues, not identity or costume.
- Lighting reference: extract light direction, softness, contrast, shadow behavior, bounce light, rim light, and reflection behavior.

## Scope Boundaries

This skill handles fusion and light integration refinement:

- Decide unified visual style across character and environment.
- Place the character in the scene with a clear composition plan.
- Match camera angle, distance, perspective, crop, and scale.
- Infer scene lighting and relight the character accordingly.
- Add contact shadows, cast shadows, ambient occlusion, reflected light, and environmental overlap.
- Produce a final positive prompt, negative prompt, and size suggestions.

Do not perform major character redesign or major scene redesign inside this skill. If the user wants to substantially change the person, outfit, identity, role, location, layout, world, or environment before fusion, route that part to `$image-explore` first, then return to fusion.

## Required User Decisions

Before producing the final fusion prompt, confirm two decisions unless the user has already specified them clearly.

### Style Authority Choice

If the unified output style is not specified, ask the user to choose exactly one:

1. Character-led style - adapt the scene to match the character's style.
2. Scene-led style - adapt the character to match the scene's style.
3. Balanced unified style - merge both into a consistent shared style.

Do not guess the style authority when it is unclear and the user has not asked for a direct result. This decision controls medium, linework, rendering, texture, color grading, and quality tags.

### Placement And Composition Choice

If character placement or composition is not specified, ask the user where and how the character should appear. Keep the question short and request:

- Position: center, left third, right third, foreground, midground, or background.
- Crop: close-up, bust, half body, three-quarter body, full body, or distant figure.
- Relation to the environment: standing on ground, sitting, leaning, walking through, framed by foreground objects, or other specified contact.

Do not produce the final fusion prompt until placement and composition are clear, unless the user asks for a direct result and the default placement rules apply. Camera consistency depends on this decision.

### Default Decision Rules

If the user explicitly asks to proceed directly, explicitly says the assistant may decide, or explicitly asks for a fast usable result, use `Balanced unified style` as the default style authority and state that choice briefly.

Selecting this skill and providing images without written instructions does not count as permission to make default decisions. In that case, ask for style authority first: character-led style, scene-led style, or balanced unified style. Continue only after the user answers.

If placement is not specified but the user explicitly asks for a direct result, default to a midground character placement with visible ground contact. Choose crop from the scene context: bust for tight interiors, three-quarter body for character-focused scenes, and full body for wide environments.

If the user provides only images and no written placement or composition instruction, ask for placement and composition after style authority is selected. Do not infer placement solely from image order or skill selection.

If the user provides images plus written requirements that clearly define style authority, character placement, crop, pose, scene relationship, or reference-image usage, do not ask for prepared prompts or repeat those decisions. Proceed through the image-first or mixed input route and produce the fusion prompt.

If the user provides an existing prompt and asks for improvement, exploration, or a final version, do not ask for image extraction first. Revise the supplied prompt directly, using images only as supporting references unless the user says the prompt should be rebuilt from the images.

If either the character source or scene source is missing, ask for the missing input before producing the final fusion prompt.

### Conflict Handling

If the character prompt, scene prompt, reference images, or user instructions contain a meaningful conflict, report the conflict briefly and ask the user which source should take priority before producing the final fusion prompt.

Meaningful conflicts include incompatible style authority, contradictory camera angle or crop, impossible placement, conflicting scale, incompatible lighting direction, mutually exclusive weather or time of day, identity-changing character edits, scene layout changes that break the environment anchor, or a reference image that contradicts the written instruction.

When asking, present the conflict as concrete choices, such as character source, scene source, reference image, or latest user instruction. Do not silently resolve meaningful conflicts unless the user explicitly says the assistant may decide.

## Optional Reference Images

The user may provide extra reference images for pose, placement, composition, lighting, or style. Use reference images as structural guidance, not as identity cloning targets, unless the user explicitly asks otherwise.

Extract only the relevant reference guidance:

- Pose reference: body posture, limb placement, weight distribution, head angle, gaze direction, movement, gesture.
- Placement reference: screen position, character scale, foreground/midground/background layer, empty space, crop, camera distance.
- Lighting reference: key light direction, shadow direction, rim light, bounce light, contrast, color temperature.
- Style reference: line weight, rendering method, palette, material finish, background-character integration method.

Do not copy the reference person's face, identity, outfit, or background details by default. State what the reference image is used for and what is intentionally not copied.

## Fusion Workflow

1. Inspect inputs:
   - Choose Prompt-First, Image-First, or Mixed Input Route.
   - Character prompt, negative prompt, or image-derived character description.
   - Scene prompt, negative prompt, or image-derived scene description.
   - Optional reference images or user constraints.
2. If prompts are supplied, treat them as editable drafts and preserve their intent unless overridden.
3. If only images are supplied, derive character and scene descriptions before fusion.
4. If major pre-fusion changes are requested, conceptually transform the character or scene description before fusion.
5. Confirm Style Authority Choice when unclear.
6. Confirm Placement And Composition Choice when unclear.
7. Extract character anchors:
   - Identity, face, hair, outfit, accessories, body type, pose, expression, style, color, rendering, and must-preserve traits.
8. Extract scene anchors:
   - Location, spatial layout, camera angle, perspective, foreground/midground/background, ground plane, scale cues, light sources, weather, materials, palette, and atmosphere.
9. Extract reference-image guidance:
   - Use only the role assigned to each reference image.
   - Block identity, style, outfit, background, or motif contamination from unrelated reference details.
10. Check for meaningful conflicts:
   - If conflicts exist and the user has not authorized the assistant to decide, report them and ask which source should take priority.
11. Run fusion diagnosis:
   - Detect style conflicts, camera conflicts, scale risks, lighting gaps, shadow needs, occlusion opportunities, and likely compositing failures.
12. Decide unified style:
   - Apply character-led, scene-led, or balanced style authority consistently across both character and scene.
13. Build spatial integration:
   - Define character position, crop, scale, ground contact, depth layer, foreground overlap, and relation to scene anchors.
14. Build lighting and shadow integration:
   - Infer light direction and intensity from the scene and selected composition.
   - Add matching character illumination, contact shadow, cast shadow, ambient occlusion, rim light, bounce light, and color spill when appropriate.
15. Build final prompts:
   - Positive prompt ordered from global image goal to character, scene, placement, lighting, shadow, camera, style, and quality.
   - Negative prompt ordered from fusion failures to quality failures and unwanted drift.

## Fusion Diagnosis

Always include a concise fusion diagnosis unless the user asks for only positive and negative prompts. The diagnosis explains why the final prompt is structured the way it is.

Check these areas:

1. Style compatibility:
   - Character medium versus scene medium.
   - Linework, rendering, material detail, realism level, texture density, color grading, and quality tags.
2. Camera compatibility:
   - Character crop versus scene camera distance.
   - Lens feel, shooting angle, perspective strength, horizon height, and ground plane.
3. Placement and scale:
   - Character layer, screen position, body crop, relative size, and relation to doors, furniture, roads, trees, architecture, or other scale cues.
4. Lighting:
   - Main light direction, light intensity, softness, color temperature, ambient light, rim light, bounce light, and whether the character must be relit.
5. Shadow and contact:
   - Contact shadow under feet or body, cast shadow direction, ambient occlusion, reflected color, and surface contact.
6. Depth and occlusion:
   - Foreground overlap, background separation, atmospheric perspective, edge softness, and whether the character risks looking pasted on.
7. Fusion risks:
   - Mismatched style, wrong perspective, floating body, no contact shadow, wrong scale, cutout edges, separate background, collage look.

## Style Harmonization Rules

Apply the chosen style authority to the whole prompt.

### Character-Led Style

Use when the character style is the main target. Adapt the environment to match the character's medium and rendering language while preserving the scene layout and spatial identity.

Useful phrases:

```text
unified character-led style, environment rendered in the same style as the character, matching linework, matching shading method, consistent color grading, cohesive illustration finish
```

### Scene-Led Style

Use when the environment style is the main target. Adapt the character to match the scene's medium, light, material treatment, and palette while preserving character identity anchors.

Useful phrases:

```text
character rendered in the same style as the environment, matching scene lighting, matching texture density, same cinematic color grade, integrated into the background style
```

### Balanced Unified Style

Use when neither source should dominate. Merge both into a common medium, usually semi-realistic illustration, cinematic anime illustration, painterly concept art, stylized 3D render, or photoreal cinematic still depending on the inputs.

Useful phrases:

```text
balanced unified style, cohesive character and environment rendering, consistent medium, consistent texture detail, unified palette, shared lighting and atmosphere
```

When the character and scene have a strong style gap, such as anime/illustration character versus realistic photographic environment, do not treat balanced unified style as the automatic safest choice. Briefly warn that a balanced compromise may produce an awkward in-between result, then ask whether the user wants character-led, scene-led, or balanced style.

Avoid contradictory medium tags such as `photorealistic anime`, `oil painting 3D render`, or `flat cel shading realistic skin texture` unless the user explicitly requests a hybrid.

## Placement, Camera, And Scale Rules

Make the character's placement explicit. Use terms that lock the relationship between character, camera, and ground plane.

Include as needed:

```text
standing on the visible ground plane, correct scale relative to the environment, matching camera angle, matching perspective, same horizon line, same lens feel, feet planted naturally, character placed in the midground, foreground elements partially overlapping the character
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

Preserve scene identity anchors such as location, layout, key props, architecture, environment type, weather, and atmosphere unless the user asks to change them.

Treat camera, lighting, color grading, edge softness, depth of field, and shadow behavior as adaptable integration details. If these conflict between character and scene prompts, prefer the scene-compatible version unless the user explicitly locks the character version.

## Source Separation And Contamination Control

Fusion should place the character into the scene, not spread the character source image into the environment. Do not copy the character's original background, motifs, symbols, identity, face, outfit, or color branding onto scene props, posters, screens, signs, architecture, furniture, or landscape elements unless the user explicitly asks for that.

When preserving the scene, keep its original subject variety and prop identity. For example, if the scene contains many different posters, booths, products, buildings, trees, or signs, do not replace them with repeated images of the main character or with content from the character source.

Style authority changes rendering language, lighting treatment, material finish, and color grading. It does not grant permission to rewrite scene content or duplicate character identity across the background.

For a single-character fusion, make it explicit that the main character appears once unless the user asks for duplicates, reflections, posters of the same character, crowd copies, or promotional imagery featuring the character.

## Lighting And Shadow Inference

Infer lighting and shadow from the scene, selected character placement, and camera composition. Do not ask the user for light direction unless they explicitly want manual lighting control.

Determine:

- Key light direction: left, right, front, back, above, below, diagonal, or diffuse.
- Key light quality: soft, hard, dim, strong, hazy, neon, candlelit, moonlit, sunlit, studio-like, or overcast.
- Shadow behavior: short, long, soft, hard, faint, dramatic, directional, or ambient.
- Environmental interaction: rim light, bounce light, color spill, reflected light, ambient occlusion, mist, dust, rain reflections, or volumetric light.

Use concrete phrases:

```text
character lit by the same warm key light from upper left, soft shadow falling to the lower right, natural contact shadow under the feet, subtle ambient occlusion around the shoes, cool blue bounce light from the environment, rim light matching the backlight, color spill from nearby neon signs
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
- Dust, mist, rain, snow, or light rays affecting both character and scene.
- Matching edge softness and depth of field.

Do not overuse occlusion if the user needs a clean character showcase.

## Prompt Priority And Weights

Use weights selectively. Do not weight every phrase.

Use explicit Stable Diffusion weight syntax only when the target tool supports it, such as `(phrase:1.3)` in compatible SD interfaces. For ChatGPT image creation, GPT Image, DALL-E, or unknown target tools, do not output explicit SD weight syntax by default; express priority through prompt order, clear wording, and the `Prompt priority and weights` explanation.

Recommended weight ranges:

- `1.45-1.55`: non-negotiable fusion goals, chosen style authority, locked placement, full-body visibility, or crucial ground contact.
- `1.30-1.45`: character identity anchors, scene spatial anchors, matching camera/perspective, main lighting direction, contact shadow.
- `1.15-1.30`: supporting pose, materials, rim light, bounce light, atmosphere, color grading, foreground overlap.
- No weight: ordinary quality tags, common atmosphere, broad medium words, and minor details.

Positive prompt order:

1. Unified image goal and chosen style authority.
2. Character identity and must-preserve character anchors.
3. Scene identity and must-preserve environment anchors.
4. Placement, scale, crop, camera, and perspective.
5. Lighting, shadow, contact, occlusion, and atmosphere.
6. Rendering, color, material, lens, and quality finish.

Negative prompt order:

1. Fusion/compositing failures.
2. Camera, perspective, scale, and placement failures.
3. Lighting and shadow failures.
4. Source contamination and unwanted duplication failures.
5. Character identity drift and anatomy failures.
6. Scene drift, style drift, clutter, text, logos, and quality failures.

## Fusion Negative Prompt Library

Adapt this library to the specific task:

```text
mismatched art style, inconsistent rendering, inconsistent linework, mismatched lighting, wrong light direction, wrong shadow direction, no contact shadow, missing cast shadow, floating character, feet not touching ground, pasted-on character, cutout edges, collage, separate background, wrong perspective, mismatched camera angle, incorrect scale, giant character, tiny character, distorted ground plane, no ambient occlusion, harsh cutout outline, inconsistent color grading, character not integrated into environment, flat compositing, bad depth layering
```

Block source contamination and unwanted duplication when needed:

```text
duplicated main character, repeated character on posters, main character printed on background banners, character source background copied into scene, character motifs spreading into environment, scene props replaced by character imagery, repeated same face in background, unwanted character clones, background identity drift
```

Add normal quality and anatomy negatives when needed:

```text
low quality, worst quality, blurry, out of focus, jpeg artifacts, noisy, oversaturated, watermark, signature, text, logo, bad anatomy, bad hands, extra fingers, missing fingers, distorted face, malformed limbs
```

For pure character-in-scene prompts, avoid negative terms that remove the character, such as `people`, `person`, or `main character`, unless the user wants an empty scene.

## Output Format

Respond in the user's language. For Chinese users, translate section labels naturally and keep useful Stable Diffusion tags in English.

When decisions are missing, ask concise clarification questions first and do not generate the final prompt yet.

When ready, use this structure:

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

**Prompt priority and weights**
1. Core fusion goal: ...
2. Character anchors: ...
3. Scene anchors: ...
4. Placement, camera, and scale anchors: ...
5. Lighting, shadow, and atmosphere anchors: ...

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

If the user asks for a shorter answer, provide only:

```markdown
**Style authority**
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
- Two characters or horizontal action: `1536x1024` or `1344x1024`.
- Square composition, avatar, poster study, or compact concept: `1024x1024`.

Choose a size that supports the requested placement, body crop, and amount of environment visible.
