---
name: video-script-storyboard
description: Turn AI video ideas, reference videos, story concepts, novel excerpts, or existing scripts into production-ready previsualization documents. Use when the user wants to create or evaluate an AI video script, judge whether a story can be visualized for AI film/short-drama/animation production, rewrite a script into visual camera language, build scene breakdowns, create storyboard outlines, generate detailed storyboard tables, or assess shot-level AI generation risks before image/video generation.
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

## Seedance 2.0 Video Generation Ground Rules

When the target generator is Jimeng / Seedance 2.0, treat these rules as the default production baseline before writing or judging any storyboard.

### Confirmed Practical Limits

Use the current Jimeng Seedance 2.0 workflow limits unless the user provides a newer official interface or document:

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
sound output: built-in sound effects / music may be generated
```

If a source conflicts with these limits, prefer the live Jimeng interface or official Jimeng / Seedance manual over secondary reporting.

### Entry Mode Selection

Choose the Seedance entry before building the shot table.

```text
首尾帧:
    use when the user has only a first frame, last frame, and prompt
    require approved first and last frames before generation

全能参考:
    use for mixed text, image, video, and audio references
    require explicit @reference role mapping in the prompt

智能多帧:
    use when several key images should control visual continuity or beat changes
    describe what each frame controls and when it appears

video extension:
    use when extending an existing clip
    the selected generation duration should equal the added duration, not the total final duration

video editing:
    use when replacing, deleting, adding, or adjusting content inside an existing clip
    describe the target edit area and what must remain unchanged
```

### Shot Duration Rules

Plan shots with generation reliability in mind.

```text
4-6s:
    default for high-control storyboard production
    use for difficult action, hands, multi-subject interaction, identity-sensitive faces, props, or readable information

7-10s:
    use for slower action, atmosphere, simple camera movement, emotional beats, or scene continuity

11-15s:
    use only when action is simple, references are clear, and continuity matters more than precision
    avoid for complex fighting, crowded interaction, fine hand work, or many story turns in one shot
```

For a 10-15s shot, write internal time beats such as `0-3s`, `3-6s`, `6-10s`, and `10-15s`. Each beat should define visible action, camera movement, emotion, sound, and reference use.

### Prompt Mapping Rule

Seedance 2.0 works best when every referenced asset has a declared job. Do not merely upload references and hope the model infers their roles.

Use explicit references such as:

```text
@图片1 controls the main character identity and outfit.
@图片2 controls the scene style and lighting.
@视频1 controls camera movement and action rhythm.
@音频1 controls music tempo, mood, sound design, or timbre.
```

For every Seedance storyboard shot, include:

```text
Seedance mode:
Duration:
Aspect ratio:
Reference files:
Reference role mapping:
Time beats:
Camera and motion plan:
Audio plan:
Continuity plan:
Risk points:
Fallback split:
```

### Storyboard Optimization Rules

Use Seedance 2.0's stronger capabilities, but still reduce uncertainty.

```text
prefer clear subject-action-scene-sound instructions
state whether a reference is for identity, style, action, camera, audio, first frame, last frame, or continuity
keep one shot centered on one main story beat
split long action if the shot needs many object contacts, hand operations, or character position changes
mark readable text, UI, signs, documents, and exact typography for post-production unless the user accepts AI text risk
for continuous motion, describe the transition explicitly instead of listing disconnected actions
for multiple videos, describe the combination logic, such as inserting a transition between @视频1 and @视频2
when no audio file exists, allow the shot to reference sound from a video reference if useful
```

### Compliance And Material Risk Gate

Before writing Seedance prompts or final storyboard tables, flag and redesign risky materials.

```text
flag real-person likeness, voice, minors, private information, trademarks, copyrighted characters, and recognizable IP
require original or authorized input materials for images, videos, audio, music, voices, dialogue, and visual designs
keep platform AI labels or watermarks intact when publishing
avoid prompts that imitate celebrities, protected film/game/anime characters, brand logos, or unauthorized personal likeness
```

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
    proceed with beginner-safe assumptions and state them briefly
```

Beginner-safe assumptions:

```text
15-30 seconds total project duration, not per-clip Seedance generation duration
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

## Required Output Structure

Unless the user requests a narrower result, output these sections in order:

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
Emotional curve:
Initial script body:
```

Keep first-pass scripts production-friendly. Prefer one clear event, one emotional turn, and one memorable ending beat.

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
Beginner suitability: suitable / possible with simplification / not suitable as a first project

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

## Step 5: Beginner Difficulty Score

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
0-4: beginner-friendly
5-8: medium difficulty
9-12: difficult
13+: not recommended for a first project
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
Shot size
Camera angle
Camera movement
Image description
Character action
Character expression
Dialogue/subtitle
Sound design
Props
Scene
Generation method
Seedance mode, when using Seedance 2.0
Seedance duration, when using Seedance 2.0
Reference role mapping, when using Seedance 2.0
Time beats, when using Seedance 2.0
Continuity plan, when using Seedance 2.0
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
Seedance 2.0 全能参考
Seedance 2.0 首尾帧
Seedance 2.0 智能多帧
Seedance 2.0 video extension
Seedance 2.0 video editing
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
Beginner feasibility:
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


