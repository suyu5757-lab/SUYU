# Voice Production Contract

Use this contract for full Voice Controller packages and every video-pipeline handoff. Preserve upstream IDs and increment versions instead of overwriting approved artifacts.

## Canonical Pipeline

```text
video-script-storyboard
-> video-asset-regulator
-> voice-controller casting and provisional music design
-> video-shot-director timing and performance intent
-> voice-controller final takes, music cues, and audio QA
-> video-asset-regulator audio registration
-> video-shot-director
-> seedance-shot-packager @Audio mapping
-> Seedance/Jimeng or another generator
-> video-shot-director generated-video QA
-> edit and final mix
```

## Intake Package

```text
Target skill: voice-controller
Project ID:
Upstream package ID:
Script version:
Storyboard version:
Character IDs:
Shot IDs:
Dialogue and narration:
Shot timing status: missing / provisional / locked
Existing voice and audio assets:
Reference voice assets:
Music references:
Consent and license evidence:
Target language and dialect:
Delivery target:
Required output:
Must preserve:
Must avoid:
Return expected:
```

## Production Task Package

```text
Audio Task ID:
Primary operation:
Target asset IDs:
Relevant character IDs:
Relevant shot IDs:
Source text:
Source audio:
Reference roles:
Voice or music identity lock:
Performance or musical direction:
Pronunciation or cue notes:
Target duration:
Provider-neutral settings:
Approved provider and model:
Expected files and count:
Consent status:
License status:
Execution status:
QA owner: voice-controller
Return target:
```

## Execution Return

```text
Audio Task ID:
Generated asset ID:
Version:
File path or attachment:
Provider:
Model:
Provider asset or voice ID:
Settings:
Source references used:
Duration:
Format:
Sample rate:
Channels:
Billable usage or cost when supplied:
Execution status: generated-pending-qa
```

## QA Return

```text
Asset ID:
Version:
QA type: dialogue / narration / voice / music / sound / technical
Decision: Approved / Needs revision / Blocked / Rejected
Content accuracy:
Identity or musical continuity:
Performance or narrative fit:
Timing:
Technical quality:
Rights and provenance:
Passes:
Failures:
Required next action:
Approved roles:
Relevant shots:
Return target:
```

## Regulator Registration Return

Only `video-asset-regulator` owns top-level readiness registration.

```text
Audio Asset ID:
Class:
Version:
Project path:
Source task ID:
Provider and model:
QA decision:
Consent status:
License status:
Approved roles:
Relevant characters:
Relevant shots:
Continuity locks:
Restrictions:
Audio readiness:
Registered by: video-asset-regulator
```

## Shot Director Handoff

```text
Target skill: video-shot-director
Shot IDs:
Approved dialogue and narration assets:
Selected Take IDs:
Approved music cues:
Approved ambience and SFX:
Dialogue timing:
Performance notes:
Music entry, change, and exit points:
Sound bridges:
Known lip-sync or edit risks:
Missing or blocked audio:
Return expected:
```

## Seedance Handoff

Only send registered, approved audio unless the package is explicitly provisional.

```text
Shot ID:
Audio package readiness: ready / provisional / blocked
@Audio1 asset and role:
@Audio2 asset and role:
@Audio3 asset and role:
Upload duration and format check:
Spoken dialogue timing:
Music rhythm authority:
Sound-effect authority:
Must preserve:
Must avoid:
Return target: seedance-shot-packager
```

