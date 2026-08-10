# Setup and run instructions

This project skeleton is designed to be imported into a Unity project.

Steps:
1. Install Unity (2021.3 LTS or newer recommended).
2. Clone this repo and switch to `feature/advanced-prototype` branch:
   git clone https://github.com/wwon52621-glitch/wong.git
   cd wong
   git fetch
   git checkout feature/advanced-prototype
3. Open or create a Unity project, then copy the `Assets/` folder from this repository into the Unity project's root.
4. In Unity, create a new Scene and add a 2D Camera. Create simple GameObjects:
   - Player: add SpriteRenderer (use placeholder), Rigidbody2D, CircleCollider2D, PlayerController script and assign groundCheck and groundLayer.
   - Weapon: create empty child object under Player, add WeaponSystem and set firePoint and projectile prefab (create a simple square sprite with Rigidbody2D).
   - Boss: create empty GameObject, add BossController, assign patrol points and firePoint.
5. Press Play. The scripts are minimal and intended as a starting point for expansion.

If you want, I can also create Unity package or a sample scene with prefabs — say the word and I'll add it.
