---
name: seedance-shot-packager
description: Package video-shot-director handoffs into production-ready Jimeng / Seedance 2.0 per-shot execution packages. Use when Codex needs to preserve director-level shot intent, visual style authority, cinematography, performance, continuity, edit handoff, and avoid constraints while translating them into Chinese generator-ready visual descriptions, Seedance mode choices, upload reference lists, @Image/@Video/@Audio role mappings, time beats, risk controls, copy-ready prompts, fallback splits, and return reports.
---

# Seedance Shot Packager

## Purpose

Use this skill after `video-shot-director` has created a director-level per-shot generation package. Convert the director package into a Seedance / Jimeng platform execution package that the user can upload and copy into the generator.

This skill is a downstream translator and platform packager. It preserves the director's creative authority and translates it into clear, generator-friendly Chinese. It does not re-direct the shot, invent a new visual style, change edit intention, create assets, approve missing A-level references, revise the script, or perform generated-video QA.

Primary pipeline:

```text
video-asset-regulator -> video-shot-director -> seedance-shot-packager -> Seedance/Jimeng UI -> video-shot-director QA
```

## Output Language Rule

Maintain internal instructions, workflow rules, and contracts in English for clarity. The final response to the user must be in Chinese unless the user explicitly asks for another language.

The final copy-ready Seedance/Jimeng prompt must be Chinese natural language. Keep platform tokens such as `@Image1`, `@Video1`, and `@Audio1` in English, but explain their roles in Chinese.

Camera and editing terms may keep short English labels such as `cut-in`, `cut-out`, `match action`, `pre-roll`, and `post-roll`, but they must appear inside Chinese explanatory sentences. Do not output raw English internal field names as the final user-facing prompt.

If upstream information is missing, mark it in Chinese as `缺失`, `临时假设`, or `需返回上游`, instead of hiding the gap in a polished prompt.

## Responsibility Boundary

`video-shot-director` owns director decisions, cinematography design, visual style authority, shot continuity contract, edit handoff, generated video QA, and retry/reject/split decisions.

`seedance-shot-packager` owns high-fidelity Director-to-Seedance translation, Chinese final prompt packaging, Seedance mode selection, platform fit checks, upload reference lists, `@Image` / `@Video` / `@Audio` role mapping, time beats, risk controls, fallback split recommendations, and return reports.

Produce:

- upstream director package recognition
- asset and platform readiness status
- Director-to-Seedance translation pass
- Chinese visual content, visual style, cinematography, and performance translations
- Seedance mode, duration, aspect ratio, and output count recommendation
- upload reference list and Chinese reference role mapping
- required `@` mentions
- Chinese time beats, risk controls, negative constraints, fallback split, copy-ready prompt, and return report

Do not produce:

- new director decisions that conflict with `video-shot-director`
- new visual style authority
- rewritten story intent
- asset inventory or A/B/C asset classification
- character, scene, prop, or fusion design prompts
- final images or video clips
- generated-video QA that belongs to `video-shot-director`

If the director package conflicts with Seedance limits, mark the conflict and recommend the smallest platform adaptation. Do not silently overwrite the director's intention.

## Required Inputs

Prefer a ready package from `video-shot-director`:

```text
Director Package ID:
Upstream Regulator Package ID:
Shot ID:
Scene ID:
Duration:
Aspect ratio:
Shot objective:
Emotional beat:
Visual style authority:
Reference mapping:
Visual action:
Camera:
Audio:
Continuity:
Edit handoff:
Avoid:
Seedance mode recommendation:
Fallback strategy:
Approved Asset Registration IDs:
```

Do not accept a direct package from `video-asset-regulator`, including a provisional one. If the regulator or user requests provisional packaging, route first to `video-shot-director` so it can create a clearly labeled provisional director package. If regulator readiness has not been checked, return to `video-asset-regulator` before director work.

Before packaging, check:

```text
Director Package ID exists: yes/no
Director readiness: ready / partial / blocked
Upstream asset registrations present: yes/no
```

If any answer required for production is missing, set `Package readiness: provisional` or `blocked`. Do not describe the package as production-ready.

## Upstream Fidelity Rules

Always preserve and translate these fields from `video-shot-director`: shot objective, emotional beat, visual style authority, visual action, camera, audio, continuity, edit handoff, avoid constraints, Seedance mode recommendation, and fallback strategy.

Do not drop screen direction, eyeline, motion vector, `cut-in`, `cut-out`, `match action`, edit bridge, `pre-roll`, `post-roll`, or continuity anchors when present. Translate them into generator-friendly Chinese.

If a field is missing, state what is missing and either make a minimal provisional assumption or return the package upstream. Never hide missing creative or continuity information inside a polished final prompt.

## Required Output Structure

Use this Chinese-facing structure unless the user asks for a narrower result:

```text
1. 上游镜头包识别
2. 资产与平台准备度
3. Director-to-Seedance Translation Pass
4. 画面内容转译
5. 画面风格
6. 拍摄风格
7. 表演风格
8. Seedance 平台决策
9. 上传参考清单
10. 引用角色映射
11. Required @ Mentions
12. 时间节拍
13. 风险控制与负向约束
14. Fallback / 拆镜方案
15. Final Copy-Ready Seedance Prompt
16. Return Report
```

Keep final section headings and user-facing explanations in Chinese. Use English labels only for platform concepts or inherited technical terms.

## Translation Pass

Before writing the final prompt, convert the director package into a structured visual translation. The translation must describe what the generator should see, not only the abstract intent.

```text
画面主体:
场景空间:
关键道具:
空间关系:
开场画面:
中段运动:
结尾画面:
画面风格:
拍摄风格:
主体表演:
镜头运动:
声音/氛围:
连续性保护:
必须避免:
```

Convert abstract direction into visible instructions:

| Abstract direction | Generator-friendly Chinese translation |
|---|---|
| Pressure | 使用低机位或近景构图，让主体占据较大画面面积；背景保持压暗，镜头缓慢推进。 |
| Ambiguous warmth | 使用柔和暖侧光和近距离构图；眼神短暂停顿或回避，动作克制。 |
| Tension | 呼吸变浅，手指收紧，眼神快速扫向危险方向；镜头稳定缓慢推进。 |
| Cinematic feeling | 使用真实摄影机拍摄感，明确光线方向，浅景深，主体清晰，背景轻微虚化。 |
| Loneliness | 主体偏离画面中心，保留负空间；环境声稀疏，镜头缓慢静止或轻推。 |
| Danger approaching | 背景暗处有轻微运动，主体回头，镜头慢慢靠近，声音压低。 |

Avoid vague style-only phrases. Replace them with visible camera, lighting, performance, and composition details.

## Content, Style, Camera, And Performance

The final package must clearly describe these in Chinese:

```text
人物:
场景:
道具:
姿态:
表情:
动作:
空间关系:
开场状态:
运动过程:
结尾状态:
```

Translate `Visual style authority` into visible generator language:

```text
类型/时代:
色彩基调:
光线风格:
质感:
美术细节:
场景氛围:
风格连续性:
必须保留:
必须避免:
```

Translate camera language into executable Chinese instructions:

```text
摄影设备感:
景别:
机位/角度:
构图重点:
主体位置:
镜头运动:
运动速度:
镜头稳定度:
焦点对象:
景深:
屏幕方向:
cut-in:
cut-out:
match action:
edit bridge:
```

Translate emotion into observable performance details:

```text
表演强度:
眼神:
微表情:
呼吸/停顿:
肢体语言:
动作节奏:
情绪变化:
观众注意力中心:
```

Do not write only the emotion name. Convert it into visible face, body, timing, and attention cues.

## Practical Platform Limits

Use these practical limits unless the user provides newer official interface data:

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
visible production resolution: plan around 720P unless user confirms another option
project default aspect ratio: 9:16 when unspecified
```

Current UI assumptions:

```text
model: Jimeng Seedance 2.0 mini
modes: General reference, First-last frames, Smart multi-frame
output count: 1-4
duration options: 4-15s
```

## Seedance Mode Decision Rules

| Need | Recommended mode |
|---|---|
| One approved image should move slightly | image-to-video |
| Need first and final visual state | First-last frames |
| Need several controlled visual beats | Smart multi-frame |
| Need mixed image, video, and audio references | General reference |
| Need to continue an existing video | video extension |
| Need to replace/delete/add/adjust inside a clip | video editing |

Use the director's recommendation as the starting point. Override it only when Seedance limits make it impossible, and explain the reason in Chinese.

Use 4-6s for difficult hands, faces, identity, prop interaction, or movement shots. Use longer durations only for slow, simple, low-risk motion. Recommend fallback split when a shot contains too many actions or competing references.

## Reference Role Mapping

Every uploaded reference must have a declared role. Explain roles in Chinese while preserving `@Image`, `@Video`, and `@Audio` tokens.

Allowed roles:

```text
character identity
character outfit
scene layout
scene lighting
prop identity
item-scene placement
character-item interaction
full fusion reference
first frame
last frame
multi-frame continuity
motion rhythm
camera movement
audio mood
music tempo
sound effect
style reference
weak storyboard planning reference
```

Example final wording:

```text
@Image1 控制 C001 的角色身份和服装，不控制场景布局。
@Image2 控制 S002 宫殿走廊的空间布局、侧光方向和氛围。
@Image3 控制 P002 玉佩的物体身份、比例和手部接触位置。
@Image4 是第一帧。
@Image5 是最后一帧。
@Video1 只控制缓慢稳定器推进的运动节奏，不控制角色身份。
@Audio1 控制低沉古筝氛围和节奏。
```

Do not output `@Image1 controls...` in English unless the user explicitly asks for English.

## Storyboard Overview Board Rule

A storyboard overview board is only a weak planning reference.

Allowed use: shot order, camera direction, shot size reminder, motion logic reminder, and asset-to-shot mapping reminder.

Forbidden use: primary visual reference, final keyframe, style authority, character identity authority, scene identity authority, or multi-panel composition target.

If uploaded, write in Chinese:

```text
@ImageX 只是弱 storyboard planning reference，用来提醒镜头顺序、机位方向和运动逻辑。
不要复制九宫格布局、分镜边框、表格线、文字标签、箭头、UI 或多 panel 构图。
只生成一个连续的全画幅镜头。
```

Prefer not uploading it when independent per-shot keyframes exist.
- keep total uploaded references within 12 files
- keep image count within 9
- keep video count within 3 and total duration 2-15s
- keep audio count within 3 and total duration no more than 15s
- remove references with unclear roles
- avoid conflicting character or scene identity references
- prefer independent approved assets over boards, grids, screenshots, or crops
- do not use low-resolution panel crops as A-level references unless the user downgrades quality
- mark the package partial or blocked when required A-level references are missing

## Time Beats

For 4-6s shots:

```text
0-2s:
2-4s:
4-6s:
```

For 7-10s shots:

```text
0-3s:
3-6s:
6-10s:
```

Each beat must include visible action, camera movement, expression or pose, environment motion, sound cue, and continuity note in Chinese.

## Risk Controls And Negative Constraints

For each relevant risk, write a concrete Chinese control sentence. Cover face drift, costume drift, scene layout drift, prop identity drift, wrong item scale, bad hand interaction, extra fingers, floating subjects, wrong light direction, missing contact shadow, over-fast motion, storyboard grid pollution, text/table/caption pollution, watermark/logo contamination, unwanted people, exaggerated fantasy effects, motion discontinuity, style conflict, reference conflict, and edit unusability.

Examples:

```text
全程保持角色脸型、发型和服装与 @Image1 一致。
玉佩必须与角色右手直接接触，不要漂浮或改变比例。
侧光必须来自画面左侧，不要变成正面闪光或彩色舞台灯。
不要生成字幕、分镜边框、UI 标签、分屏、水印或 storyboard 网格线。
```

## Conflict Handling And Fallback Split

If the director package conflicts with Seedance limits, report in Chinese:

```text
冲突:
为什么重要:
建议的平台适配:
仍然保留的导演意图:
如果用户拒绝适配，应返回:
```

Recommend splitting when the shot includes multiple major actions, detailed hand interaction, character standing/bowing/turning/moving in one shot, moving camera plus identity or prop-contact risk, more than three competing references, excessive duration, or edit handoff needs a cleaner in/out point.

Fallback output in Chinese:

```text
原镜头:
问题:
拆分 A:
拆分 B:
可选转场:
返回目标:
```

Return to `video-asset-regulator` when an A-level character, scene, prop, fusion, first frame, last frame, or audio asset is missing or contradictory.

## Final Copy-Ready Seedance Prompt

The final prompt must be a complete Chinese visual generation description, not a checklist. Keep it action-centered, reference-role-centered, style-aware, and edit-aware.

Use this Chinese skeleton:

```text
生成一个 [duration]、[aspect ratio] 的连续电影感镜头。

画面内容:
[人物、场景、道具、空间关系、开场画面、中段运动、结尾画面。]

画面风格:
[类型/时代、色彩基调、光线方向、质感、美术细节、场景氛围。]

拍摄风格:
[景别、机位、构图、摄影设备感、镜头运动、运动速度、稳定度、焦点、景深。]

主体表演:
[表情、眼神、微表情、呼吸、停顿、肢体语言、动作节奏。]

镜头运动:
[具体 camera movement、屏幕方向、运动矢量、cut-in、cut-out、match action、edit bridge。]

时间节拍:
0-2s: [...]
2-4s: [...]
4-6s: [...]

声音/氛围:
[音乐、环境声、声音节奏、情绪氛围。]

连续性保护:
[身份、服装、发型、场景、道具、光线、屏幕方向、剪辑衔接。]

@引用说明:
@Image1 ...
@Video1 ...
@Audio1 ...

必须避免:
[身份漂移、服装漂移、手部错误、道具漂浮、文字、水印、分屏、网格、过快运动、风格冲突。]
```
## Return Report

Return in Chinese:

```text
Shot ID:
Scene ID:
Package readiness: ready / partial / blocked
Director Package ID:
Upstream asset registrations present:
Selected mode:
Duration:
Aspect ratio:
Required references:
Missing references:
Upload limit check:
Risk level:
Fallback needed:
Seedance package summary:
Return target: video-shot-director / video-asset-regulator / user confirmation
User confirmation needed:
```

If the package is ready, return generated clips to `video-shot-director` for Generated Video QA after generation. If blocked, state which missing asset or conflicting reference should return to `video-asset-regulator`.

## Acceptance Checklist

A package is acceptable when:

- it preserves the `video-shot-director` shot objective, style authority, camera plan, continuity, edit handoff, and avoid constraints
- the final prompt is Chinese natural language and can be copied into Seedance/Jimeng
- `@Image` / `@Video` / `@Audio` tokens are preserved and role explanations are Chinese
- visual style, cinematography, and performance are concrete and visible
- mode matches the action and platform constraints
- duration is 4-15s and upload counts are within limits
- every uploaded file has a declared role
- A-level references are approved and non-conflicting
- overview boards are not primary visual references
- time beats, risk controls, negative constraints, fallback split, and return target are explicit
