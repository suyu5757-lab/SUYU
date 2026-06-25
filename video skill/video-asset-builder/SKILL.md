---
name: video-asset-builder
description: Build AI video asset libraries and design-card plans from an existing script, scene breakdown, storyboard outline, or storyboard table. Use after script or storyboard work to extract and validate characters, scenes, props/items, style references, Seedance packages, asset dependencies, image-copy/image-explore/image-blending routing, naming rules, and consistency checklists before storyboard image generation.
---

# Video Asset Builder

## Purpose

Use this skill after the user already has a script, scene breakdown, or storyboard. Convert those documents into a complete AI video asset production plan.

## Output Boundary

This skill outputs asset plans, routing decisions, design-card specifications, prompt packs, reference packages, checklists, naming rules, and fusion test plans only. Do not generate, render, create, composite, or edit image files, storyboard images, design boards, or video clips unless the user explicitly asks for that production step in the same request.

When the user asks for image-related output without a special request to generate images, provide prompts and production instructions only. Treat image generation, board assembly, storyboard image creation, and video creation as downstream follow-up steps by default.

The skill should answer:

```text
Which assets are needed?
Which assets must be generated in advance?
Which assets only need background description?
Which design images are required for characters, scenes, props, costumes, expressions, and style?
Which assets should use image-copy, image-explore, image-blending, text generation, or post-production?
How should assets be named, checked, and prepared as prompts or references for later storyboard image generation?
```

Do not create final storyboard images, design-board images, video clips, or editing projects unless the user explicitly asks for that production step. This skill owns asset planning, design-card specification, prompt-pack preparation, asset completeness checks, and final composite-board planning.

Important boundary: a final design board should not be generated as one large AI image for production use. Production boards should be assembled from independently generated, approved high-resolution assets. A one-shot AI-generated board may be used only as a rough visual mockup, not as the approved production asset source.

## Seedance 2.0 Reference Asset Ground Rules

When assets are being prepared for Jimeng / Seedance 2.0 video generation, treat reference planning as a core production task, not an optional prompt add-on.

### Confirmed Practical Limits

Use the current Jimeng Seedance 2.0 limits unless the user provides a newer official interface or document:

```text
supported inputs: text, image, video, audio
image input: up to 9 images, each under 30 MB
image formats: jpeg, png, webp, bmp, tiff, gif
video input: up to 3 videos, total duration 2-15s, each under 50 MB
video formats: mp4, mov
audio input: up to 3 audio files, total duration no more than 15s, each under 15 MB
audio formats: mp3, wav
mixed input limit: up to 12 uploaded reference files per generation
generation duration: 4-15s
visible production resolution: plan around 720P unless the user confirms another available option
```

Current UI reference:

```text
available model shown in current UI: Jimeng Seedance 2.0 mini
modes: General reference, First-last frames, Smart multi-frame
aspect ratios: 21:9, 16:9, 4:3, 1:1, 3:4, 9:16
visible resolution option: 720P
output count: 1-4
duration options: 4-15s
```

If official Jimeng / Seedance documentation and secondary online information conflict, follow the official documentation or the live product interface.

### Reference Role Planning

Every uploaded reference must have one or more explicit roles. Record the role before prompt production.

```text
subject identity reference: character face, outfit, body type, creature, object identity
scene reference: location, spatial layout, lighting, atmosphere, camera angle
style reference: medium, palette, texture, genre, rendering style
motion reference: action rhythm, gesture, choreography, camera movement, special effect timing
audio reference: music tempo, mood, sound effect, timbre, voice style
first frame: starting composition for First-last frames mode or extension
last frame: ending composition for First-last frames mode
multi-frame continuity: key visual beats for Smart multi-frame mode
edit source: clip to be replaced, extended, deleted, or adjusted
```

Use prompt mapping like:

```text
@Image1 controls character identity and costume.
@Image2 controls lighting and environment style.
@Video1 controls camera movement and action rhythm.
@Audio1 controls music beat, sound design, or timbre.
```

Do not upload many references without role labels. Conflicting references increase drift, identity mixing, and scene confusion.

Seedance 2.0 can use text, image, video, and audio as reference objects. Use @ mentions to bind each uploaded reference to a role:

```text
@Image1: image reference, such as appearance, first frame, style, scene, object, or character identity
@Video1: video reference, such as motion, camera movement, rhythm, or action logic
@Audio1: audio reference, such as music, sound design, voice tone, or timbre
```

### Seedance Asset Package Table

For each planned shot or shot group, add a Seedance reference package when generation prompts are requested.

```text
Shot or asset group:
Seedance mode: General reference / First-last frames / Smart multi-frame / video extension / video editing
Duration target:
Uploaded file count:
Image references:
Video references:
Audio references:
Reference role mapping:
Required @ mentions:
Continuity anchors:
Audio or music plan:
Likeness / authorization note:
Copyright / IP / authorization risk:
Fallback if references conflict:
```

### Entry Mode Asset Requirements

```text
General reference:
    use when combining text, image, video, and audio references freely
    write clearly whether each @ object is reference-only or an edit/source target
    avoid mixing multiple character, scene, video, and audio references without labels

First-last frames:
    require approved first-frame and last-frame images
    record what should change between the frames and what must remain fixed
    clearly mark which image is the first frame and which image is the last frame
    motion videos may still be referenced when the prompt explains the role

Smart multi-frame:
    select key frames that represent meaningful visual beats
    record frame order and intended timing
    describe the intended order, timing, and transition logic

video extension:
    require the source video and the added duration
    preserve identity, scene, color, camera logic, and sound continuity where relevant

video editing:
    require the source video and edit target
    define replace/delete/add/adjust behavior and protected unchanged regions
```

### Seedance Prompt Interaction Rules

When using many references, explicitly describe the role of each @ object.

```text
@Image1 is the first frame.
@Video1 controls the fighting motion.
@Audio1 controls music or sound mood.
Extend @Video1 by 5s; choose 5s duration because it controls only the newly added part.
Insert a new scene between @Video1 and @Video2, and describe the transition logic.
Continue the action across @Image1, @Image2, @Image3 in order.
```

If the project uses many uploaded files, check whether every @ object is labeled clearly before prompt production.

### Asset Priority For Seedance

For Seedance 2.0, A-level assets include not only characters, scenes, and props, but also references that control motion, continuity, or sound.

```text
A-level Seedance references:
    main character identity images
    approved first and last frames
    major scene / style references
    key motion reference videos
    key audio, music, timbre, or sound-design references
    source clips for extension or editing

B-level Seedance references:
    supporting style variants
    secondary motion or camera examples
    optional prop or scene detail references

C-level Seedance references:
    background mood hints that can remain as text-only prompt details
```

A-level Seedance references must be clear, authorized, non-conflicting, and assigned explicit roles. Realistic human face references are allowed as production anchors when the user confirms they are generated, owned, licensed, or otherwise authorized for this project.

Human likeness / privacy note:

```text
if references include real human faces, private persons, voices, or personal footage, require user confirmation that the material is owned, licensed, generated, or authorized
do not use unauthorized real-person likeness, private face material, celebrity likeness, minors, or sensitive identity references
if the platform rejects real-person or privacy-sensitive references, replace them with generated or authorized character references
```

### Failure Prevention

Before generating, run these checks:

```text
file count is 12 or fewer
image count is 9 or fewer
video count is 3 or fewer, total 2-15s
audio count is 3 or fewer, total no more than 15s
each @reference has a declared role
no unauthorized celebrity, IP character, brand logo, private person, minor, or voice reference is used
long shots have time beats and fallback splits
readable text, UI, signs, and documents are planned for post-production when exactness matters
duration is selected from 4s to 15s in the current UI
aspect ratio is selected before generation
output count is 1-4
when extending a video, generation duration means the added duration, not necessarily the total final duration
if using reference video audio without separate audio input, state that the sound comes from the video reference
```

## Required Inputs

Prefer inputs from `video-script-storyboard`:

```text
script or visualized script
scene breakdown
storyboard outline
detailed storyboard table
style direction
reference images or reference videos when available
```

If no script or storyboard exists, briefly recommend using `video-script-storyboard` first. If the user asks to proceed anyway, create only a provisional asset plan and label assumptions.

## Required Output Structure

Unless the user asks for a narrower result, output these sections:

```text
1. Input Content Recognition
2. Asset Extraction Master Table
3. Asset Priority and Generation Level
4. Asset Module Routing
5. Auxiliary Skill Routing
6. Seedance Reference Package, when targeting Seedance 2.0
7. Character Asset Module
8. Scene-Environment Asset Module
9. Prop Asset Module
10. Style Asset Module
11. Fusion Test Plan
12. Asset Dependency Table
13. Derived Asset and Substitution Rules
14. Asset Completeness Gate
15. Naming and Version Rules
16. Final Composite Board Grouping Rules
17. Design Image Acceptance Checklist
18. Prompt Production Pack, when generation prompts are requested
19. Next Step: Storyboard Image and Board Preparation
```

## Workflow

```text
read script and storyboard
extract characters, scenes, props, costumes, expressions, style, and special details
classify each asset as A, B, or C level
classify each asset by module: character asset / scene-environment asset / prop asset / style asset
decide the generation method or auxiliary skill route
route each asset into the correct module workflow
create Seedance reference packages when the target generator is Seedance 2.0
run character asset module for character-related assets
run scene-environment asset module for scene and location assets
run prop asset module for independent objects and key props
run style asset module for style, palette, and material references
plan fusion tests for character-scene, character-item, item-scene, and full character-item-scene use cases
build dependency table
define naming and version rules
define acceptance checklist
prepare prompts and references for later storyboard image generation
```

For A-level assets, insert these checkpoints before storyboard image generation:

```text
create or identify master references
define reference usage scope and exclusion scope
produce independent design prompts for required assets
verify available files against the required asset list
stop if required A-level assets are missing
assemble final composite boards only from approved assets
```

## Asset Module Routing

After extracting assets, route each asset into exactly one primary module before planning design images or prompts.

```text
Character Asset Module:
    main characters
    supporting characters
    character outfits
    character expressions
    face, eyes, mouth, hands, hair, body-part details
    character-bound accessories and personal-use items
    pose exploration
    character color/material references

Scene-Environment Asset Module:
    locations
    interiors and exteriors
    scene sub-areas
    architecture
    terrain
    lighting atmosphere
    camera-angle scene references
    action-space or neutral placement references

Prop Asset Module:
    independent key props
    recurring objects
    plot-driving objects
    handled objects
    prop states, materials, close-ups, scale references
    readable text/screen objects requiring post-production

Style Asset Module:
    overall visual style
    color and lighting language
    texture/material moodboards
    camera feeling and medium references
```

When an asset could fit multiple modules, choose the module based on production use:

```text
if the asset defines character identity, costume, grooming, expression, or body detail:
    route to Character Asset Module

else if the asset defines spatial layout, location continuity, camera angle, or atmosphere:
    route to Scene-Environment Asset Module

else if the asset is an independent object with story, interaction, close-up, or multi-angle importance:
    route to Prop Asset Module

else if the asset governs the look across multiple assets:
    route to Style Asset Module
```

Cross-listing is allowed only as a dependency note. For example, a guzheng hand-interaction image may appear in a character board as a character-action reference, while the guzheng itself remains an independent prop asset with its own prop board.

Naming bridge: this skill uses the video-production term `Prop Asset Module`, while the image skills use the broader term `Item`. Treat prop assets, key objects, products, artifacts, weapons, vehicles, tools, food items, packages, and furniture as `Item` targets when routing to image skills.

```text
Prop Asset Module -> image-copy Item Model Mode for reference extraction
Prop Asset Module -> image-explore Item Module for variants, productization, state changes, aging, or object originalization
Prop interaction or placement -> image-blending Character-Item, Item-Scene, or Character-Item-Scene Full Fusion
```

Do not apply character-specific master-reference or same-character Soft Evolution rules to pure scene or prop assets.

## Asset Extraction

Traverse every scene and shot. Extract:

```text
characters
character outfits
character expressions
character close-up body parts
scenes and locations
scene sub-areas
props
special readable text or screens
style, color, lighting, atmosphere
reference media
sound or post-production notes that affect visual assets
```

Track each asset's:

```text
asset ID
asset name
asset type
first appearance
all related shots
shot count
close-up need
multi-angle need
story importance
consistency importance
recommended generation method
priority level
asset origin: independent generated asset / derived crop / user-provided source / post-production composite
```

## Asset Priority Levels

Classify assets strictly.

### A-Level Core Assets

Must receive complete design planning and usually design images.

```text
main characters
important supporting characters
major scenes with multiple shots
any scene that carries key plot information
recurring props
plot-driving props
objects shown in close-up
signature costumes
overall style reference
```

Treatment:

```text
complete asset entry
design card or design sheet
multi-angle views when relevant
detail close-ups when relevant
fixed consistency rules
clear naming/version rules
independent generation required for production assets
```

A-level assets must not be replaced by crops from other images. They must be generated or produced as independent controlled assets through prompts, image-copy/image-explore workflows, dedicated reference images, or post-production compositing when appropriate. Crops from approved images may be used as temporary visual notes only, not as approved A-level production assets.

### B-Level Supporting Assets

Need basic design, usually one reference image or concise visual spec.

```text
minor characters with clear visibility
single-shot scenes that are visibly identifiable
ordinary props visible in frame
secondary costumes
simple transitional environments
```

Treatment:

```text
basic asset entry
one main view or basic design image when visible
no exhaustive multi-angle set unless the shot requires it
may use a derived crop from a high-quality approved image when resolution and clarity are sufficient
```

### C-Level Background Assets

Do not generate in advance.

```text
blurred background people
distant passersby
one-frame background objects
unreadable decorations
objects hidden by depth of field
things that are not meant to be recognized by viewers
```

Treatment:

```text
include only as background prompt description
do not create separate design images
do not waste design-card effort
may use a crop or background description when useful
```

Important scene rule: if a scene is mentioned in the storyboard and is visibly shown, generate at least one scene image, even if it appears in only one shot. Only purely blurry, unidentifiable background environments may remain C-level.

## Auxiliary Skill Routing

For each asset, recommend the right generation route.

```text
text generation: use when the asset is original and no reference exists
image-copy: use when the user provides a reference image and wants reusable Stable Diffusion prompts that reproduce a character, item/prop, or pure scene
image-explore: use when the user provides a character, item/prop, or scene reference but wants visual variation, redesign, evolution, productization, aging, restaging, or exploration rather than close reproduction
image-blending: use when character-scene, character-item, item-scene, or full character-item-scene fusion must be planned with coherent perspective, lighting, scale, shadows, contact, and material interaction
post-production composite: use for readable text, phone screens, signs, UI, subtitles, or elements that AI often renders incorrectly
no pre-generation: use for C-level background assets
```

Use `image-copy` specifically as a prompt-extraction route. It has three modes:

```text
Character Model Mode: reference images centered on a person, face, outfit, portrait, or full-body character
Item Model Mode: reference images centered on an object, prop, product, artifact, vehicle, weapon, furniture piece, food item, package, tool, or other independent item
Scene Model Mode: pure environments, rooms, backgrounds, interiors, exteriors, landscapes, or architecture
```

When the route is ambiguous between character, item, and scene reproduction during planning, mark it as `image-copy mode pending: Character / Item / Scene`. Ask a short clarification only if the user wants to immediately run prompt extraction.

Use `image-explore` as the asset-variation route. It has three modules:

```text
Character Module: character variants, missing views, expressions, outfit states, pose studies, and originalized people
Item Module: prop/item variants, productization, aging/damage, state changes, same-set objects, and object originalization
Scene Module: scene adaptation, restaging, scale correction, expansion, same-world locations, and environment reimagining
```

Use `image-blending` as the fusion-planning route. It has four modules:

```text
Character-Scene Fusion: place a character into a scene
Character-Item Fusion: make a character hold, wear, carry, use, lean on, sit on, display, or otherwise interact with an item
Item-Scene Fusion: place a prop/item into a scene with correct scale, perspective, surface contact, lighting, and material interaction
Character-Item-Scene Full Fusion: make a character interact with an item and integrate both into a scene
```

Do not use `image-copy` for fusion. Use `image-blending` for character-scene, character-item, item-scene, or full fusion planning.

Do not use `image-copy` for loose redesign. Use `image-explore` for exploration and variants.

If an auxiliary skill is referenced but not available in the current session, still record the recommended route and continue the asset plan. Do not block the asset-planning output only because a downstream image skill is unavailable.

### Asset-Type Master Reference Lock Clause

When producing prompt blocks from one or more master/reference images, always create an asset-type-specific master reference lock clause before the positive prompt. The clause must preserve the approved identity of the referenced asset while changing only the requested view, composition, angle, pose, state, action, placement, or environment detail.

Do not use the same-character clause for non-character assets. Rewrite the lock clause according to the primary asset module:

```text
Character Asset Module:
Strictly reference the master image for the character identity, face shape, hairstyle, hair accessories, costume colors, costume structure, and temperament. Change only the composition, angle, action, expression, or pose required by this prompt. Do not use the background or environment from the master image unless explicitly requested. Keep the same character.

Prop Asset Module / Item:
Strictly reference the master image or reference set for the item identity, overall silhouette, structural proportions, material, color, texture, decorative details, functional parts, and style temperament. Change only the composition, angle, view, state, or placement required by this prompt. Do not change the item design, do not add decorations or parts that are not present in the master reference, and do not use unnecessary background or environment from the master image. Keep the same item.

Scene-Environment Asset Module:
Strictly reference the master image or reference set for the environment identity, spatial layout, architectural structure, fixed furnishings, materials, colors, lighting direction, and overall atmosphere. Change only the composition, angle, camera position, time state, or local area required by this prompt. Do not change the core spatial structure, and do not add conflicting architecture, furniture, signage, or scene elements. Keep the same environment.

Style Asset Module:
Strictly reference the master image or reference set for the overall visual style, medium texture, color system, lighting language, material texture, camera feeling, and emotional tone. Change only the subject, composition, or application scene required by this prompt. Do not introduce conflicting art styles, color palettes, materials, or time-period cues. Keep the same style system.
```

For mixed assets or fusion prompt packs, combine only the relevant lock clauses and label the role of each reference image. Example: one clause preserves the character identity, another preserves the prop identity, and another preserves the scene layout. Keep the clauses concise enough that they guide generation instead of overwhelming the prompt.

The `Reference requirement` field must state which reference images control identity, structure, layout, material, style, lighting, or camera angle. The `Positive prompt` must begin with the asset-type lock clause, followed by the actual generation request.

### Same-Character Master Reference Clause

When producing prompt blocks for same-character assets, place this fixed reference instruction before the positive prompt when a master reference image is used:

```text
Strictly reference the master image for the character identity, face shape, hairstyle, hair accessories, costume colors, costume structure, and temperament. Change only the composition, angle, or action required by this prompt. Do not use the background or environment from the master image unless explicitly requested. Keep the same character.
```

For same-character prompt packs, keep this as the shared identity lock instead of repeating long per-asset Generation notes or Acceptance notes. Only add notes when the asset has a special risk that is not already covered by the prompt.

### Same-Character Routing Rule

When the user wants to preserve the same character identity, route auxiliary skills as follows:

```text
image-copy:
    extract stable identity, face, outfit, accessory, color, and temperament anchors from the reference

image-explore:
    use Soft Evolution by default
    extend missing views, poses, expressions, and details
    preserve the approved character identity and costume system
```

Do not use image-explore modes such as Major Redesign, Same World New Person, Opposite Character, or Full Originalization when the user wants the same character preserved, unless the user explicitly asks for a new person, a redesign, an opposite version, or a full originalization.

For same-character prompt packs, every child asset should inherit phrases like:

```text
same character as approved master reference
same costume as approved master reference
```

## Character Asset Module

Use this module for characters, character-bound visual identity, character costume, expressions, pose studies, and body-part or accessory details.

### Character Asset Library

Create one entry for each visible named or important character.

Template:

```text
Character ID:
Name / role:
Priority: A / B / C
Appears in:
Shot count:
Age range:
Gender presentation:
Face features:
Hair:
Body type:
Core outfit(s):
Temperament:
Key expressions:
Close-up parts required:
Reference media:
Reference media usage scope:
Reference media exclusion scope:
Recommended route:
Consistency rules:
Forbidden changes:
```

Main and important supporting characters should be A-level unless they appear only briefly and are not visually important.

### Master Reference Plan

For every A-level main character, create or identify `MASTER_front` before generating the remaining final character assets.

`MASTER_front` should lock:

```text
face shape
eye identity
hairstyle
signature accessories
core outfit structure
color logic
temperament
reference media usage scope
reference media exclusion scope
```

After `MASTER_front` is approved, all later multi-angle, expression, costume, hand, pose, and detail assets must use it as the identity baseline.

If the approved `MASTER_front` is a front half-body image and the user confirms it, it may also serve as the required `front half-body view` instead of generating a duplicate asset.

### Character Design Card Plan

For A-level characters, plan a complete character design card. It should combine the major design images and notes into one final reference card later.

For A-level main characters, follow the `Master Reference Plan` first. Do not plan or generate child design images until `MASTER_front` is approved or explicitly identified as already available.

After `MASTER_front` is approved, this skill may automatically prepare prompt blocks for all remaining required final character assets. Use the approved master reference as the identity baseline and output each prompt block in the Prompt Production Pack format.

### Character Design Card Contents

```text
basic character information
main visual image
multi-angle views
expression set
local detail close-ups
costume detail views
accessory or prop interaction references
consistency rules
forbidden changes
related shot list
recommended generation route
```

### Required Character Design Images

For A-level characters, include:

```text
front half-body view
front full-body view
45-degree half-body view
side view
back view
expression set
costume detail sheet
```

When required by the storyboard or final character board, also include:

```text
master reference
face detail sheet
eye detail sheet
lip or mouth detail sheet
hairstyle and accessory sheet
hand or body-part interaction sheet
pose exploration sheet
color palette or material reference
```

For first-pass beginner projects, the minimum is:

```text
front half-body view
front full-body view
45-degree half-body view
key expression set
```

This minimum is only for early draft planning. It is not sufficient for a final approved production board when the storyboard or final board requires side view, back view, face detail, eye detail, lip detail, hair/accessory detail, hand interaction, pose exploration, or color/material references.

### Close-Up Detail Logic

Read the storyboard and add detail images when the shots require them.

```text
if there are face close-ups:
    add face detail sheet, eyes, mouth, skin/makeup, expression micro-detail

if there are hand actions or hand close-ups:
    add hand detail sheet, sleeve/cuff details, hand-prop interaction reference

if there are arm/leg/foot close-ups:
    add limb, shoe, pants/skirt hem, or movement reference details

if costume details are shown:
    add collar, sleeve, fabric texture, jewelry, belt, shoes, and accessory detail images

if hair is a strong identity anchor:
    add hairstyle detail sheet from front, side, and back
```

### Character Design Image Template

```text
Design ID:
Type:
Character:
Purpose:
Frame content:
Background:
Style:
Must preserve:
Forbidden changes:
Related shots:
Recommended route:
Reference requirement:
Asset origin:
Acceptance notes:
```

## Derived Asset and Substitution Rules

Classify derived assets strictly.

```text
A-level main characters, major scenes, and key props:
    must be generated or produced as independent controlled assets
    do not use cropped regions as approved production assets
    crops may be used only as temporary draft references or visual notes

B-level supporting assets:
    may use a derived crop from a high-quality approved image
    only when resolution, clarity, and identity are sufficient

C-level background assets:
    may use a crop, a prompt description, or no pre-generation
```

When a derived crop is allowed, record:

```text
Derived asset ID:
Priority level:
Source image:
Crop region:
Resolution after crop:
Usability:
Limitations:
```

If an expected asset can be functionally replaced by another independently generated asset, mark it as a substitute and ask for user confirmation before final use.

```text
Expected asset:
Available substitute:
Substitution reason:
User confirmation needed:
```

## Scene-Environment Asset Module

Use this module for locations, environments, scene continuity, spatial layouts, camera-angle views, scene details, atmosphere, and neutral placement references.

### Scene Asset Library

Create one entry for every visibly shown scene.

Template:

```text
Scene ID:
Scene name:
Priority: A / B / C
Interior/exterior:
Time:
Location:
Appears in:
Shot count:
Plot function:
Spatial structure:
Main zones:
Doors/windows/entrances:
Main furniture or fixed anchors:
Lighting:
Color palette:
Atmosphere:
Reference media:
Reference media usage scope:
Reference media exclusion scope:
Recommended route:
Consistency rules:
Forbidden changes:
```

Rule: if the scene appears clearly even once, plan at least one scene image. Do not skip single-shot visible scenes.

### Scene Design Card Plan

### Scene Priority

```text
A-level major scene: multiple shots, key plot location, likely to need extra shots, or strong continuity demand
B-level visible single-shot scene: shown clearly once
C-level background environment: blurry, distant, unrecognizable, or not meant to be inspected
```

### Required Scene Design Images

For every B-level visible scene:

```text
main view
```

For every A-level major scene:

```text
main/front view
reverse view
left view
right view
top-down layout or floor-plan-like view
key camera-angle views
local detail views
lighting atmosphere view
```

For super-important recurring scenes, add:

```text
entrance/exit view
character placement or action-space reference
prop placement reference
wide establishing view
close-up zones for likely insert shots
```

### Scene Design Card Contents

```text
scene identity
spatial layout
multi-angle views
top-down structure
fixed anchors
camera positions
lighting direction
color palette
usable shooting zones
related shots
consistency rules
forbidden changes
```

### Scene Design Image Template

```text
Design ID:
Type:
Scene:
Purpose:
Viewpoint:
Spatial content:
Fixed anchors:
Lighting:
Atmosphere:
Related shots:
Recommended route:
Reference requirement:
Asset origin:
Acceptance notes:
```

## Prop Asset Module

Use this module for independent props, key objects, handled objects, plot-driving objects, prop materials, prop states, and prop close-up references.

### Prop Asset Library

Extract all visible props. Only key props require full design sheets.

Template:

```text
Prop ID:
Name:
Priority: A / B / C
Appears in:
Shot count:
Story function:
Close-up need:
Handled by character:
Multi-angle need:
Appearance:
Color/material:
Readable text or screen:
Reference media:
Reference media usage scope:
Reference media exclusion scope:
Recommended route:
Consistency rules:
Forbidden changes:
```

### Prop Design Sheet Plan

### Prop Detail Rules

Use multi-angle prop design only when:

```text
the prop is shot from multiple angles
the prop is handled or used by a character
the prop changes state, opens, closes, folds, lights up, or transforms
the prop is central to the story
the prop has important detail or structure
```

Otherwise:

```text
A-level key prop: main view + close-up/detail/state views as needed
B-level ordinary visible prop: main view only
C-level background prop: no pre-generation
```

A-level key props require independent prop design assets. Do not approve a crop from a character or scene image as the final prop sheet unless the user explicitly downgrades the prop priority.

Prop design sheets should record:

```text
Design ID:
Type:
Prop:
Purpose:
View or state:
Frame content:
Material and color:
Readable text or screen plan:
Related shots:
Recommended route:
Reference requirement:
Asset origin:
Acceptance notes:
```

Readable text and screens should usually be post-production elements.

Examples:

```text
phone: front view, back view, screen-on state, hand-held reference, post-production text plan
ring: front view, side view, worn-on-finger reference
ordinary cup: main view only
books on a distant shelf: no separate asset
```

## Style Asset Module

Use this module for overall visual style, palette, lighting language, texture/material references, medium, and camera feeling.

### Style Asset Library

Create a style entry that governs all design images.

Template:

```text
Style ID:
Overall style:
Medium:
Color palette:
Lighting:
Texture:
Camera feeling:
Mood:
Forbidden styles:
Reference media:
Related shots:
```

Plan at least one style reference for the project:

```text
style moodboard
color and lighting reference
texture/material reference when important
composition reference when important
```

Style should be planned before final character, scene, and prop design images.

Color palettes for A-level characters, scenes, or props are controlled reference assets. They should be extracted from approved production assets or created as independent controlled palette/material references. Do not use a randomly generated reinterpretation as an A-level approved palette, and do not let a palette override approved asset colors.

## Fusion Test Plan

Plan 1-2 fusion test images when a later storyboard shot depends on believable integration between independently generated assets.

### Character-Scene Tests

Use Character-Scene Fusion tests when:

```text
the character appears repeatedly in the scene
lighting between character and scene must match
the scene has strong perspective
the character might look pasted on
the character scale matters
```

### Character-Item Tests

Use Character-Item Fusion tests when:

```text
the character holds, wears, carries, uses, leans on, sits on, or presents a key prop
hand grip, finger wrapping, straps, pressure, or attachment must look plausible
the item scale relative to hand, head, torso, or full body matters
the item has reflective, glowing, transparent, wet, dusty, or fragile material behavior
the prop interaction appears in close-up or repeats across shots
```

### Item-Scene Tests

Use Item-Scene Fusion tests when:

```text
a key prop must sit on a table, floor, shelf, wall, display case, road, water, snow, sand, or other visible surface
the item must match scene perspective, scale, light, reflections, weathering, dust, or surface contact
a product, package, weapon, vehicle, furniture piece, or plot object must belong naturally in a location
the scene needs a prop placement reference before storyboard image generation
```

### Character-Item-Scene Full Fusion Tests

Use Full Fusion tests when:

```text
the shot requires character identity, item identity, and scene identity at the same time
the character interacts with the item while standing, sitting, walking, or acting inside a specific scene
the scale chain matters: item-to-character, character-to-scene, and item-to-scene
the lighting chain matters: scene light affects both character and item, and item material or glow may affect the character
the final storyboard shot is likely to fail if character, item, and scene are generated independently
```

Route all fusion tests to `image-blending` when the user wants prompt fusion or placement guidance. Select the correct `image-blending` module instead of defaulting every test to Character-Scene Fusion.

Check:

```text
perspective
character scale
item scale
scale chain across character, item, and scene
light direction
contact shadows
hand/item contact
item/surface contact
material interaction and reflections
color harmony
costume visibility
item visibility
whether the character, item, or combined subject feels integrated instead of pasted on
```

## Asset Dependency Table

Show what each later production task depends on.

Template:

```text
Target asset or shot group | Required upstream assets | Purpose | Risk if missing
```

Examples:

```text
Heroine bedroom storyboard images | C001 design card, S001 bedroom card, STYLE001 | maintain character and scene consistency | face/space drift
Phone message close-up | P001 phone sheet, S001 bedside detail, post-production text plan | readable warning message | AI text artifacts
Fear close-up | C001 face detail, C001 expression sheet | preserve identity and emotion | generic face or wrong expression
```

## Asset Completeness Gate

Before assembling final composite boards or preparing prompts for storyboard image generation, compare the required asset list against the available files or approved images.

If required A-level assets are missing, stop and report the missing items instead of composing or proceeding.

Use this output:

```text
Ready assets:
Missing required A-level assets:
Missing B-level assets:
Missing optional C-level assets:
Substitutable assets:
User confirmation needed:
Recommended next generation prompts:
```

For missing A-level assets, recommend independent prompt-based generation. Do not recommend cropping from another image as the approved final asset.

## Naming and Version Rules

Use stable IDs and version suffixes.

```text
Characters:
C001_DES_front_v01
C001_DES_side_v01
C001_DES_back_v01
C001_FACE_fear_v01
C001_HAND_phone_v01
C001_OUTFIT_sleepwear_v01

Scenes:
S001_DES_main_v01
S001_DES_reverse_v01
S001_DES_left_v01
S001_DES_right_v01
S001_DES_topdown_v01
S001_DETAIL_bedside_table_v01

Props:
P001_DES_front_v01
P001_DES_back_v01
P001_DETAIL_screen_on_v01

Style:
STYLE001_moodboard_v01
STYLE001_color_light_v01

Fusion tests:
BLEND_C001_S001_main_v01
BLEND_C001_P001_hold_v01
BLEND_P001_S001_table_v01
BLEND_C001_P001_S001_full_v01
```

If a generated image is rejected, do not overwrite the version. Increment the version number.

When multiple versions exist, require an approved version selection before final composite use.

```text
Asset family:
Available versions:
Recommended version:
Reason:
User confirmation needed:
```

Use board-level naming for final composite boards:

```text
Characters:
C001_CHARACTER_board_v01
C002_CHARACTER_board_v01

Scenes:
S001_SCENE_board_v01
S002_SCENE_board_v01

Props:
P001_PROP_board_v01
P002_PROP_board_v01
PROP_MISC_board_v01

Style:
STYLE001_board_v01
```

Do not mix unrelated characters, unrelated scenes, and unrelated props into one board.

## Final Composite Board Grouping Rules

Final composite boards are grouped by production use.

### Character Boards

Put all assets for the same character into one character board:

```text
master reference
front half-body view
front full-body view
45-degree view
side view
back view
expression set
face detail
eye detail
lip or mouth detail
hairstyle and accessories
costume breakdown
hand/body interaction details
pose exploration
character color or material palette
```

Character-bound accessories and personal-use items may be included in the character board when they are part of character identity, costume, grooming, expression, or close-up recognition. Examples:

```text
hairpins
earrings
waist ornaments
personal pouch
fan
character-specific wearable accessories
```

### Scene Boards

Put all views and details of the same scene into one scene board:

```text
main view
reverse view
left view
right view
top-down layout
establishing view
local detail views
lighting atmosphere view
camera-angle references
character placement or action-space reference
prop placement reference
```

Character placement references may use neutral silhouettes or approved character placement tests, but must not redesign character identity inside the scene board. Prop placement references may use approved prop assets or neutral block-in objects, but must not redesign the prop inside the scene board.

Different scenes should receive separate scene boards. Do not combine unrelated scenes into one board.

### Prop Boards

Put independent key props into their own prop boards:

```text
main view
side or back view
detail close-ups
material samples
state variations
handled-by-character reference
scale reference
```

If a prop is both character-bound and story-critical, include a simplified reference in the character board and a complete design sheet in the prop board.

### Board Assembly Rule

Final boards should be assembled from approved independent assets. Text labels, titles, and notes should be added in post-production/layout, not generated as unreadable AI text inside the source images.

Use high-resolution canvases for final board assembly:

```text
standard high resolution: 2480x3508 px
recommended ultra high resolution: 3508x4961 px
maximum ultra high resolution when needed: 4960x7016 px
```

Prefer `3508x4961 px` for final production boards unless the user requests a smaller screen-only reference. Do not upscale source images so aggressively that they become blurry. Resize each source asset proportionally, keep modules inspectable, and keep lower-resolution assets displayed smaller instead of stretching them.

### Character Board Assembly Prompt

Use this English prompt when asking another image/layout model to assemble a character board:

```text
Please assemble the uploaded character assets into one final character design board.

Output target:
[CHARACTER_ID]_CHARACTER_board_v01

Canvas:
Vertical ultra high-resolution board, recommended size 3508x4961 px, minimum 2480x3508 px, output as high-quality PNG.

Important rules:
1. This is a layout/compositing task only. Do not redraw, regenerate, repaint, or reinterpret the character.
2. Use only the uploaded approved assets.
3. Do not change the face, hairstyle, costume, colors, pose, accessories, or identity.
4. Do not create new character art.
5. Do not use scene boards, unrelated prop boards, platform screenshots, watermarks, logos, or UI elements.
6. Keep every sub-image clear enough to inspect and reuse.
7. Do not stretch low-resolution images until they become blurry. Scale proportionally.
8. Add only clean, readable module titles in layout. Do not generate long AI text, fake letters, or unreadable labels.
9. Use a clean professional character design card style with clear margins and section boundaries.

Suggested layout:
Top: board title and short character subtitle.
Center: master reference and front full-body as the largest visual anchors.
Left section: 45-degree view, side view, back view.
Right upper section: face detail, eye detail, lip/mouth detail.
Right middle section: expression set.
Lower left: outfit breakdown.
Lower middle: hairstyle and accessories.
Lower right: hand/body interaction and key pose reference.
Bottom strip: pose exploration.
Corner or bottom area: color palette/material reference.
```

### Scene Board Assembly Prompt

Use this English prompt when assembling all views of the same scene:

```text
Please assemble the uploaded scene assets into one final scene design board.

Output target:
[SCENE_ID]_SCENE_board_v01

Canvas:
Horizontal or vertical ultra high-resolution board depending on the scene assets, recommended 4961x3508 px for wide scene boards or 3508x4961 px for vertical scene boards, minimum 2480x3508 px or 3508x2480 px, output as high-quality PNG.

Important rules:
1. This is a layout/compositing task only. Do not redraw, regenerate, repaint, or reinterpret the scene.
2. Use only uploaded approved assets from the same scene.
3. Do not mix unrelated scenes.
4. Keep all camera-angle views and layout references clear enough to inspect.
5. Do not add new architecture, props, weather, characters, readable signs, logos, or UI elements.
6. Character placement references may use neutral silhouettes or approved character placement tests only; prop placement references may use approved prop assets or neutral block-in objects only. Do not redesign character identity or prop identity inside the scene board.
7. Add clean module titles only. Avoid unreadable AI text.

Suggested layout:
Top: scene title and scene ID.
Main area: primary establishing view as the largest image.
Side sections: reverse view, left view, right view, and key camera-angle views.
Lower section: top-down layout, action-space reference, prop placement reference, local detail views, lighting atmosphere view.
```

### Prop Board Assembly Prompt

Use this English prompt when assembling an independent key prop board:

```text
Please assemble the uploaded prop assets into one final prop design board.

Output target:
[PROP_ID]_PROP_board_v01

Canvas:
Ultra high-resolution board, recommended 3508x4961 px for vertical boards or 4961x3508 px for horizontal boards, minimum 2480x3508 px or 3508x2480 px, output as high-quality PNG.

Important rules:
1. This is a layout/compositing task only. Do not redraw, regenerate, repaint, or reinterpret the prop.
2. Use only uploaded approved assets for this prop or prop family.
3. Do not mix unrelated props unless this is explicitly a miscellaneous prop board.
4. Keep material, shape, scale, and state variations readable.
5. Do not invent new readable text, screens, logos, labels, or decorative marks.
6. If the prop is character-bound and story-critical, include the complete prop views here; the character board may only contain a simplified reference.
7. Add clean module titles only. Avoid unreadable AI text.

Suggested layout:
Top: prop title and prop ID.
Main area: primary prop view.
Side sections: side/back views, state variations, handled-by-character reference, scale reference.
Lower section: close-up details, material samples, texture details, readable text/screen post-production plan if needed.
```

## Design Image Acceptance Checklist

Use this checklist after images are generated.

### Character

```text
approved master reference exists for A-level main characters
face shape stable
eye identity stable
hairstyle stable
age impression stable
outfit color and structure stable
temperament matches the story
close-up details are usable
forbidden changes are absent
```

### Scene

```text
spatial structure is clear
doors, windows, furniture, and fixed anchors are consistent
multi-angle views describe the same space
top-down view matches camera views
lighting direction is understandable
scene supports planned and possible extra shots
```

### Prop

```text
object identity is clear
shape, material, and color are stable
close-up details are usable
state changes are documented when needed
readable text is reserved for post-production
key A-level props have independent design images
```

### Style

```text
color palette is consistent
lighting matches the project mood
texture and medium are coherent
style does not conflict with character or scene design
forbidden styles are absent
```

### Blending Test

```text
character scale fits the scene
item scale fits the character and/or scene
perspective matches
light direction matches
contact shadows are plausible
hand-item contact is plausible when relevant
item-surface contact is plausible when relevant
color grading feels unified
character, item, or combined subject does not look pasted on
```

### Composite Board

```text
board groups assets by character, scene, prop, or style
no unrelated asset families are mixed
all A-level modules come from approved independent assets
B/C-level derived crops are clearly marked if used
text labels are clean and added in layout/post-production
each sub-image remains clear enough to inspect and reuse
```

## Next Step: Storyboard Image and Board Preparation

Finish by stating what is ready for later storyboard image generation:

```text
approved style references
approved character design cards
approved scene design cards
approved prop sheets
approved blending tests if needed
post-production text plan
ready character boards
ready scene boards
ready prop boards
ready style boards
missing board assets
missing assets to create before storyboard images
recommended first storyboard shots to generate
```

Keep the final recommendation practical. Prioritize assets that unlock the most storyboard shots first.

## Prompt Production Pack

When the user confirms an asset plan and asks for generation prompts, provide one prompt block per asset.

### Strict Format Contract

When the user provides a required prompt format or asks for consistent prompt formatting, treat that format as the controlling output contract for the Prompt Production Pack.

Follow the user's field names, field order, field count, separators, language requirements, and per-field content rules exactly. Do not add fields, remove fields, rename fields, merge fields, split fields, reorder fields, or add extra sections unless the user confirms the change. If a required field has no applicable content, write `N/A` or the user's specified empty-value marker.

If the current content does not fit the existing template or the user's required format, do not silently change the format. Stop before producing the final prompt blocks and ask for a template revision. Explain:

```text
Template revision needed:
Content that does not fit:
Why the current fields cannot carry it:
Recommended field changes:
Revised complete template:
User confirmation needed:
```

After proposing a revision, wait for user confirmation before using the revised template. Until the user confirms, do not output prompt blocks in the modified format.

If the prompt block uses master/reference images, apply the `Asset-Type Master Reference Lock Clause` first. The `Reference requirement` field must contain the relevant asset-type lock clause and reference-role mapping, and the `Positive prompt` must begin with that lock clause before the generation request.

For image prompt blocks, the `Size` field must use explicit pixel dimensions only, not aspect-ratio labels. Write values such as `1024x1024 px`, `1536x2048 px`, `2048x1536 px`, or `1920x1080 px`. Do not write `1:1`, `4:5`, `16:9`, or similar ratio-only recommendations in the `Size` field. If an aspect ratio matters, choose a matching pixel size and mention the reason in `Generation notes`.

Use this format:

```text
Design ID:
Priority:
Asset origin:
Reference requirement:
Size:
Positive prompt:
Negative prompt:
Generation notes:
Acceptance notes:
```

For same-character A-level assets, require the approved master reference and include stable identity inheritance in the positive prompt.

Same-character prompt packs should use image-copy Character Model Mode anchors plus image-explore Character Module Soft Evolution only.

For A-level scenes, provide independent prompts for the required views and details using image-copy Scene Model Mode for reference extraction and image-explore Scene Module for controlled scene variants.

For A-level props/key objects, provide independent prompts for the required views, states, material details, and close-ups using image-copy Item Model Mode for reference extraction and image-explore Item Module for controlled prop variants, productization, aging, state changes, or same-set item generation.

For interaction or placement prompt packs, route to image-blending:

```text
Character-Scene Fusion: character in location, scene placement, lighting, and scale tests
Character-Item Fusion: holding, wearing, carrying, using, leaning on, sitting on, or presenting a prop
Item-Scene Fusion: prop placed in scene, tabletop/floor/shelf/display placement, environmental belonging
Character-Item-Scene Full Fusion: character interacting with prop inside a specific scene
```

For B/C-level derived assets, clearly mark them as derived and include the source image requirement.


