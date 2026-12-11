using UnityEngine;

/// <summary>
/// Controls the main player cube and protects its Energy value
/// so it always stays between minEnergy and maxEnergy.
/// </summary>
public class PlayerController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private int minEnergy = 0;
    [SerializeField] private int maxEnergy = 100;
    [SerializeField] private int startingEnergy = 50;

    private int _energy;

    public int Energy
    {
        get { return _energy; }
        set
        {
            if (value < minEnergy)
            {
                _energy = minEnergy;
            }
            else if (value > maxEnergy)
            {
                _energy = maxEnergy;
            }
            else
            {
                _energy = value;
            }
        }
    }

    public bool IsExhausted => Energy <= minEnergy;

    private void Start()
    {
        Energy = startingEnergy;
        Debug.Log("Player started with Energy: " + Energy);
    }

    private void Update()
    {
        if (IsExhausted)
        {
            return;
        }

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");

        Vector3 movement = new Vector3(horizontal, 0f, vertical);
        transform.Translate(movement * (moveSpeed * Time.deltaTime));
    }
}
