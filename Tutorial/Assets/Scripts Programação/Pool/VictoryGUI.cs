using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;
public class VictoryGUI : MonoBehaviour
{
    [Header("Interface de Vitória")]
    [SerializeField] private GameObject panelVictory;
    [SerializeField] private TMP_Text textCoins;

    private bool aguardandoContinuacao;

    private void Awake()
    {
        panelVictory.SetActive(false);
    }

    private void OnEnable()
    {
        PlayerOM.VictoryReached += MostrarVitoria;
    }

    private void OnDisable()
    {
        PlayerOM.VictoryReached -= MostrarVitoria;
    }

    private void Update()
    {
        if (!aguardandoContinuacao)
            return;

        if (Keyboard.current != null &&
            Keyboard.current.enterKey.wasPressedThisFrame)
        {
            ContinuarFase();
        }
    }

    private void MostrarVitoria(int moedasColetadas, int totalMoedas)
    {
        if (aguardandoContinuacao)
            return;

        aguardandoContinuacao = true;

        textCoins.text = $"Moedas: {moedasColetadas} / {totalMoedas}";

        panelVictory.SetActive(true);

        Time.timeScale = 0f;

        Debug.Log("Aguardando o jogador continuar...");
    }

    private void ContinuarFase()
    {
        aguardandoContinuacao = false;

        Time.timeScale = 1f;

        if (GameManager.Instance != null)
        {
            GameManager.Instance.CarregarProximaFase();
        }
        else
        {
            Debug.LogError("GameManager não encontrado!");
        }
    }
}
