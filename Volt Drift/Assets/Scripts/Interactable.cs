using UnityEngine;

/// <summary>
/// Base class for objects in the scene that affect the player on trigger touch.
/// Holds shared trigger detection, data setup, and virtual Apply behavior.
/// </summary>
public class Interactable : MonoBehaviour
{
    [SerializeField] protected string itemName = "Item";
    [SerializeField] protected int energyAmount = 20;
    [SerializeField] protected bool destroyOnTouch = false;

    protected EnergyItemData itemData;

    private void Start()
    {
        itemData = new EnergyItemData(itemName, energyAmount);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            Apply(player);

            if (destroyOnTouch)
            {
                Destroy(gameObject);
            }
        }
    }

    protected virtual void Apply(PlayerController player)
    {
        Debug.Log(itemData.Label + " touched! Energy is now: " + player.Energy);
    }
}
