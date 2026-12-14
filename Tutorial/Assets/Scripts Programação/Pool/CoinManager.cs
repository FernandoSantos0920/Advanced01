
using System.Collections.Generic;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    private List<Coins> todasMoedas = new List<Coins>();
    private HashSet<string> moedasColetadas = new HashSet<string>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        RegistrarMoedas();
    }

    private void RegistrarMoedas()
    {
        todasMoedas.Clear();

        Coins[] moedasEncontradas =
            FindObjectsByType<Coins>(FindObjectsSortMode.None);

        foreach (Coins moeda in moedasEncontradas)
        {
            if (string.IsNullOrEmpty(moeda.IdMoeda))
            {
                Debug.LogWarning(
                    $"A moeda {moeda.name} não possui identificador!"
                );

                continue;
            }

            if (moedasColetadas.Contains(moeda.IdMoeda))
                continue;

            todasMoedas.Add(moeda);
        }
    }

    public void ColetarMoeda(Coins moeda)
    {
        if (moeda == null)
            return;

        if (!moedasColetadas.Add(moeda.IdMoeda))
            return;

        PlayerOM.CoinWasCollected(moeda.Valor);

        moeda.DefinirColetada(true);

        Debug.Log($"Moeda {moeda.IdMoeda} coletada!");
    }

    public void RestaurarMoedas(List<string> idsColetados)
    {
        moedasColetadas.Clear();

        foreach (string id in idsColetados)
        {
            moedasColetadas.Add(id);
        }

        foreach (Coins moeda in todasMoedas)
        {
            if (moeda == null)
                continue;

            bool foiColetada = moedasColetadas.Contains(moeda.IdMoeda);

            moeda.DefinirColetada(foiColetada);
        }
    }

    public List<string> ObterMoedasColetadas()
    {
        return new List<string>(moedasColetadas);
    }

    public int ObterTotalMoedas()
    {
        return todasMoedas.Count;
    }
    
    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
