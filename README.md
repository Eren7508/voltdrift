# Volt Drift

Volt Drift is a simple 3D obstacle-avoidance and energy-collection game built in Unity with C# using basic Object-Oriented Programming (OOP) principles. The player controls a 3D cube across a plane using the keyboard, dodging red obstacle cubes that drain energy while collecting green energy orbs that restore it.

## OOP Roles

main character = PlayerController (`Volt Drift/Assets/Scripts/PlayerController.cs`)
protected value = Energy (`PlayerController.Energy` with private `_energy` backing field, min/max guard, and read-only `IsExhausted` property)
decreases it = RedObstacle (`Volt Drift/Assets/Scripts/RedObstacle.cs`)
increases it = GreenEnergyOrb (`Volt Drift/Assets/Scripts/GreenEnergyOrb.cs`)
data class = EnergyItemData (`Volt Drift/Assets/Scripts/EnergyItemData.cs`)

## Quick Scene Setup in Unity

1. **Ground:** Create a **Plane** (`GameObject > 3D Object > Plane`) at `(0, 0, 0)`.
2. **Player:** Create a **Cube** at `(0, 0.5, 0)`, add a **Rigidbody** (disable **Use Gravity** or freeze Y position & rotations), and attach `PlayerController`.
3. **Red Obstacle:** Create a **Cube** with a red material, set its **Box Collider** to **Is Trigger = true**, and attach `RedObstacle`.
4. **Green Energy Orb:** Create a **Sphere** with a green material, set its **Sphere Collider** to **Is Trigger = true**, and attach `GreenEnergyOrb`.
