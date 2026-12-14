using UnityEngine;

public class VictoryZone : MonoBehaviour
{
    private bool faseConcluida;

    private void OnTriggerEnter(Collider other)
    {
        if (faseConcluida)
            return;

        PlayerCoins playerCoins = other.GetComponent<PlayerCoins>();

        if (playerCoins == null)
            return;

        if (CoinManager.Instance == null)
        {
            Debug.LogError("CoinManager não encontrado!");
            return;
        }

        faseConcluida = true;

        int moedasColetadas = playerCoins.Coins;
        int totalMoedas = CoinManager.Instance.ObterTotalMoedas();

        PlayerOM.PlayerReachedVictory(
            moedasColetadas,
            totalMoedas
        );

        Debug.Log("Fase concluída!");
        Debug.Log($"Moedas: {moedasColetadas}/{totalMoedas}");
    }
}