using System;

public static class PlayerOM
{
    public static event Action<int> CoinCollected;
    public static event Action<int> ChangeCoins;
    public static event Action<int, int> VictoryReached; 
    
    
    public static void CoinWasCollected(int valor)
    {
        CoinCollected?.Invoke(valor);
    }

    public static void CoinsAreChanged(int quantidade)
    {
        ChangeCoins?.Invoke(quantidade);
    }


    public static void PlayerReachedVictory(int moedasColetadas, int totalMoedas)
    {
        VictoryReached?.Invoke(moedasColetadas, totalMoedas);
    }
}