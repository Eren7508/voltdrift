using UnityEngine;

/// <summary>
/// Red obstacle cube that decreases the player's Energy on trigger collision.
/// </summary>
public class RedObstacle : MonoBehaviour
{
    [SerializeField] private string obstacleName = "Red Obstacle";
    [SerializeField] private int energyPenalty = 25;

    private EnergyItemData _obstacleData;

    private void Start()
    {
        _obstacleData = new EnergyItemData(obstacleName, energyPenalty);
    }

    private void OnTriggerEnter(Collider other)
    {
        PlayerController player = other.GetComponent<PlayerController>();

        if (player != null)
        {
            player.Energy -= _obstacleData.Amount;
            Debug.Log(_obstacleData.Label + " hit! Energy is now: " + player.Energy);

            if (player.IsExhausted)
            {
                Debug.Log("Player is exhausted!");
            }
        }
    }
}
