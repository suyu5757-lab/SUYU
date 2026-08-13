# Music Cue Workflow

## Music Brief

Build the brief from narrative function rather than generic mood words:

```text
Sequence and shot IDs:
Narrative purpose:
Entry condition:
Emotional starting point:
Development:
Peak or reversal:
Exit condition:
Approximate duration:
Rhythm or BPM range when useful:
Meter when important:
Harmony and tonal tension:
Instrumentation:
Texture and space:
Dialogue-density constraints:
Required stems or alternates:
Reference roles:
Must preserve:
Must avoid:
```

## Cue Sheet

For each cue, record:

```text
Cue ID:
Music ID:
Shot IDs:
Start and end:
Entry type:
Internal change points:
Exit type:
Dialogue avoidance:
Sound bridge role:
Loopability:
Transition target:
Source or provider:
License status:
Version:
QA decision:
```

## Reference Handling

Give every reference one role: tempo, instrumentation, density, harmonic tension, texture, spatial character, transition behavior, or emotional arc. Do not combine all authority into a copyrighted reference track.

When a named track or artist is supplied without direct-use rights, write a new brief using high-level attributes. Do not request copied melody, lyrics, signature hooks, or a near-identical arrangement.

## Dialogue And Mix Space

Plan:

- where music enters below dialogue
- which frequency or arrangement density should leave speech space
- where the score may rise between lines
- whether the cut needs a pre-lap or post-lap sound bridge
- which cues need no-melody, no-drums, reduced-intensity, or short-ending alternates
- whether ambience must remain audible under the score

Do not confuse generation loudness with final mix approval. Final balance belongs to editing and mixing.

## Music QA

Check:

- narrative function and emotional progression
- timing against locked shot and edit points
- dialogue masking
- entry, transition, loop, and exit behavior
- continuity across adjacent cues
- unwanted vocals, speech, artifacts, or abrupt changes
- availability of required stems and alternates
- provenance and license status
- edit usability

Return `Approved`, `Needs revision`, `Blocked`, or `Rejected`, with the exact affected Cue IDs.

