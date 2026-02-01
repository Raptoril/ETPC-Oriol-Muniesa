using UnityEngine;

public class DupCoins : MonoBehaviour
{
    public float duration = 5f;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Contadormonedas.Instance.ActivateDoubleCoins(duration);


            Destroy(gameObject);
        }
    }
}
