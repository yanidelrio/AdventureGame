# GDD Traceability Matrix

Status: IMPLEMENTED = code exists; TESTED = also covered by an automated test.
Manual play-through of every GDD section 9 checklist is not yet recorded.

| Requirement | Status | Evidence | Notes |
|---|---|---|---|
| AGB-FR-001 | TESTED | `Room.cs`, `RoomTests` | Multiple connected rooms. |
| AGB-FR-002 | IMPLEMENTED | `Program.ShowRoom` | Room description and contents. |
| AGB-FR-003 | TESTED | `Player.TryMove`, `DoorTests` | Closed door blocks movement. |
| AGB-FR-004 | TESTED | `PlayerTests` | Invalid movement keeps location. |
| AGB-FR-005 | TESTED | `Program.HasLight/ShowRoom`, `LampTests` | Dark rooms hidden without light. |
| AGB-FR-006 | TESTED | `Program.Main` Grue block, `GrueCommandTests` | Hazard, safe retreat, lamp reactivation, QUIT. |
| AGB-FR-007 | TESTED | `Lamp.cs`, `LampTests` | Toggle, dropped lamp lights room. |
| AGB-FR-008 | TESTED | `Room.PlaceItem`, `ItemTests` | |
| AGB-FR-009 | TESTED | `Player.TryTake`, `TakeTests` | |
| AGB-FR-010 | TESTED | `Player.Inventory`, `Program.ShowInventory` | |
| AGB-FR-011 | TESTED | `Player.TryDrop`, `TakeTests` | |
| AGB-FR-012 | TESTED | `UseCommand`, `ItemUseTests` | |
| AGB-FR-013 | TESTED | `Lamp`, `Potion`, `Weapon`, `ItemUseTests` | Targets rejected for Lamp/Potion. |
| AGB-FR-014 | TESTED | `Door`, `TreasureChest`, `Program.Main`, `GrueCommandTests.WoodenDoor_*` | Locked Iron Door, unlocked closed Wooden Door, locked chest. |
| AGB-FR-015 | TESTED | `Door.TryOpen`, `TreasureChest.TryOpen` | Key not consumed. |
| AGB-FR-016 | TESTED | `DoorTests`, `TreasureChestTests` | Already-open feedback. |
| AGB-FR-017 | TESTED | `Lever`, `InteractCommand`, `InteractableTests` | |
| AGB-FR-018 | IMPLEMENTED | `Room.Goblins` | |
| AGB-FR-019 | TESTED | `Goblin`, `GoblinTests` | |
| AGB-FR-020 | TESTED | `Goblin.TryBlockPassage`, `GoblinTests` | Wound then defeat; removed by Weapon. |
| AGB-FR-021 | TESTED | `TreasureChest`, `TreasureChestTests` | |
| AGB-FR-022 | TESTED | `TreasureChest.TryOpen` | Treasure released only on open. |
| AGB-FR-023 | TESTED | `Program.Main`, `TreasureChestTests` | Victory on carrying Treasure. |
| AGB-FR-024 | TESTED | `Player.Defeat`, `GrueCommandTests`, `GoblinTests` | |
| AGB-FR-025 | TESTED | `Program.Main`, `GrueCommandTests` | |
| AGB-RULE-001 | IMPLEMENTED | `Room`, `Player` | Unique placement is the designer's job. |
| AGB-RULE-002 | TESTED | `TakeTests` | |
| AGB-RULE-003 | TESTED | `DoorTests`, `ItemUseTests` | |
| AGB-RULE-004 | TESTED | `Item.TryUse` fallback | |
| AGB-RULE-005 | TESTED | `ItemUseTests` | |
| AGB-NFR-001 | IMPLEMENTED | `Program.Main` | |
| AGB-NFR-002 | IMPLEMENTED | Command messages | |
| AGB-NFR-003 | TESTED | `GrueCommandTests` | Malformed input rejected safely. |
| AGB-NFR-004 | TESTED | `TreasureChestTests` | Repeatable winning path. |
| AGB-NFR-005 | IMPLEMENTED | `README.md` | |
| AGB-NFR-006 | TESTED | `ICommand.DescribeInterruptedAttempt` | Per-command Grue narration. |
