# Unity Tower Defense Starter

A clean Unity 2D starter repo for an overhead, arena-style tower-defense game inspired by the premise of **The Tower**: a central tower survives waves of enemies, earns currency, and grows through upgrades.

This is intentionally a **starter foundation**, not a full asset-heavy demo. I found public Unity tower-defense demos, including an MIT-licensed one ([EvanderChristianDumalang/Tower-Defense](https://github.com/EvanderChristianDumalang/Tower-Defense)), but chose a clean project because many demos are old, asset-coupled, or tutorial-specific. This gives us a small codebase we can understand and evolve quickly.

## What is included

- Unity project skeleton (`Assets`, `Packages`, `ProjectSettings`)
- Unity-friendly `.gitignore`
- Core gameplay scripts:
  - `TowerHealth` — central tower health/damage
  - `TowerWeapon` — finds nearest enemy and fires projectiles
  - `Projectile2D` — projectile movement and impact damage
  - `EnemyMover` — enemy movement toward the tower
  - `WaveSpawner` — circular arena spawning, wave scaling
  - `GameDirector` — simple currency/score state
- Editor menu item to generate a playable starter scene:
  - `Tools > Tower Defense Starter > Create Starter Scene`

## Open it in Unity

1. Install Unity Hub.
2. Install Unity **2022.3 LTS** or newer.
3. Clone/open this repo as a Unity project.
4. In Unity, run:
   - `Tools > Tower Defense Starter > Create Starter Scene`
5. Open `Assets/Scenes/Main.unity` if it does not open automatically.
6. Press Play.

## Starter gameplay loop

- Enemies spawn around the arena edge.
- Enemies move toward the central tower.
- The tower auto-fires at the nearest enemy.
- Destroying enemies grants currency.
- Later, we can turn currency into upgrades: fire rate, damage, range, multishot, orbiting shields, AoE, knockback, etc.

## Suggested next milestones

1. Add a real upgrade panel between waves.
2. Add enemy archetypes: fast, tank, swarm, ranged.
3. Add tower upgrade stats as ScriptableObjects.
4. Add permanent progression/meta-currency.
5. Add juice: screen shake, particles, hit flashes, floating damage numbers.
6. Add mobile-friendly input and portrait/landscape UI.

## Project direction

The target feel is **overhead arena defense**, not path/lane tower defense. The camera looks down on a central tower with threats coming from all sides.
