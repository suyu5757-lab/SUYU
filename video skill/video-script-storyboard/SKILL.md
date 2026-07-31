---
name: video-script-storyboard
description: Create, evaluate, and refine AI-video scripts, visualized scripts, scene breakdowns, storyboard outlines, and detailed storyboard tables. Use when the user provides an idea, reference, excerpt, partial script, or complete script and wants story structure, cinematic feasibility, camera-language rewriting, shot design, continuity planning, or AI-generation risk assessment before asset or video prompt production.
---

# Video Script Storyboard

## Purpose

Use this skill to convert an AI video idea or script into a usable pre-production package:

1. Initial script or organized source script
2. Cinematic and AI-generation feasibility judgment
3. Visualized script rewritten in camera language
4. Scene breakdown
5. Storyboard outline
6. Detailed storyboard table
7. Shot risks and next-step production checklist

Do not generate final image prompts, video prompts, assets, or editing projects unless the user explicitly asks for a follow-up. This skill owns the workflow from concept/script to executable storyboard.

## Workflow Decision Tree

First classify the user input.

```text
if the user provides a complete or partial script, novel excerpt, or story text:
    preserve the user's story intent
    organize the source script
    continue to feasibility judgment and storyboard workflow

if the user does not provide a script and only provides an idea, theme, mood, genre, reference video, reference image, or style direction:
    create an initial script first
    if reference media is provided, extract transferable elements only
    continue to feasibility judgment and storyboard workflow

if the input is too vague:
    proceed with default production assumptions and state them briefly
```

Default production assumptions:

```text
15-30 seconds total project duration
9:16 vertical
1 main character
1 main scene
5-8 shots
low action difficulty
strong emotion, suspense, or atmosphere
suitable for image-to-video production
```

When reference video or media is provided, borrow only transferable craft elements:

```text
pacing
shot rhythm
mood curve
visual style
camera language
sound atmosphere
opening hook
ending structure
```

Avoid copying protected or overly specific elements:

```text
specific plot
specific characters
specific dialogue
signature compositions
logos, brands, or identifiable copyrighted content
```

## Output Mode

Select the output depth from the user's request.

```text
if the user asks for quick help, diagnosis, or direction:
    output Input Type Judgment, Script/Story Judgment, and Next-Step Advice only

if the user asks for a script rewrite or story improvement:
    output Organized/Initial Script, Cinematic Feasibility Judgment, and Visualized Script

if the user asks for a storyboard:
    output Basic Production Elements, Scene Breakdown, Storyboard Outline, and Detailed Storyboard Table

if the user asks for a full package or does not specify a narrower scope:
    output the complete structure
```

## Required Output Structure

For a full package, output these sections in order:

```text
1. Input Type Judgment
2. Initial Script or Organized Script
3. Cinematic Feasibility Judgment
4. Visualized Script
5. Basic Production Elements
6. Scene Breakdown
7. Storyboard Outline
8. Detailed Storyboard Table
9. AI Generation Risks and Optimization Advice
10. Next-Step Production Checklist
11. Asset Handoff Package
```

## Step 1: Input Type Judgment

Identify whether the user supplied:

```text
complete script
partial script
novel excerpt or story prose
one-sentence idea
theme or genre direction
character/world setting
reference video
reference image or visual style
mixed input
```

If there is already a script, do not replace it with a new story. Organize, simplify, visualize, and fill missing cinematic details while preserving intent.

If there is no script, create a compact initial script before judging feasibility.

## Step 2A: Organize Existing Script

For existing scripts or story text, produce:

```text
Title:
Type:
Estimated duration:
Main characters:
Main scenes:
Plot summary:
Emotional arc:
Key props:
Current issues:
```

Allowed changes:

```text
organize unclear structure
compress overly long sections
simplify high-risk actions
externalize abstract emotions
add missing visual transitions or reaction beats
```

Avoid changing the core plot unless the user asks.

## Step 2B: Create Initial Script From Idea or Reference

For ideas, themes, moods, or reference media, create:

```text
Title:
Type:
Duration:
Aspect ratio:
One-sentence story:
Plot summary:
Main characters:
Main scene(s):
Key props:
Protagonist desire:
Obstacle:
Turning point:
Emotional curve:
Visual hook:
Ending image:
Initial script body:
```

Keep first-pass scripts production-friendly. Prefer one clear event, one emotional turn, and one memorable ending beat.
For short AI-video scripts, prioritize a visible emotional change over complex worldbuilding.

## Step 3: Cinematic Feasibility Judgment

Judge whether the script can become shots. Do not judge only whether the story is interesting. Judge whether it can be seen, heard, generated, and edited.

### Structure Recognition

Extract:

```text
story type
estimated duration
main characters
supporting character count
scene count
time span
key events
main actions
dialogue density
psychological-description ratio
key props
emotional curve
complex visual elements
```

### Cinematic Criteria

Evaluate these eight items:

```text
1. Scene clarity: Is there a concrete location, time, and environment?
2. Visible action: Can character behavior be seen by the camera?
3. Emotion externalization: Can emotion be shown through face, posture, action, sound, or environment?
4. Visual trigger: Does each story change have a visible or audible event?
5. Dialogue control: Is dialogue short enough for AI video and subtitles?
6. Role/scene control: Are character and scene counts manageable?
7. Abstract-concept load: Are abstract ideas translated into visible symbols?
8. Opening and ending: Is there a hook and a memorable ending beat?
```

Use this conclusion format:

```text
Cinematic feasibility: suitable / needs simplification / not recommended yet
Difficulty: low / medium / high

Strengths:
-

Main issues:
-

Required changes:
-
```

## Step 4: AI Generation Feasibility Judgment

Evaluate whether AI tools can likely generate the required shots.

### Action Risk

```text
low risk: blinking, looking up/down, turning head, sitting up, looking at phone, slight trembling, curtain movement, light flicker
medium risk: walking, turning around, picking up objects, opening doors, two-person dialogue, simple interaction
high risk: fighting, running, dancing, crowd interaction, complex hand movement, cycling, driving, large-scale battle
```

If high-risk action dominates, recommend simplification.

### Text Risk

AI-generated readable text is unreliable. Mark these for post-production:

```text
text messages
letters
book pages
road signs
shop signs
computer screens
news subtitles
```

### Character Consistency Risk

Flag risk when:

```text
same character appears across many shots
multiple outfits are required
large lighting changes occur
many angles are needed
age or identity changes are required
```

### Hand and Prop Risk

Flag and simplify:

```text
holding phones
writing
wearing rings
holding weapons
turning pages
buttoning clothes
opening envelopes
```

Use crops, still-image effects, post-production, or shot splitting when needed.

### Continuous Motion Risk

Break long actions into multiple shots. For example:

```text
Instead of: she gets out of bed, walks to the door, and opens it.
Use: she sits up; her foot touches the floor; her hand approaches the doorknob; she looks through the door crack.
```

## Step 5: Production Difficulty Score

When useful, score the script 0-2 points for each category:

```text
character count
scene count
action complexity
dialogue complexity
text dependency
character consistency demand
post-production compositing need
sound design complexity
```

Interpretation:

```text
0-4: simple production
5-8: medium difficulty
9-12: difficult
13+: not recommended without simplification
```

Report the score and the practical reason behind it.

## Step 6: Visualized Script Rewrite

Rewrite literary or abstract text into camera language.

Use this transformation logic:

```text
psychological description -> expression, action, posture, sound, environment
abstract emotion -> visible or audible detail
plot explanation -> concrete shot image
complex action -> simplified stable action
important text -> post-production subtitle or screen overlay
long dialogue -> short key line
```

Rewrite in six passes:

```text
1. Preserve the story intent.
2. Remove or compress abstract narration.
3. Add visible actions.
4. Add environment, lighting, and composition details.
5. Add sound cues.
6. Mark post-production elements.
```

Examples:

```text
Original: She was terrified.
Visualized: Her face turns pale, her fingers freeze around the phone, and her breathing becomes shallow.

Original: Time became chaotic.
Visualized: The wall clock ticks backward while the phone date jumps to tomorrow.

Original: She felt the danger approaching.
Visualized: She stares at the closed door as slow footsteps stop just outside.
```

After rewriting, run a quick check:

```text
Can every sentence be seen or heard?
Is the scene clear?
Are actions concrete?
Are emotions externalized?
Are post-production text and sound cues marked?
Can the result be split into storyboard shots?
```

## Step 7: Basic Production Elements

Extract:

```text
Character list:
Scene list:
Prop list:
Sound elements:
Post-production elements:
```

Use IDs when helpful:

```text
C001 heroine
S001 night bedroom
P001 phone
```

## Step 8: Scene Breakdown

Use this template:

```text
Scene ID:
Scene name:
Interior/exterior:
Time:
Location:
Characters:
Main props:
Plot function:
Emotional tone:
Visual keywords:
Sound keywords:
Production difficulty:
```

## Step 9: Storyboard Outline

Create a short shot outline before the detailed table. Use functions such as:

```text
environment setup
event trigger
character reaction
key information
suspense escalation
transition
ending beat
```

Example:

```text
SH001: Establish the dark bedroom and rain outside.
SH002: The phone lights up and vibrates.
SH003: The heroine wakes up.
SH004: She sees the warning message.
SH005: She hears footsteps outside the door.
```

## Step 10: Detailed Storyboard Table

Include these fields:

```text
Shot ID
Scene ID
Duration
Aspect ratio
Shot purpose
Shot size
Camera angle
Camera movement
Image description
Subject focus
Character action
Character expression
Dialogue/subtitle
Sound design
Props
Scene
Transition from previous shot
Continuity notes
Editing rhythm
Generation method
AI difficulty
Risk points
Optimization advice
```

Generation method options:

```text
text-to-image
image-to-video
first-last-frame video
reference-video-driven
still image + post effect
post-production composite
```

AI difficulty labels:

```text
low: object, empty shot, simple expression, slight camera movement
medium: small character movement, picking up an object, turning head, simple interaction
high: running, fighting, hugging, group interaction, complex hand movement
```

## Step 11: Risk and Optimization Advice

After the storyboard table, review the whole plan:

```text
Is the shot count suitable for the target duration?
Are there too many characters or scenes?
Are high-risk actions avoidable?
Does any plot point rely on AI-generated readable text?
Are there enough reaction and transition shots?
Can the shots be edited together?
Is the plan suitable for the user's skill level?
```

Output:

```text
Overall production difficulty:
Shots to keep:
Shots to simplify or remove:
Parts to complete in post-production:
Missing shots to add:
```

## Step 12: Next-Step Production Checklist

Finish with a concise checklist:

```text
Characters to design:
Scenes to design:
Props to design:
Storyboard images to generate:
Text to add in post:
Sounds to prepare:
Recommended next step:
```

Keep this checklist actionable and scoped to the current script.

## Asset Handoff Package

For any storyboard that will continue into asset production, end with this explicit package. The checklist does not replace this contract.

```text
Asset Handoff Package
Project ID:
Project Summary:
Duration:
Aspect ratio:
Target generator:
Global visual style:
Character List:
Scene List:
Prop / Item List:
Sound Requirements:
Post-production Requirements:
Storyboard Outline:
Detailed Storyboard Table:
Shot Risk Table:
Asset Dependency Draft:
Stable Shot IDs:
Storyboard Overview Board status: not-ready / available
Return expected: video-asset-regulator
```

Assign stable `C...`, `S...`, `P...`, and `SH...` IDs before handoff. Downstream skills must preserve them and increment versions instead of silently renaming production targets. Mark the storyboard overview board `not-ready` unless it already exists; it is not a substitute for per-shot keyframes.

## Cinematic Continuity And Editability

For storyboard work that will continue into AI video generation, add shot-continuity fields that `video-shot-director` can use:

```text
Screen direction:
Eyeline:
Motion vector:
Cut-in:
Cut-out:
Match action:
Edit bridge:
Pre-roll:
Post-roll:
```

Run this check before handing the storyboard to asset or shot workflows:

```text
Can this shot cut in from the previous shot?
Can this shot cut out to the next shot?
Is the screen direction stable or intentionally changed?
Does the eyeline match the implied subject or next shot?
Is the action short enough for AI video generation?
Should this shot be split for hands, props, camera movement, or identity safety?
```

Break long, risky actions into smaller editable beats. Prefer one visible action and one emotional turn per shot when the shot must be generated by AI video tools.
