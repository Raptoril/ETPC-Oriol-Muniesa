using TMPro;
using UnityEngine;

public class Modificadortextaci : MonoBehaviour
{
    public TextMeshProUGUI coinText;

    private void Awake()
    {
        coinText = GetComponent<TextMeshProUGUI>();
    }

    private void Start()
    {
        if (Contadormonedas.Instance == null)
        {
            Debug.LogError("CoinManager NO existe en la escena");
            return;
        }

        Contadormonedas.Instance.OnCoinsChanged += UpdateCoins;
        UpdateCoins(0);
    }

    private void UpdateCoins(int value)
    {
        coinText.text = value.ToString();
    }

    private void OnDestroy()
    {
        if (Contadormonedas.Instance != null)
            Contadormonedas.Instance.OnCoinsChanged -= UpdateCoins;
    }
}
