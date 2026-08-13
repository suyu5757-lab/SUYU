# Provider Routing

Provider capabilities, prices, eligibility, regions, retention, and model names change. Before making a current recommendation or executing a call, verify official documentation and cite it to the user.

## Selection Order

1. Identify the operation: TTS, clone, Voice Design, speech-to-speech, enhancement, music generation, or QA.
2. Check language, dialect, emotion, duration, latency, format, and self-hosting requirements.
3. Check consent, custom-voice eligibility, retention, commercial use, and region constraints.
4. Check whether the project already has an approved provider and server-side credential.
5. Compare quality, controllability, cost unit, batch limits, and operational burden.
6. Return one recommended provider, one fallback, and the reason for each.
7. Obtain confirmation before upload, paid use, cloning, or voice creation.

## Capability-Oriented Starting Points

Use these only as routing candidates, not permanent rankings:

| Need | Candidates to verify |
|---|---|
| Fast TTS preview in an existing OpenAI-backed workspace | OpenAI audio speech models |
| Chinese TTS, cloning, or Voice Design | MiniMax, Alibaba Model Studio/CosyVoice, Tencent Cloud |
| Performance-preserving speech-to-speech | ElevenLabs Voice Changer or another verified STS provider |
| Multilingual premium production | ElevenLabs, Azure Speech, Google Cloud TTS |
| Local or private deployment | CosyVoice or another reviewed self-hosted model |
| Recording cleanup | local FFmpeg/audio tools, Adobe Enhance Speech, or a reviewed enhancement service |
| Music generation | a user-approved music provider with verified commercial-use terms |

## Provider-Neutral Settings

Store intent separately from vendor parameters:

```json
{
  "language": "zh-CN",
  "dialect": "standard",
  "emotion": "restrained tension",
  "intensity": "medium",
  "pace": "slightly slow",
  "pause_plan": [],
  "emphasis": [],
  "target_duration": 3.6,
  "pronunciation": {},
  "performance_reference_id": null,
  "output_format": "wav"
}
```

Translate these into provider-specific settings only inside the execution adapter or external package. Preserve the provider-neutral intent for reproducibility and migration.

## Execution Safety

- Keep credentials server-side.
- Log provider, model, usage, settings, and returned asset IDs without logging secrets.
- Disclose uploaded files and expected retention when known.
- Do not silently fall back to a different provider when identity or licensing could change.
- If a provider feature is restricted to eligible customers, label it unavailable until eligibility is confirmed.
- If current official documentation cannot be verified, state the uncertainty and produce a provider-neutral package.

