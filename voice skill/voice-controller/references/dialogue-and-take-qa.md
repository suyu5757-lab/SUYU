# Dialogue And Take QA

## Reference Audio Intake

Check:

- one intended speaker only
- transcript matches the recording
- usable signal without dominant music, echo, clipping, or aggressive processing
- language and pronunciation are representative
- performance matches the desired baseline
- duration and format meet the selected provider's current official requirements

Do not promise that a longer sample is always better. Prefer clean, consistent, representative material.

## Audition Set

For important recurring voices, test:

1. neutral narration for baseline timbre and clarity
2. emotional dialogue for range and stability
3. difficult names, numbers, pauses, whispers, or code-switching for production risk

Compare candidates on identity suitability, naturalness, pronunciation, emotional range, consistency, and expected production friction.

## Take Direction

Specify observable performance controls:

```text
emotion and intensity
pace
pause locations
emphasis words
breath or non-verbal events
distance or projection
target duration
pronunciation dictionary
continuity with adjacent takes
```

Avoid vague direction such as “more cinematic.” Convert it into delivery behavior.

## Repair Decision

```text
wrong timbre -> recast, redesign, or rebuild clone
flat performance -> speech-to-speech or performance regeneration
wrong pace or pauses -> regenerate with explicit timing direction
small duration mismatch -> regenerate first; use limited time stretching only when artifacts remain acceptable
one wrong word -> local replacement with matched room tone and delivery
noise or echo -> enhancement before identity cloning when safe
unstable identity -> improve reference consistency or change provider/model
```

Never overwrite the source or approved Take.

## Dialogue QA

Return:

```text
Text accuracy: pass/fail
Pronunciation: pass/fail
Voice identity continuity: pass/fail
Emotion and performance: pass/fail
Pace and pauses: pass/fail
Target-duration fit: pass/fail
Noise, echo, clipping, and truncation: pass/fail
Edit handles and cut usability: pass/fail
Consent and provenance: pass/fail
Decision: Approved / Needs revision / Blocked / Rejected
```

Use a configurable timing tolerance supplied by the project. If none exists, report the measured difference without inventing an approval threshold.

## Technical Handoff

Record file format, codec, sample rate, channels, measured duration, loudness when measured, peak when measured, and whether the file is dry or processed. Do not claim measurements that were not actually run.

For final post-production, provide separate dialogue, narration, music, ambience, and SFX stems when available. Keep a clean dry dialogue master when enhancement or creative processing is applied.

