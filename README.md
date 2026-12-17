# Mind Games

### 🎮 [Play in your browser on itch.io](https://gisellemcneill.itch.io/mind-games)

A 2D point-and-click puzzle/horror game made in Unity.

Mika wakes up alone in an abandoned college with no memory of how she got there. The last thing she remembers is meeting a friend at the mall right before the power went out. Searching room by room, solving puzzles and following hints from Rufus the cat, she has to find a way out and face Hakyma.

> Student project by **Giselle McNeill** and **Alexandra Balan**. Work in progress.

---

## Features

- **Point-and-click exploration.** Turn between the walls of each room and click objects to inspect them.
- **Puzzles.** Hidden clues, collectible notes, objects that reveal secrets, and a keypad lock with a randomized code.
- **Notebook.** Every note you pick up is saved to a notebook you can page through at any time (the game pauses while it's open).
- **Rufus the cat.** A hint system that points you in the right direction when you're stuck.
- **Dialogue with portraits.** Typewriter-style text with typing sounds and click-to-skip.
- **Save and load.** Progress (notes, unlocked doors, revealed objects, current room and wall) is saved to a JSON file.
- **Boss fight.** A rhythm/reaction battle against Hakyma with four attacks, three phases and an enraged mode:
  - **Quick Jab:** press the key before the circle closes.
  - **Combo:** hit a sequence of keys in order.
  - **Chokehold:** mash a key to break free before time runs out.
  - **Mama Mad:** memorize a sequence, then type it back.
  - Hitting an attack fast enough triggers a **perfect counter** for bonus damage.

## Controls

| Action | Input |
| --- | --- |
| Interact / advance dialogue | Left click |
| Look around a room | Click the arrow buttons |
| Open notebook | Notebook button |
| Boss fight | Keys shown on screen |

## Scenes

| Scene | Description |
| --- | --- |
| `MainMenu` | New Game, Continue, Settings, Quit |
| `OpeningCutscene` | Intro story |
| `LectureHall` | First room: notes, clues and the keypad door |
| `DiningHall` | Second room |
| `BossFight` | The fight against Hakyma |

## Built With

- **Unity 6** (6000.5.3f1), 2D (URP)
- **C#**
- **TextMeshPro** for all text
- **Git LFS** for art and audio files

### How the code is organized

- `Interactable` is a base class for anything clickable. Notes, Rufus and other objects inherit from it.
- `DialogueManager` and `Typewriter` show dialogue with character portraits and a typing effect.
- `NotebookManager` stores collected notes and handles paging.
- `SaveManager` writes and reads the save file with `JsonUtility`.
- `AudioManager` is a singleton that plays sound effects from anywhere.
- `HakymaBoss` runs the boss fight as a timer-based state machine (Idle → Telegraph → Attack → Cooldown). Boss and player numbers live in **ScriptableObjects** (`BossStats`, `PlayerStats`), so balancing doesn't need code changes.

## Getting Started

1. Install [Git LFS](https://git-lfs.com/), then clone the repo:
   ```bash
   git lfs install
   git clone https://github.com/gisellemcneill/Mind-Games.git
   ```
2. Open the project in **Unity Hub** with Unity **6000.5.3f1**.
3. Open `Assets/Scenes/MainMenu` and press **Play**.

## Team

- **Giselle McNeill**
- **Alexandra Balan**

## Credits

- **Typewriter effect script:** [name of the person who shared it]
- **Pixel Books** by [creator] (CC0)
- **Book Pack** by Batuhan Karagöl (andelrodis.itch.io)
- **Bottle sprites:** [pack name and creator]
- **UI pack:** [pack name and creator]
- **Fonts:** Lacquer and Special Elite (Google Fonts, SIL Open Font License)
- **Sound effects:** [sources]
