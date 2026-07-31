#!/usr/bin/env python3
"""Read-only static checks for the regulated AI-video skill chain."""

from __future__ import annotations

import argparse
import re
import sys
from pathlib import Path


SKILLS = (
    "video-script-storyboard",
    "video-asset-regulator",
    "video-character-design-director",
    "video-scene-design-director",
    "video-prop-design-director",
    "video-fusion-production-director",
    "video-shot-director",
    "seedance-shot-packager",
    "image-copy",
    "image-explore",
    "image-blending",
)

REQUIRED_REFERENCES = (
    (
        "video-asset-regulator",
        "references/video-production-handoff-contract.md",
    ),
    (
        "video-prop-design-director",
        "references/prop-production-checklist.md",
    ),
    (
        "video-shot-director",
        "references/video-shot-output-contract.md",
    ),
)

FORBIDDEN_TEXT = {
    "`character-design-director`": "obsolete skill name",
    "needs later `image-blending` tests": "obsolete video-fusion route",
    "Return to regulator, then `seedance-shot-packager`": (
        "fusion must pass through video-shot-director"
    ),
}

REQUIRED_REGULATOR_TEXT = (
    "User Generation Choice Gate",
    "user-confirmation-required",
    "codex-imagegen-approved",
    "external-chatgpt-selected",
    "generation-deferred",
    "video-production-handoff-contract.md",
)

REQUIRED_SKILL_TEXT = {
    "video-script-storyboard": (
        "Asset Handoff Package",
        "Stable Shot IDs:",
        "Return expected: video-asset-regulator",
    ),
    "video-character-design-director": (
        "Generated Character Image QA",
        "user-confirmation-required",
        "external-chatgpt",
    ),
    "video-scene-design-director": (
        "Generated Scene Image QA",
        "user-confirmation-required",
        "external-chatgpt",
    ),
    "video-prop-design-director": (
        "Generated Prop Image QA",
        "user-confirmation-required",
        "external-chatgpt",
    ),
    "video-fusion-production-director": (
        "Generated Fusion Image QA",
        "Shot usage role:",
        "user-confirmation-required",
        "Fusion prompt readiness:",
        "Fusion asset readiness:",
        "Next mandatory target: video-asset-regulator",
    ),
    "video-shot-director": (
        "Director Package ID:",
        "Approved Asset Registration IDs:",
        "Generated Video QA",
    ),
    "seedance-shot-packager": (
        "Director Package ID exists:",
        "Package readiness: provisional",
        "Do not accept a direct package from `video-asset-regulator`",
        "video-shot-director",
    ),
    "image-copy": ("OpenAI", "video-asset-regulator"),
    "image-explore": ("OpenAI", "video-asset-regulator"),
    "image-blending": ("OpenAI", "video-fusion-production-director"),
}


def read_utf8(path: Path, errors: list[str]) -> str:
    data = path.read_bytes()
    if data.startswith(b"\xef\xbb\xbf"):
        errors.append(f"{path}: UTF-8 BOM is not allowed")
    try:
        return data.decode("utf-8")
    except UnicodeDecodeError as exc:
        errors.append(f"{path}: invalid UTF-8: {exc}")
        return ""


def frontmatter_name(text: str) -> str | None:
    match = re.match(r"^---\n(.*?)\n---\n", text, re.DOTALL)
    if not match:
        return None
    name_match = re.search(r"^name:\s*[\"']?([^\"'\n]+)", match.group(1), re.MULTILINE)
    return name_match.group(1).strip() if name_match else None


def main() -> int:
    parser = argparse.ArgumentParser()
    parser.add_argument(
        "--skills-root",
        type=Path,
        required=True,
        help="Directory containing the video-production skill folders.",
    )
    args = parser.parse_args()
    root = args.skills_root.resolve()
    errors: list[str] = []
    texts: dict[str, str] = {}

    for skill in SKILLS:
        skill_file = root / skill / "SKILL.md"
        if not skill_file.is_file():
            errors.append(f"{skill_file}: missing")
            continue
        text = read_utf8(skill_file, errors)
        texts[skill] = text
        if not text.startswith("---\n"):
            errors.append(f"{skill_file}: must start with --- followed by LF")
        declared_name = frontmatter_name(text)
        if declared_name != skill:
            errors.append(
                f"{skill_file}: frontmatter name {declared_name!r} does not match {skill!r}"
            )

        yaml_path = root / skill / "agents" / "openai.yaml"
        if yaml_path.is_file():
            yaml_text = read_utf8(yaml_path, errors)
            if re.search(r"\bSD\b|Stable Diffusion|SDXL", yaml_text, re.IGNORECASE):
                errors.append(f"{yaml_path}: obsolete SD positioning in UI metadata")

    for skill, relative in REQUIRED_REFERENCES:
        path = root / skill / relative
        if not path.is_file():
            errors.append(f"{path}: required reference missing")
        else:
            read_utf8(path, errors)

    combined = "\n".join(texts.values())
    for phrase, reason in FORBIDDEN_TEXT.items():
        if phrase in combined:
            errors.append(f"forbidden text {phrase!r}: {reason}")

    regulator = texts.get("video-asset-regulator", "")
    for phrase in REQUIRED_REGULATOR_TEXT:
        if phrase not in regulator:
            errors.append(f"video-asset-regulator: missing required text {phrase!r}")

    for skill, phrases in REQUIRED_SKILL_TEXT.items():
        text = texts.get(skill, "")
        for phrase in phrases:
            if phrase not in text:
                errors.append(f"{skill}: missing required text {phrase!r}")

    fusion = texts.get("video-fusion-production-director", "")
    if "video-shot-director" not in fusion:
        errors.append("video-fusion-production-director: missing video-shot-director route")
    if "Shot usage role:" not in fusion:
        errors.append("video-fusion-production-director: missing Shot usage role")

    if errors:
        print("Video pipeline contract check: FAILED")
        for error in errors:
            print(f"- {error}")
        return 1

    print("Video pipeline contract check: PASSED")
    print(f"Skills checked: {len(SKILLS)}")
    return 0


if __name__ == "__main__":
    sys.exit(main())
