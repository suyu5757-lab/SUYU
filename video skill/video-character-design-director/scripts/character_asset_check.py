#!/usr/bin/env python3
"""Check AI video character asset readiness from a JSON file.

This script is intentionally read-only. It does not create, modify, move, or
delete project files.
"""

from __future__ import annotations

import argparse
import json
import sys
from pathlib import Path
from typing import Any


A_LEVEL_REQUIRED_ASSETS = {
    "master_reference",
    "face_closeup",
    "expression_sheet",
}

A_LEVEL_RECOMMENDED_ASSETS = {
    "side_view",
    "back_view",
    "costume_breakdown",
}

ANCHOR_GROUPS = {
    "face": ("face_identity_anchors",),
    "hair": ("hair_silhouette_anchors",),
    "costume": ("costume_design_breakdown",),
    "motion": ("body_and_motion_language",),
    "continuity": ("continuity_locks",),
}

OPENAI_PROMPT_PACK_FIELDS = {
    "prompt_intent",
    "character_identity_lock",
    "costume_and_materials",
    "must_preserve",
    "must_avoid",
    "generation_notes",
}

CLEAN_DESIGN_BACKGROUNDS = {
    "white",
    "off_white",
    "neutral_gray",
    "transparent",
    "simple_neutral",
}


def is_filled(value: Any) -> bool:
    if value is None:
        return False
    if isinstance(value, str):
        return bool(value.strip())
    if isinstance(value, (list, tuple, set, dict)):
        return bool(value)
    return True


def as_set(value: Any) -> set[str]:
    if not isinstance(value, list):
        return set()
    result = set()
    for item in value:
        if isinstance(item, str) and item.strip():
            result.add(item.strip())
        elif isinstance(item, dict):
            asset_type = item.get("type") or item.get("asset_type") or item.get("name")
            if isinstance(asset_type, str) and asset_type.strip():
                result.add(asset_type.strip())
    return result


def asset_records(value: Any) -> list[dict[str, Any]]:
    if not isinstance(value, list):
        return []
    return [item for item in value if isinstance(item, dict)]


def find_asset(records: list[dict[str, Any]], asset_type: str) -> dict[str, Any] | None:
    for record in records:
        record_type = record.get("type") or record.get("asset_type") or record.get("name")
        if record_type == asset_type:
            return record
    return None


def character_status(character: dict[str, Any]) -> dict[str, Any]:
    priority = str(character.get("priority", "B")).upper()
    available_assets = as_set(character.get("available_assets"))
    available_asset_records = asset_records(character.get("available_assets"))
    required_assets = as_set(character.get("required_assets"))

    required_for_priority = set()
    recommended_for_priority = set()
    if priority == "A":
        required_for_priority = A_LEVEL_REQUIRED_ASSETS
        recommended_for_priority = A_LEVEL_RECOMMENDED_ASSETS
    elif priority == "B":
        required_for_priority = {"master_reference"}
        recommended_for_priority = {"face_closeup"}

    explicitly_required = required_assets or required_for_priority
    missing_required_assets = sorted(explicitly_required - available_assets)
    missing_recommended_assets = sorted(recommended_for_priority - available_assets)

    missing_anchor_groups = []
    for label, keys in ANCHOR_GROUPS.items():
        if not any(is_filled(character.get(key)) for key in keys):
            missing_anchor_groups.append(label)

    drift_risks = character.get("drift_risks") or character.get("forbidden_drift") or []
    must_avoid = character.get("must_avoid") or character.get("negative_prompt_locks") or []
    prompt_pack = character.get("openai_image_prompt_pack")
    missing_prompt_pack_fields = prompt_pack_status(prompt_pack)
    reference_roles = character.get("reference_image_roles") or []
    pack_reference_roles = {}
    if isinstance(prompt_pack, dict):
        pack_reference_roles = prompt_pack.get("reference_image_roles") or {}
    has_reference_roles = is_filled(reference_roles) or is_filled(pack_reference_roles)
    design_background_issues = design_asset_issues(available_asset_records)

    blockers = []
    if priority == "A" and missing_required_assets:
        blockers.append("missing required A-level assets")
    if priority == "A" and missing_anchor_groups:
        blockers.append("missing required identity/design anchor groups")
    if priority in {"A", "B"} and not is_filled(character.get("continuity_locks")):
        blockers.append("missing continuity locks")
    if priority == "A" and missing_prompt_pack_fields:
        blockers.append("missing OpenAI image prompt pack fields")
    if priority == "A" and not is_filled(must_avoid):
        blockers.append("missing Must avoid constraints")
    if priority == "A" and design_background_issues:
        blockers.append("design asset background issue")

    if blockers:
        readiness = "blocked" if priority == "A" else "partial"
    elif missing_recommended_assets or missing_anchor_groups:
        readiness = "partial"
    else:
        readiness = "ready"

    return {
        "id": character.get("id", "UNKNOWN"),
        "name": character.get("name", "Unnamed character"),
        "priority": priority,
        "readiness": readiness,
        "missing_required_assets": missing_required_assets,
        "missing_recommended_assets": missing_recommended_assets,
        "missing_anchor_groups": missing_anchor_groups,
        "missing_openai_prompt_pack_fields": missing_prompt_pack_fields,
        "has_reference_image_roles": has_reference_roles,
        "design_background_issues": design_background_issues,
        "drift_risks": drift_risks,
        "must_avoid": must_avoid,
        "recommended_next_step": next_step(
            priority,
            missing_required_assets,
            missing_anchor_groups,
            missing_recommended_assets,
            missing_prompt_pack_fields,
            design_background_issues,
        ),
    }


def design_asset_issues(records: list[dict[str, Any]]) -> list[str]:
    issues = []
    master = find_asset(records, "master_reference")
    if not master:
        return issues

    role = str(master.get("asset_role", "")).upper()
    background = str(master.get("background_type", "unknown"))
    if role and role != "DES":
        issues.append("master_reference asset_role should be DES, not " + role)
    if background not in CLEAN_DESIGN_BACKGROUNDS:
        issues.append(
            "master_reference background_type should be white/off_white/neutral_gray/simple_neutral, not "
            + background
        )
    return issues


def prompt_pack_status(prompt_pack: Any) -> list[str]:
    if not isinstance(prompt_pack, dict):
        return sorted(OPENAI_PROMPT_PACK_FIELDS)
    missing = []
    for field in OPENAI_PROMPT_PACK_FIELDS:
        if not is_filled(prompt_pack.get(field)):
            missing.append(field)
    return sorted(missing)


def next_step(
    priority: str,
    missing_required_assets: list[str],
    missing_anchor_groups: list[str],
    missing_recommended_assets: list[str],
    missing_prompt_pack_fields: list[str],
    design_background_issues: list[str],
) -> str:
    if missing_required_assets:
        return "Create or approve missing required character assets: " + ", ".join(
            missing_required_assets
        )
    if missing_anchor_groups:
        return "Define missing character design anchors: " + ", ".join(
            missing_anchor_groups
        )
    if missing_prompt_pack_fields:
        return "Complete the OpenAI Image Prompt Pack fields: " + ", ".join(
            missing_prompt_pack_fields
        )
    if design_background_issues:
        return "Regenerate or reclassify design asset: " + "; ".join(
            design_background_issues
        )
    if priority == "A" and missing_recommended_assets:
        return "Plan recommended A-level support assets: " + ", ".join(
            missing_recommended_assets
        )
    return "Return character as ready or near-ready to video-asset-regulator."


def load_characters(path: Path) -> list[dict[str, Any]]:
    with path.open("r", encoding="utf-8-sig") as handle:
        data = json.load(handle)
    if isinstance(data, dict) and isinstance(data.get("characters"), list):
        return [item for item in data["characters"] if isinstance(item, dict)]
    if isinstance(data, list):
        return [item for item in data if isinstance(item, dict)]
    raise ValueError("JSON must be a list of characters or an object with a characters list.")


def print_report(results: list[dict[str, Any]]) -> None:
    for result in results:
        print(f"Character: {result['id']} - {result['name']}")
        print(f"Priority: {result['priority']}")
        print(f"Readiness: {result['readiness']}")
        print(
            "Missing required assets: "
            + (", ".join(result["missing_required_assets"]) or "none")
        )
        print(
            "Missing recommended assets: "
            + (", ".join(result["missing_recommended_assets"]) or "none")
        )
        print(
            "Missing anchor groups: "
            + (", ".join(result["missing_anchor_groups"]) or "none")
        )
        print(
            "Missing OpenAI prompt pack fields: "
            + (", ".join(result["missing_openai_prompt_pack_fields"]) or "none")
        )
        print(
            "Reference image roles declared: "
            + ("yes" if result["has_reference_image_roles"] else "no")
        )
        print(
            "Design background issues: "
            + ("; ".join(result["design_background_issues"]) or "none")
        )
        print(
            "Drift risks: "
            + (
                ", ".join(map(str, result["drift_risks"]))
                if result["drift_risks"]
                else "none listed"
            )
        )
        print(
            "Must avoid constraints: "
            + (
                ", ".join(map(str, result["must_avoid"]))
                if result["must_avoid"]
                else "none listed"
            )
        )
        print(f"Recommended next step: {result['recommended_next_step']}")
        print()


def main(argv: list[str] | None = None) -> int:
    parser = argparse.ArgumentParser(
        description="Check video character asset readiness from one JSON file."
    )
    parser.add_argument("json_file", help="Path to a character asset JSON file.")
    args = parser.parse_args(argv)

    path = Path(args.json_file).expanduser()
    if not path.is_file():
        print(f"Input file not found: {path}", file=sys.stderr)
        return 2

    try:
        characters = load_characters(path)
        results = [character_status(character) for character in characters]
    except Exception as exc:  # noqa: BLE001 - CLI should show concise errors.
        print(f"Could not check character assets: {exc}", file=sys.stderr)
        return 1

    if not results:
        print("No character records found.")
        return 1

    print_report(results)
    return 0


if __name__ == "__main__":
    raise SystemExit(main())
