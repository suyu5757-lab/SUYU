# Consent And Safety Gates

## Voice Source Classification

Classify every reference voice before cloning or identity-preserving conversion:

1. `self-owned`: the speaker is the user and supplies required consent.
2. `licensed-third-party`: the speaker or rights holder supplies explicit permission.
3. `style-only`: the user may use abstract traits but may not reproduce identity.
4. `public-figure-or-named-person`: do not clone or imitate without verifiable authorization and provider eligibility.
5. `unknown`: block identity-preserving work until provenance is clarified.
6. `restricted`: do not use.

## Consent Gate

Require these fields for `voice-clone` and identity-preserving `speech-to-speech`:

```text
speaker identity recorded
consent evidence supplied
authorized purpose recorded
commercial-use decision recorded
allowed languages and territories recorded
expiry or revocation terms recorded
provider policy eligibility checked
reference file hash recorded
```

Use `pending-consent` when any required field is unresolved. Do not treat possession of an audio file as permission.

## Style-Only Conversion

When cloning is not authorized, extract only non-identifying traits such as:

```text
age impression
vocal register
texture and breathiness
pace and pause density
energy and emotional baseline
accent family when permitted
formal, conversational, theatrical, or documentary delivery
```

Remove the person's name and distinctive catchphrases from the Voice Design package. State that the result must not be recognizably attributable to the reference person.

## Music Rights Gate

Classify music inputs as:

```text
owned master
licensed master
licensed production-music track
public-domain composition with verified recording rights
original generated music
style-only reference
unknown or restricted
```

Do not treat a public link or downloaded file as licensed. Keep composition rights, recording/master rights, synchronization rights, territory, term, and commercial-use status separate when relevant.

Translate named-artist references into abstract musical attributes unless the user has rights to use the actual work. Avoid requesting a near-copy of melody, lyrics, arrangement, or a living artist's distinctive style.

## Data And Credential Safety

- Keep provider keys in server-side environment variables.
- Never store raw keys in frontend code, localStorage, project JSON, prompts, or generated metadata.
- Before upload, disclose which voice, consent, or music files leave the workspace.
- Store hashes and evidence paths; avoid duplicating sensitive consent recordings unnecessarily.
- Follow provider deletion and retention controls when available.
- If an exposed key appears in conversation or source files, recommend rotating it before execution.

## Block Conditions

Return `Blocked` when:

- speaker identity or authority is materially uncertain
- required consent is absent, expired, or revoked
- the request attempts deceptive impersonation or evasion of provider safeguards
- music rights are required but unknown
- source audio contains multiple speakers that cannot be separated reliably
- the requested provider does not permit the intended use

Report the exact missing decision and offer a safe alternative such as Voice Design, a licensed stock voice, original music, or manual recording.

