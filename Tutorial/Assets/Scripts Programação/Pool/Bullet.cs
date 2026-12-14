using UnityEngine;

public class Bullet : MonoBehaviour
{
    [Header("Configurações")]
    [SerializeField] private float distanciaMaxima = 30f;

    private BulletPoolManager bulletPool;

    private Vector3 direcao;
    private float velocidade;
    private float distanciaPercorrida;

    private bool emUso;

    public void ConfigurarPool(BulletPoolManager pool)
    {
        bulletPool = pool;
    }

    public void Disparar(Vector3 origem, Vector3 direcaoDisparo, float velocidadeDisparo)
    {
        transform.position = origem;

        direcao = direcaoDisparo.normalized;
        velocidade = velocidadeDisparo;

        distanciaPercorrida = 0f;
        emUso = true;

        transform.rotation = Quaternion.LookRotation(direcao);
    }

    private void Update()
    {
        if (!emUso)
            return;

        float distancia = velocidade * Time.deltaTime;

        transform.position += direcao * distancia;
        distanciaPercorrida += distancia;

        if (distanciaPercorrida >= distanciaMaxima)
        {
            DevolverAoPool();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!emUso)
            return;

        Coins moeda = other.GetComponent<Coins>();

        if (moeda == null)
            moeda = other.GetComponentInParent<Coins>();

        if (moeda != null)
        {
            moeda.ReceberDano();
        }

        DevolverAoPool();
    }

    private void DevolverAoPool()
    {
        if (!emUso)
            return;

        emUso = false;

        bulletPool.DevolverBala(this);
    }
}