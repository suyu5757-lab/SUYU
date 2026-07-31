# Video Production Handoff Contract

Use this contract whenever `video-asset-regulator` routes work to another video-production skill or receives a result back. Keep IDs stable, preserve the declared authority of each source, and do not infer readiness from a polished prompt or attractive image.

## Canonical Pipeline

```text
video-script-storyboard
-> video-asset-regulator
-> character / scene / prop design
-> Prompt QA
-> video-asset-regulator
-> User Generation Choice Gate
-> Codex imagegen OR external ChatGPT OR defer
-> domain Generated Image QA
-> video-asset-regulator asset registration
-> video-fusion-production-director when required
-> video-asset-regulator
-> video-shot-director
-> seedance-shot-packager
-> Seedance/Jimeng UI
-> video-shot-director Generated Video QA
-> video-asset-regulator status update
```

Do not route a fusion result directly to `seedance-shot-packager`. Do not invoke `imagegen` before explicit user approval for the listed asset or batch.

## Stable IDs

```text
Project: PRJ001
Character: C001_...
Scene: S001_...
Prop / item: P001_...
Fusion: BLEND_...
Shot: SH001_...
Prompt: PROMPT_...
Generation: GEN_...
Director package: DIR_SH001_...
Seedance package: SH001_SEEDANCE_pack_v01
```

Downstream skills must preserve upstream IDs. Increment versions instead of overwriting approved assets.

## Canonical Status Values

Prompt QA:

```text
Decision: Approved / Needs revision / Blocked
Use this prompt for generation: yes / no
```

Generated image QA:

```text
Decision: Approved / Needs revision / Reject and rebuild prompt
```

Readiness:

```text
ready / partial / blocked / rejected
```

Execution status:

```text
planned
prompt-approved
user-confirmation-required
codex-imagegen-approved
external-chatgpt-selected
external-generation-pending
generation-deferred
generated-pending-qa
approved
revision-required
blocked
rejected
```

Prompt approval does not authorize generation.

## User Generation Choice Gate

After Prompt QA returns `Approved`, return the prompt to `video-asset-regulator`. The regulator must ask:

```text
[Asset ID] 的 Prompt QA 已通过。

请选择：
1. 使用 Codex 的 $imagegen 现在生成
2. 输出外部 ChatGPT 网页版生成包
3. 暂不生成，仅保留已批准 Prompt

在你明确选择前，不会调用图片生成工具。
```

Use:

```text
Generation ID:
Asset ID:
Asset class:
Asset target:
Approved prompt version:
Reference assets:
Reference roles:
Requested output:
Generation choice status: user-confirmation-required
```

For a batch, list every asset ID, target, quantity, and expected generation call count. Approval applies only to the listed assets. A rebuilt or materially revised prompt requires a new user choice.

## Codex Imagegen Task

Create this task only after the user selects Codex generation:

```text
Target skill: imagegen
Generation ID:
Asset ID:
Asset class: character / scene / prop / fusion
Asset target:
Approved OpenAI prompt pack:
Prompt QA decision: Approved
Prompt version:
Reference assets:
Reference roles:
Attempt number:
Requested filename:
Requested project destination:
Must preserve:
Must avoid:
QA return target:
Regulator return expected:
Generation choice status: codex-imagegen-approved
```

`imagegen` is an executor, not an approval authority. Save project-bound selected outputs in the project workspace without overwriting an approved version.

## External ChatGPT Generation Package

When the user selects external generation, do not invoke an image tool. Return:

```text
Generation ID:
Asset ID:
Asset target:
Approved OpenAI prompt pack:
Prompt version:
Reference images to upload:
Reference image roles:
Suggested aspect ratio:
Suggested size:
Requested filename:
Must preserve:
Must avoid:
Expected return:
QA return target:
Generation choice status: external-chatgpt-selected
```

Track the asset as `external-generation-pending`. Accept the returned image as `generated-pending-qa`, never as ready.

## Generation Return

```text
Generation ID:
Asset ID:
Generated file or attachment:
Saved project path:
Prompt version:
Attempt number:
Execution source: codex-imagegen / external-chatgpt
Reference assets used:
Output dimensions:
Execution status: generated-pending-qa
QA return target:
```

If the returned image cannot be mapped unambiguously to an asset ID and prompt version, request confirmation before QA.

## Asset Registration

Only `video-asset-regulator` registers production readiness:

```text
Asset ID:
Asset class:
Version:
Project path:
Source generation ID:
Source prompt version:
Generation source:
QA owner:
QA decision:
Approved reference roles:
Relevant shots:
Continuity locks:
Restrictions:
Readiness:
Registered by: video-asset-regulator
```

An asset cannot be `ready` while its execution status is `generated-pending-qa`, `external-generation-pending`, or `generation-deferred`.

A planned asset satisfies planning completeness only. It does not satisfy production readiness, unlock fusion, or count as an approved reference. Required A-level assets become `ready` only when a project file exists, the responsible domain skill returns Generated Image QA `Approved`, and regulator records an Asset Registration.

Keep fusion prompt and fusion asset states separate:

```text
Fusion prompt readiness: planned / prompt-approved / blocked
Fusion asset readiness: not-required / missing / generated-pending-qa / ready / rejected
```

A completed fusion package or approved fusion prompt does not equal a ready fusion image. When a shot requires a fusion visual, first/last frame, keyframe, or multi-frame relationship reference, it may advance to `video-shot-director` only after the required fusion image passes Generated Fusion Image QA and is registered by regulator.

## Audio And Manual Boundaries

```text
Audio status: not-required / supplied / externally-pending / blocked
Audio preparation owner:
Expected return:
```

Storyboard overview boards and Seedance/Jimeng generation may remain manual external steps. Label them explicitly; never hide an external dependency inside a ready status.
