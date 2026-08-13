#!/usr/bin/env python3
"""Read-only validator for Voice Controller JSON packages."""

from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path
from typing import Any


ID_PATTERNS = {
    "voices": re.compile(r"^V\d{3,}$"),
    "voice_references": re.compile(r"^VREF\d{3,}$"),
    "dialogues": re.compile(r"^(DLG|NAR)\d{3,}$"),
    "takes": re.compile(r"^TAKE\d{3,}$"),
    "music_cues": re.compile(r"^CUE\d{3,}$"),
    "sound_effects": re.compile(r"^SFX\d{3,}$"),
    "ambience": re.compile(r"^AMB\d{3,}$"),
}

APPROVED = "approved"
QA_APPROVED = "Approved"
CONSENT_OK = {"not-required", "consent-verified"}
LICENSE_OK = {"cleared", "not-required"}


def _records(data: dict[str, Any], key: str, errors: list[str]) -> list[dict[str, Any]]:
    value = data.get(key, [])
    if not isinstance(value, list):
        errors.append(f"{key}: expected a list")
        return []
    result = []
    for index, item in enumerate(value):
        if not isinstance(item, dict):
            errors.append(f"{key}[{index}]: expected an object")
        else:
            result.append(item)
    return result


def _check_ids(key: str, records: list[dict[str, Any]], errors: list[str]) -> set[str]:
    pattern = ID_PATTERNS[key]
    seen: set[str] = set()
    for index, record in enumerate(records):
        asset_id = record.get("id")
        if not isinstance(asset_id, str) or not pattern.fullmatch(asset_id):
            errors.append(f"{key}[{index}].id: invalid or missing stable ID")
            continue
        if asset_id in seen:
            errors.append(f"{key}: duplicate ID {asset_id}")
        seen.add(asset_id)
    return seen


def validate(data: dict[str, Any], strict: bool = False) -> tuple[list[str], list[str]]:
    errors: list[str] = []
    warnings: list[str] = []
    if not isinstance(data, dict):
        return ["package root must be a JSON object"], []
    if not data.get("project_id"):
        errors.append("project_id: missing")

    collections = {key: _records(data, key, errors) for key in ID_PATTERNS}
    ids = {key: _check_ids(key, value, errors) for key, value in collections.items()}

    for voice in collections["voices"]:
        voice_id = voice.get("id", "<unknown>")
        source_type = voice.get("source_type")
        if source_type not in {"preset", "clone", "design"}:
            errors.append(f"{voice_id}: source_type must be preset, clone, or design")
        if source_type == "clone" and voice.get("consent_status") != "consent-verified":
            errors.append(f"{voice_id}: cloned voice requires consent-verified")
        if voice.get("status") == APPROVED:
            if voice.get("consent_status") not in CONSENT_OK:
                errors.append(f"{voice_id}: approved voice has unresolved consent")
            if not voice.get("provider_voice_id") and not voice.get("file_path"):
                errors.append(f"{voice_id}: approved voice needs provider_voice_id or file_path")

    selected_take_ids: set[str] = set()
    for dialogue in collections["dialogues"]:
        dialogue_id = dialogue.get("id", "<unknown>")
        if not str(dialogue.get("text", "")).strip():
            errors.append(f"{dialogue_id}: text is missing")
        if not dialogue.get("voice_id"):
            errors.append(f"{dialogue_id}: voice_id is missing")
        elif dialogue["voice_id"] not in ids["voices"]:
            errors.append(f"{dialogue_id}: unknown voice_id {dialogue['voice_id']}")
        shot_ids = dialogue.get("shot_ids")
        if not isinstance(shot_ids, list) or not shot_ids:
            errors.append(f"{dialogue_id}: shot_ids must be a non-empty list")
        selected = dialogue.get("selected_take_id")
        if dialogue.get("status") == APPROVED and not selected:
            errors.append(f"{dialogue_id}: approved dialogue requires selected_take_id")
        if selected:
            selected_take_ids.add(selected)

    take_by_id = {take.get("id"): take for take in collections["takes"] if take.get("id")}
    for take in collections["takes"]:
        take_id = take.get("id", "<unknown>")
        if take.get("dialogue_id") not in ids["dialogues"]:
            errors.append(f"{take_id}: unknown dialogue_id {take.get('dialogue_id')}")
        if take.get("voice_id") not in ids["voices"]:
            errors.append(f"{take_id}: unknown voice_id {take.get('voice_id')}")
        version = take.get("version")
        if not isinstance(version, int) or version < 1:
            errors.append(f"{take_id}: version must be a positive integer")
        if take.get("status") == APPROVED:
            if not take.get("file_path"):
                errors.append(f"{take_id}: approved Take requires file_path")
            if not isinstance(take.get("qa"), dict) or take["qa"].get("decision") != QA_APPROVED:
                errors.append(f"{take_id}: approved Take requires QA decision Approved")
            if not take.get("provider") or not take.get("model"):
                errors.append(f"{take_id}: approved Take requires provider and model")

    for selected in selected_take_ids:
        take = take_by_id.get(selected)
        if take is None:
            errors.append(f"selected_take_id {selected}: Take does not exist")
        elif take.get("status") != APPROVED:
            errors.append(f"selected_take_id {selected}: selected Take is not approved")

    for cue in collections["music_cues"]:
        cue_id = cue.get("id", "<unknown>")
        start, end = cue.get("start"), cue.get("end")
        if not isinstance(start, (int, float)) or not isinstance(end, (int, float)) or end <= start:
            errors.append(f"{cue_id}: start/end must be numeric and end must be greater than start")
        if not cue.get("shot_ids"):
            errors.append(f"{cue_id}: shot_ids are missing")
        if cue.get("status") == APPROVED:
            if not cue.get("file_path"):
                errors.append(f"{cue_id}: approved cue requires file_path")
            if cue.get("license_status") not in LICENSE_OK:
                errors.append(f"{cue_id}: approved cue requires cleared or not-required license status")
            if not isinstance(cue.get("qa"), dict) or cue["qa"].get("decision") != QA_APPROVED:
                errors.append(f"{cue_id}: approved cue requires QA decision Approved")

    valid_audio_ids = set().union(*ids.values())
    refs = data.get("seedance_references", [])
    if not isinstance(refs, list):
        errors.append("seedance_references: expected a list")
    else:
        token_pattern = re.compile(r"^@Audio[1-3]$")
        seen_tokens: set[str] = set()
        for index, ref in enumerate(refs):
            if not isinstance(ref, dict):
                errors.append(f"seedance_references[{index}]: expected an object")
                continue
            token = ref.get("token")
            if not isinstance(token, str) or not token_pattern.fullmatch(token):
                errors.append(f"seedance_references[{index}].token: expected @Audio1, @Audio2, or @Audio3")
            elif token in seen_tokens:
                errors.append(f"seedance_references: duplicate token {token}")
            else:
                seen_tokens.add(token)
            if ref.get("asset_id") not in valid_audio_ids:
                errors.append(f"{token or 'audio reference'}: unknown asset_id {ref.get('asset_id')}")
            if not str(ref.get("role", "")).strip():
                errors.append(f"{token or 'audio reference'}: role is missing")

    if strict:
        if not collections["voices"]:
            warnings.append("strict: no voice records")
        if not collections["dialogues"] and not collections["music_cues"]:
            warnings.append("strict: package has neither dialogue nor music cues")
        if warnings:
            errors.extend(warnings)
            warnings = []
    return errors, warnings


def _valid_fixture() -> dict[str, Any]:
    return {
        "project_id": "PRJ001",
        "voices": [{
            "id": "V001", "source_type": "clone", "consent_status": "consent-verified",
            "provider_voice_id": "voice_123", "status": "approved"
        }],
        "voice_references": [{"id": "VREF001"}],
        "dialogues": [{
            "id": "DLG001", "character_id": "C001", "voice_id": "V001",
            "shot_ids": ["SH003"], "text": "Test line", "selected_take_id": "TAKE001",
            "status": "approved"
        }],
        "takes": [{
            "id": "TAKE001", "dialogue_id": "DLG001", "voice_id": "V001", "version": 1,
            "file_path": "generated/audio/DLG001_TAKE001_v01.wav", "provider": "test-provider",
            "model": "test-model", "qa": {"decision": "Approved"}, "status": "approved"
        }],
        "music_cues": [{
            "id": "CUE001", "shot_ids": ["SH003"], "start": 0, "end": 4,
            "file_path": "generated/audio/CUE001_v01.wav", "license_status": "cleared",
            "qa": {"decision": "Approved"}, "status": "approved"
        }],
        "sound_effects": [], "ambience": [],
        "seedance_references": [
            {"token": "@Audio1", "asset_id": "TAKE001", "role": "dialogue performance"},
            {"token": "@Audio2", "asset_id": "CUE001", "role": "music rhythm"}
        ]
    }


def self_test() -> int:
    valid = _valid_fixture()
    errors, _ = validate(valid, strict=True)
    if errors:
        print("SELF-TEST FAIL: valid fixture rejected")
        for error in errors:
            print(f"- {error}")
        return 1
    invalid = _valid_fixture()
    invalid["voices"][0]["consent_status"] = "pending-consent"
    invalid["takes"][0]["qa"] = {"decision": "Needs revision"}
    invalid["music_cues"][0]["end"] = 0
    errors, _ = validate(invalid, strict=True)
    expected_fragments = ["consent-verified", "QA decision Approved", "end must be greater"]
    if not all(any(fragment in error for error in errors) for fragment in expected_fragments):
        print("SELF-TEST FAIL: invalid fixture did not trigger expected errors")
        for error in errors:
            print(f"- {error}")
        return 1
    print("SELF-TEST PASS")
    return 0


def main() -> int:
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("package", nargs="?", type=Path, help="Voice Controller JSON package")
    parser.add_argument("--strict", action="store_true", help="Treat completeness warnings as errors")
    parser.add_argument("--self-test", action="store_true", help="Run built-in tests")
    args = parser.parse_args()
    if args.self_test:
        return self_test()
    if args.package is None:
        parser.error("package is required unless --self-test is used")
    try:
        data = json.loads(args.package.read_text(encoding="utf-8-sig"))
    except (OSError, json.JSONDecodeError) as exc:
        print(f"ERROR: cannot read package: {exc}")
        return 2
    errors, warnings = validate(data, strict=args.strict)
    for warning in warnings:
        print(f"WARNING: {warning}")
    for error in errors:
        print(f"ERROR: {error}")
    if errors:
        print(f"VALIDATION FAILED: {len(errors)} error(s)")
        return 1
    print("VALIDATION PASS")
    return 0


if __name__ == "__main__":
    sys.exit(main())
