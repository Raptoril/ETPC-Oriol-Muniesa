using UnityEngine;
using TMPro;

public class DistanceTracker : MonoBehaviour
{
    [Header("Referencias")]
    public PlayerController player;
    public TextMeshProUGUI distanceText;

    private float totalDistance = 0f;
    private float lastZ;

    private void Start()
    {
        lastZ = player.transform.position.z;
    }

    private void Update()
    {
        float currentZ = player.transform.position.z;
        float deltaZ = currentZ - lastZ;

        if (deltaZ > 0)
            totalDistance += deltaZ;

        lastZ = currentZ;

        if (distanceText != null)
            distanceText.text = Mathf.FloorToInt(totalDistance) + " m";
    }

    public float GetDistance()
    {
        return totalDistance;
    }
}
