using System;
using UnityEngine;

public class Contadormonedas : MonoBehaviour
{
    public static Contadormonedas Instance;

    private int coins;
    public event Action<int> OnCoinsChanged;

    private bool doubleCoinsActive = false;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);
    }

    public void AddCoin(int amount = 1)
    {
        int finalAmount = doubleCoinsActive ? amount * 2 : amount;
        coins += finalAmount;
        OnCoinsChanged?.Invoke(coins);
        Debug.Log("Monedas actuales: " + coins + " (x2 activo: " + doubleCoinsActive + ")");
    }

    public void ActivateDoubleCoins(float duration)
    {
        StopAllCoroutines();
        StartCoroutine(DoubleCoinRoutine(duration));
    }

    private System.Collections.IEnumerator DoubleCoinRoutine(float duration)
    {
        doubleCoinsActive = true;
        yield return new WaitForSeconds(duration);
        doubleCoinsActive = false;
    }
}
