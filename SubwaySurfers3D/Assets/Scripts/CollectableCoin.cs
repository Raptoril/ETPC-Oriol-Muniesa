using UnityEngine;

public class CollectableCoin : MonoBehaviour
{
    private BoxCollider _box;
    private Transform target;
    private bool magnetActive;
    public float magnetSpeed = 20f;
    private bool collected = false;

    public void ActivateMagnet(Transform player)
    {
        target = player;
        magnetActive = true;
    }

    private void Update()
    {
        if (!magnetActive || target == null) return;

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            magnetSpeed * Time.deltaTime
        );
    }


    private void OnTriggerEnter(Collider other)
    {
        if (collected) return;

        if (other.CompareTag("Player"))
        {
            collected = true;

            // Desactivar para evitar múltiples triggers
            gameObject.SetActive(false);
            
            Contadormonedas.Instance.AddCoin(1);
            Destroy(gameObject);
        }
    }
}
