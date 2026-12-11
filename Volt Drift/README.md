# Volt Drift

Volt Drift is a simple 3D obstacle-avoidance and energy-collection game built in Unity using Object-Oriented Programming principles. The player controls a cube character to dodge red hazards that drain energy and collect green orbs that restore it while keeping energy within protected minimum and maximum bounds.

main character = PlayerController
protected value = Energy (clamped between 0 and 100, with read-only IsExhausted / HasEnergy property)
decreases it = Obstacle
increases it = EnergyOrb
data class = EnergyItemData