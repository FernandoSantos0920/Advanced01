using UnityEngine;

public class AutomaticShootSystem : MonoBehaviour
{
    [Header("Referências")]
    [SerializeField] private Transform firePoint;

    [Header("Configurações")]
    [SerializeField] private float intervaloDisparo = 0.5f;
    [SerializeField] private float velocidadeBala = 15f;

    private float tempoDisparo;

    private void Update()
    {
        tempoDisparo += Time.deltaTime;

        if (tempoDisparo >= intervaloDisparo)
        {
            ProcurarMoeda();
            tempoDisparo = 0f;
        }
    }

    private void ProcurarMoeda()
    {
        Coins[] moedas = FindObjectsByType<Coins>(FindObjectsSortMode.None);

        Coins moedaMaisProxima = null;
        float menorDistancia = Mathf.Infinity;

        foreach (Coins moeda in moedas)
        {
            if (!moeda.gameObject.activeInHierarchy)
                continue;

            float distancia = Vector3.Distance(transform.position, moeda.transform.position);

            if (distancia < menorDistancia)
            {
                menorDistancia = distancia;
                moedaMaisProxima = moeda;
            }
        }

        if (moedaMaisProxima == null)
            return;

        Vector3 direcao = (
            moedaMaisProxima.transform.position - firePoint.position).normalized;

        Bullet bala = BulletPoolManager.Instance.PegarBala();

        bala.Disparar(firePoint.position, direcao, velocidadeBala);
    }
}
