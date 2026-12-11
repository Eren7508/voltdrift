using UnityEngine;

/// <summary>
/// Green energy orb that increases the player's Energy on trigger collision.
/// </summary>
public class GreenEnergyOrb : MonoBehaviour
{
    [SerializeField] private string orbName = "Green Energy Orb";
    [SerializeField] private int energyReward = 20;

    private EnergyItemData _orbData;

    private void Start()
    {
        _orbData = new EnergyItemData(orbName, energyReward);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Energy += _orbData.Amount;
            Debug.Log(_orbData.Label + " collected! Energy is now: " + player.Energy);
            Destroy(gameObject);
        }
    }
}
