# Space Defense Station (Meta XR)

A Virtual and Mixed Reality defense game built with the Meta XR SDK for Meta Quest.

Your objective is to defend an orbital station equipped with 4 turrets facing the cardinal directions (North, South, East, and West). Enemies attack in waves from different sectors, requiring you to move across the facility, manage weapon heat, and protect the base's health across 4 consecutive rounds.

---

## How to Play

- **Move Around the Station**: Use teleportation to quickly reposition yourself between turrets depending on where the enemy bots are approaching from.
- **Operate the Turrets**: Grab each console's joystick with your virtual hand to aim the cannons, and squeeze the trigger to open fire.
- **Manage Weapon Heat**: Firing continuously causes the turret to overheat. If it maxes out, weapons will lock up until they cool down below the safety threshold.
- **Trigger the Waves**: Push the physical 3D button on each desk console to launch the next attack wave.
- **Win or Lose**: Eliminate all incoming hostiles across 4 waves to secure the facility and win. If enemies reach the central station and deplete your base health, you lose. You can restart the game at any time by pressing any desk button.

---

## Integrated Meta XR Building Blocks

- **Passthrough (Mixed Reality)**: Blends the virtual orbital outpost directly into your physical room environment.
- **Locomotion (Teleportation)**: Fast and comfortable ray-based teleportation designed to prevent motion sickness.
- **Poke Interaction**: Physics-driven 3D desk buttons that depress with realistic finger touch.
- **Grab Interaction**: Natural hand-tracking and controller grip physics to hold and rotate the turret joysticks.
- **Haptics**: Crisp tactile vibration feedback on Meta Quest Touch controllers with every cannon blast.
- **Text-to-Speech (TTS Agent)**: An AI voice narrator that broadcasts real-time tactical alerts for incoming waves and critical weapon overheating.

---

## Audio and Interface

- **Dynamic Sound Design**: Looping ambient score, 3D spatialized cannon fire at each turret, wave klaxons, teleport cues, and procedural footsteps that match your real-world walking pace.
- **Holographic Displays**: Each station features a real-time monitor showing the active wave, enemy count, barrel temperature, and shared base health. The screen glass clears completely during active combat so you always have an unobstructed view of the battlefield.

---

## Requirements

- Unity 2022.3 LTS or higher.
- Meta Quest 2, 3, or Pro (Standalone Android or Quest Link).
- Meta XR Core SDK and Meta XR Interaction SDK (OpenXR).
