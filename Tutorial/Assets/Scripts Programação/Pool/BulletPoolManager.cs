
using UnityEngine;
using UnityEngine.Pool;

public class BulletPoolManager : MonoBehaviour
{
    public static BulletPoolManager Instance;

    [Header("Configurações")]
    [SerializeField] private Bullet bulletPrefab;
    [SerializeField] private Transform bulletContainer;

    [SerializeField] private int capacidadeInicial = 10;
    [SerializeField] private int capacidadeMaxima = 30;

    private ObjectPool<Bullet> pool;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        pool = new ObjectPool<Bullet>(
            CriarBala,
            AoPegarBala,
            AoDevolverBala,
            AoDestruirBala,
            true,
            capacidadeInicial,
            capacidadeMaxima
        );
    }

    private Bullet CriarBala()
    {
        Bullet bala = Instantiate(bulletPrefab, bulletContainer);

        bala.ConfigurarPool(this);
        bala.gameObject.SetActive(false);

        return bala;
    }

    private void AoPegarBala(Bullet bala)
    {
        bala.gameObject.SetActive(true);
    }

    private void AoDevolverBala(Bullet bala)
    {
        bala.gameObject.SetActive(false);
    }

    private void AoDestruirBala(Bullet bala)
    {
        Destroy(bala.gameObject);
    }

    public Bullet PegarBala()
    {
        return pool.Get();
    }

    public void DevolverBala(Bullet bala)
    {
        pool.Release(bala);
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}

