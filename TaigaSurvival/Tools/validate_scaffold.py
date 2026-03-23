#!/usr/bin/env python3
"""Lightweight static validation for TaigaSurvival scaffold."""
from pathlib import Path
import sys

ROOT = Path(__file__).resolve().parents[1]
SCRIPTS = ROOT / "Assets" / "Scripts"

REQUIRED = [
    "World/WorldGenerator.cs",
    "World/WeatherSystem.cs",
    "Survival/PlayerSurvivalController.cs",
    "Inventory/PlayerInventory.cs",
    "Crafting/CraftingSystem.cs",
    "AI/AnimalAIController.cs",
    "Building/BuildingSystem.cs",
    "Quests/QuestSystem.cs",
    "UI/MobileHUDController.cs",
    "UI/MainMenuController.cs",
    "UI/SettingsMenuController.cs",
    "Core/GameSettings.cs",
    "Core/NetworkSessionManager.cs",
    "Core/SceneFlowController.cs",
]


def check_required_files(errors: list[str]):
    for rel in REQUIRED:
        path = SCRIPTS / rel
        if not path.exists():
            errors.append(f"Missing required script: {path}")


def check_namespace(errors: list[str]):
    for f in SCRIPTS.rglob("*.cs"):
        text = f.read_text(encoding="utf-8")
        if "namespace TaigaSurvival" not in text:
            errors.append(f"Namespace missing or unexpected in: {f}")


def check_world_size(errors: list[str]):
    f = SCRIPTS / "World" / "WorldGenerator.cs"
    if not f.exists():
        return
    text = f.read_text(encoding="utf-8")
    if "worldSizeKm = 10" not in text:
        errors.append("WorldGenerator worldSizeKm default is not 10km (expected 8-12km target range)")


def main() -> int:
    errors: list[str] = []
    check_required_files(errors)
    check_namespace(errors)
    check_world_size(errors)

    if errors:
        print("VALIDATION FAILED")
        for err in errors:
            print(f"- {err}")
        return 1

    count = len(list(SCRIPTS.rglob("*.cs")))
    print("VALIDATION PASSED")
    print(f"- Scripts count: {count}")
    print("- Required systems present")
    print("- Namespaces verified")
    print("- Menu/settings/network scripts present")
    return 0


if __name__ == "__main__":
    sys.exit(main())
