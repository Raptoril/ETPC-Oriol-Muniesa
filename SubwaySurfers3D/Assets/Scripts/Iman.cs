using UnityEngine;

public class CoinMagnet : MonoBehaviour
{
    public float magnetDuration = 6f;
    public ControladordeIman ControladordeIman;
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger con: " + other.name);

        ControladordeIman magnet = other.GetComponent<ControladordeIman>();

        

        magnet.ActivateMagnet(magnetDuration);
        Destroy(gameObject);
    }


}