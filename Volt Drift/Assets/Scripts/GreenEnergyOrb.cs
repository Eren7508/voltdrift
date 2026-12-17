using UnityEngine;

/// <summary>
/// Green energy orb that inherits from Interactable and increases the player's Energy.
/// </summary>
public class GreenEnergyOrb : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.Energy += itemData.Amount;
        destroyOnTouch = true;
        base.Apply(player);
    }
}
