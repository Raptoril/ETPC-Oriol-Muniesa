using UnityEngine;
using System.Collections;

public class ControladordeIman : MonoBehaviour
{
    public float RadioDeRecogida = 8f;
    private bool ImanActivo;
    private Coroutine magnetCoroutine;
    public CollectableCoin coin;

    public bool IsMagnetActive => ImanActivo;

    public void ActivateMagnet(float duration)
    {
        if (magnetCoroutine != null)
            StopCoroutine(magnetCoroutine);

        magnetCoroutine = StartCoroutine(MagnetRoutine(duration));
    }

    private IEnumerator MagnetRoutine(float duration)
    {
        ImanActivo = true;
        yield return new WaitForSeconds(duration);
        ImanActivo = false;
    }

    private void Update()
    {
        if (!ImanActivo) return;

        Collider[] hits = Physics.OverlapSphere
        (
            transform.position,
                RadioDeRecogida
        );

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Coin"))
            {

                hit.GetComponent<CollectableCoin>()
                ?.ActivateMagnet(transform);
            }
        }
    }
}
