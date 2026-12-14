using UnityEngine;

public class PlayerCoins : MonoBehaviour
{
    private int coins;

    public int Coins => coins;

    private void OnEnable()
    {
        PlayerOM.CoinCollected += CollectCoins;
    }

    private void OnDisable()
    {
        PlayerOM.CoinCollected -= CollectCoins;
    }

    private void Start()
    {
        PlayerOM.CoinsAreChanged(coins);
    }

    private void CollectCoins(int valor)
    {
        coins += valor;

        PlayerOM.CoinsAreChanged(coins);

        Debug.Log($"Moedas coletadas: {coins}");
    }

    public void DefinirMoedas(int quantidade)
    {
        coins = Mathf.Max(0, quantidade);

        PlayerOM.CoinsAreChanged(coins);
    }

    public void ResetarMoedas()
    {
        DefinirMoedas(0);
    }
}