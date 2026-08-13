# Audio Assets And Statuses

## Stable IDs

```text
Voice: V001
Voice reference: VREF001
Dialogue: DLG001
Narration: NAR001
Take: TAKE001
Music: MUS001
Music cue: CUE001
Sound effect: SFX001
Ambience: AMB001
Audio task: AUDTASK001
Audio package: AUDPKG001
```

Use a stable logical ID plus an incrementing version. Never encode approval by renaming the logical ID; store approval as metadata.

## Voice Record

```json
{
  "id": "V001",
  "name": "Character voice",
  "source_type": "preset | clone | design",
  "provider": "provider-name",
  "model": "model-name",
  "provider_voice_id": "external-id",
  "language": "zh-CN",
  "dialect": "standard",
  "voice_traits": ["restrained", "low-mid register"],
  "reference_ids": ["VREF001"],
  "consent_status": "consent-verified",
  "license_status": "cleared",
  "status": "approved"
}
```

## Dialogue And Take Records

```json
{
  "id": "DLG001",
  "character_id": "C001",
  "voice_id": "V001",
  "shot_ids": ["SH003"],
  "text": "We must leave before dawn.",
  "language": "en-US",
  "emotion": "restrained tension",
  "target_duration": 3.6,
  "pronunciation": {},
  "selected_take_id": "TAKE001",
  "status": "approved"
}
```

```json
{
  "id": "TAKE001",
  "dialogue_id": "DLG001",
  "voice_id": "V001",
  "version": 2,
  "operation": "speech-to-speech",
  "file_path": "generated/audio/DLG001_TAKE001_v02.wav",
  "duration": 3.58,
  "provider": "provider-name",
  "model": "model-name",
  "settings": {},
  "source_reference_ids": ["VREF001"],
  "qa": {"decision": "Approved"},
  "status": "approved"
}
```

## Music Cue Record

```json
{
  "id": "CUE001",
  "music_id": "MUS001",
  "shot_ids": ["SH001", "SH002"],
  "start": 0.0,
  "end": 12.5,
  "purpose": "build restrained suspense",
  "entry": "fade in under room tone",
  "exit": "resolve before dialogue reveal",
  "dialogue_avoidance": ["DLG001"],
  "loopable": false,
  "file_path": "generated/audio/MUS001_CUE001_v01.wav",
  "license_status": "cleared",
  "qa": {"decision": "Approved"},
  "status": "approved"
}
```

## Status Rules

```text
design readiness: missing / provisional / ready / blocked
execution status: planned / user-confirmation-required / external-execution-pending / generated-pending-qa / approved / revision-required / rejected
consent status: not-required / pending-consent / consent-supplied / consent-verified / restricted / rejected
license status: unknown / pending / cleared / restricted / expired / rejected
audio readiness: missing / partial / ready / blocked / rejected
```

Required assets may not be `ready` when the file path is missing, QA is not `Approved`, provenance is unknown, consent is insufficient, or the license is pending.

## File Naming

Prefer:

```text
V001_audition_neutral_v01.wav
DLG001_TAKE001_v02.wav
NAR001_TAKE004_v01.wav
MUS001_CUE001_v03.wav
SFX001_door_latch_v01.wav
AMB001_night_corridor_v01.wav
AUDPKG001_SH001-SH004_v01.json
```

Store provider IDs and approval in metadata, not only in filenames.

