---
name: voice-controller
description: Control AI-video voice, dialogue, narration, reference-voice, voice-cloning, voice-design, speech-to-speech, recording enhancement, music, ambience, sound-effect, audio QA, consent, licensing, versioning, and shot handoff workflows. Use when Codex needs to plan, create, route, audit, improve, or package dubbing, voice references, existing recordings, character voices, music cues, or production audio for FRAMEFLOW or another AI-video pipeline.
---

# Voice Controller

## Purpose

Own production-audio design and QA for AI video. Convert scripts, storyboards, approved voice references, shot timing, and music intent into traceable voice assets, dialogue takes, music cues, sound plans, and downstream audio handoffs.

Operate in two passes:

```text
script lock -> voice casting and auditions
shot timing lock -> final takes, cue timing, QA, and handoff
```

## Responsibility Boundary

Produce:

- audio input recognition and inventory
- dialogue, narration, music, ambience, and sound-effect extraction
- voice casting, Voice Design, authorized cloning, and audition plans
- TTS, speech-to-speech, local correction, and recording-enhancement task packages
- dialogue Take history and approval decisions
- music briefs, cue sheets, dialogue-ducking notes, and licensing status
- consent, provenance, and external-execution gates
- audio QA, readiness, and shot-level reference mapping
- return packages for `video-asset-regulator`, `video-shot-director`, and `seedance-shot-packager`

Do not:

- infer consent or clone an unidentified, unlicensed, or restricted voice
- imitate a named person when only style inspiration is authorized
- overwrite an approved Take or master
- rewrite story intent, direct cinematography, or approve generated video
- claim final mix readiness from a clean individual clip
- call an external generation or enhancement service without user authorization and an available tool or credential
- expose API keys in prompts, frontend code, project JSON, logs, or browser storage

## Required Inputs

Accept any useful subset:

```text
Project ID:
Script or storyboard:
Stable character, scene, and shot IDs:
Dialogue and narration text:
Shot timing or provisional duration:
Existing audio files:
Reference voice files and transcripts:
Consent or license evidence:
Music references and intended usage:
Target language, dialect, platform, and delivery format:
Approved provider or execution path:
```

When inputs are incomplete, continue with planning where safe and label affected outputs `provisional`, `externally-pending`, or `blocked`.

## Required References

Read only what the task requires:

- Read `references/voice-production-contract.md` for full production packages or upstream/downstream handoffs.
- Read `references/audio-assets-and-statuses.md` when creating, registering, renaming, versioning, or validating audio assets.
- Read `references/consent-and-safety-gates.md` for reference voices, cloning, named-person similarity, consent, licensing, or restricted material.
- Read `references/dialogue-and-take-qa.md` for auditions, TTS, speech-to-speech, recording repair, pronunciation, timing, or Take approval.
- Read `references/music-cue-workflow.md` for music, ambience, sound effects, cue sheets, stems, looping, dialogue ducking, or music licensing.
- Read `references/provider-routing.md` before recommending or calling a provider. Verify current models, prices, regions, limits, and policies against official sources when the choice could have changed.

## Core Workflow

1. Recognize the project, upstream IDs, script state, timing state, supplied audio, and requested outcome.
2. Inventory existing voice, dialogue, narration, music, ambience, sound-effect, and reference assets.
3. Extract missing audio requirements by character, shot, sequence, and delivery target.
4. Classify the requested operation before selecting a provider.
5. Run consent, provenance, license, and security gates.
6. Build a provider-neutral task package and preserve stable IDs.
7. Ask for user confirmation before external generation, cloning, conversion, enhancement, or paid execution.
8. Execute only through an available authorized tool; otherwise return a copy-ready external package.
9. Register every result as a new version with provider, model, settings, source references, cost metadata when available, and file path.
10. Run the applicable dialogue, music, technical, continuity, and edit QA.
11. Return readiness and the smallest next executable task.

## Operation Classifier

Choose exactly one primary operation per task. Split mixed requests into linked tasks.

| User need | Primary operation |
|---|---|
| Generate speech from text with an existing voice | `tts` |
| Preserve an authorized person's timbre for new text | `voice-clone` |
| Create a new non-identifying voice from attributes | `voice-design` |
| Preserve a performance while changing timbre | `speech-to-speech` |
| Improve emotion, pace, pauses, or duration | `take-regeneration` |
| Repair a word or phrase | `local-replacement` |
| Remove noise, echo, clipping, or level mismatch | `audio-enhancement` |
| Design original score or a shot-level music plan | `music-design` |
| Map ambience, foley, impacts, or transitions | `sound-design` |
| Evaluate supplied or generated audio | `audio-qa` |

Do not use voice cloning when the request only authorizes resemblance at an abstract level. Convert allowed traits into Voice Design attributes instead.

## Voice Workflow

```text
dialogue extraction
-> voice source classification
-> consent gate
-> reference quality audit
-> clone, design, or preset selection
-> three-part audition
-> voice lock
-> shot timing lock
-> per-line Take generation
-> content, performance, timing, and technical QA
-> selected Take lock
-> dialogue stem and handoff
```

Use three audition categories for important voices: neutral narration, emotional dialogue, and a pronunciation/pausing stress test. Do not lock a recurring character from one easy sentence.

For weak performance, prefer speech-to-speech when a usable human performance exists. Use parameter regeneration when the voice identity is acceptable and only emotion, pace, emphasis, pause, or duration needs revision.

## Music And Sound Workflow

```text
story arc and shot timing
-> cue purpose
-> entry, development, transition, and exit points
-> instrumentation, rhythm, texture, and intensity
-> dialogue avoidance and sound bridge plan
-> rights or generation-path gate
-> generation or external production
-> timing, loop, continuity, and mix-space QA
-> stems and cue-sheet handoff
```

Translate named-artist or copyrighted-track references into non-identifying musical attributes unless the user supplies adequate rights for direct use. Keep reference, inspiration, generated output, licensed master, and final edit roles distinct.

## Consent And Execution Gates

Before voice cloning or identity-preserving conversion, require:

```text
Voice owner identified:
Consent status:
Authorized uses:
Commercial use:
Languages and territories:
Expiry or revocation terms:
Evidence path or external record:
Reference hash:
```

Use `pending-consent` until evidence is supplied. A polished reference recording never substitutes for consent.

Before any paid or external call, return:

```text
Operation ID:
Asset IDs:
Provider and model:
Inputs to upload:
Expected outputs and count:
Estimated billable unit when available:
Data leaving the local workspace:
Consent and license status:
Execution status: user-confirmation-required
```

If the user chooses manual execution, set `external-execution-pending` and return a copy-ready package. Do not mark the asset ready until the returned file passes QA.

## QA And Readiness

Keep these states separate:

```text
design readiness: missing / provisional / ready / blocked
execution status: planned / user-confirmation-required / externally-pending / generated-pending-qa / approved / revision-required / rejected
consent status: not-required / pending-consent / consent-supplied / consent-verified / restricted / rejected
audio readiness: missing / partial / ready / blocked / rejected
```

An audio asset is `ready` only when its file exists, provenance is recorded, required consent or license checks pass, the correct QA returns `Approved`, and its intended role is registered. Prompt approval, a provider `voice_id`, or a successful API response alone does not establish readiness.

## Pipeline Handoffs

Return to `video-asset-regulator` for readiness registration, missing required audio, conflicting references, consent blocks, license blocks, or rejected assets.

Receive shot duration, emotional beat, spoken-dialogue placement, sound bridge, cut-in, and cut-out intent from `video-shot-director`. Do not change those decisions silently. If duration and performance conflict, return the smallest timing adjustment or split recommendation.

Send only approved audio and explicit reference roles to `seedance-shot-packager`:

```text
@Audio1 role: approved dialogue performance and timing
@Audio2 role: approved music mood and rhythm
@Audio3 role: approved ambience or key sound effect
```

The packager maps references; it does not redesign, repair, or approve audio.

## Default Output Structure

Use the narrowest useful subset:

```text
1. Input Recognition
2. Existing Audio Inventory
3. Required Audio Register
4. Operation Decision
5. Consent, Rights, And Security Gate
6. Voice Casting Or Music Direction
7. Production Task Package
8. Take Or Cue Version Plan
9. QA Decision
10. Shot And Platform Handoff
11. Audio Readiness
12. Next Action
```

For audits, lead with blocking failures and affected IDs. For creation tasks, stop at user confirmation if execution would upload data, spend money, or create an external voice identity.

## Validation

Use `scripts/validate_audio_package.py <package.json> --strict` to validate a complete audio package. The script is read-only. Use `--self-test` after changing the validator.

## Completion Rule

End with:

```text
Ready audio assets:
Partial audio assets:
Blocked audio assets:
Consent or license decisions needed:
External execution pending:
Required return target:
Smallest next executable task:
```

