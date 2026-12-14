using UnityEngine;

public class Coins : MonoBehaviour
{
    [Header("Identificação")]
    [SerializeField] private string idMoeda;

    [Header("Rotação")]
    [SerializeField] private float velocidadeRotacao = 90f;

    [Header("Configuração da Moeda")]
    [SerializeField] private int resistencia = 5;
    [SerializeField] private int valor = 1;

    private int vidaAtual;
    private bool coletada;

    public string IdMoeda => idMoeda;
    public int Valor => valor;
    public bool Coletada => coletada;

    private void Awake()
    {
        vidaAtual = resistencia;
    }

    private void Update()
    {
        transform.Rotate(
            0f,
            velocidadeRotacao * Time.deltaTime,
            0f
        );
    }

    public void ReceberDano()
    {
        if (coletada)
            return;

        vidaAtual--;

        Debug.Log(
            $"{gameObject.name} recebeu um tiro. " +
            $"Resistência restante: {vidaAtual}"
        );

        if (vidaAtual <= 0)
        {
            ColetarMoeda();
        }
    }

    private void ColetarMoeda()
    {
        if (coletada)
            return;

        CoinManager.Instance.ColetarMoeda(this);
    }

    public void DefinirColetada(bool estado)
    {
        coletada = estado;
        gameObject.SetActive(!estado);

        if (!estado)
            vidaAtual = resistencia;
    }
}