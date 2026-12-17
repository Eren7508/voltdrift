using UnityEngine;

/// <summary>
/// Red obstacle cube that inherits from Interactable and decreases the player's Energy.
/// </summary>
public class RedObstacle : Interactable
{
    protected override void Apply(PlayerController player)
    {
        player.Energy -= itemData.Amount;
        base.Apply(player);

        if (player.IsExhausted)
        {
            Debug.Log("Player is exhausted!");
        }
    }
}
