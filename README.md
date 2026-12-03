# CharacterBattleSystem
Stripped, code only showcase of a data-driven character battle system

---

Code from a IN-PROGRESS personal hobby project, slightly modified and stripped down for showcase purposes:

Fully data-driven, head-to-head turn-based battle system. Selectable human vs pre-set monster. Player activates skills from UI, skills affect character statistics, statistics can trigger further automatic skills. Core logic and visual display are run separately via events.

---

Main points of interest:

Encounter/EncounterController
- Handles the core battle flow

Encounter/EncounterEventLog
- Listens to encounter related events and records them
- Plays back events so they can be visualized on UI

UI/EncounterUIController
- Player facing UI / skill activation

Skills/SkillDriver
- Executes the data-based skill effects
