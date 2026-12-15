
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CheckpointManager : MonoBehaviour
{
    public static CheckpointManager Instance;

    private bool checkpointAtivado;
    private Vector3 posicaoCheckpoint;
    private int moedasNoCheckpoint;
    private List<string> moedasColetadasNoCheckpoint = new List<string>();

    public bool CheckpointAtivado => checkpointAtivado;
    public Vector3 PosicaoCheckpoint => posicaoCheckpoint;
    public int MoedasNoCheckpoint => moedasNoCheckpoint;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

   private IEnumerator Start()
{
    yield return null;

    if (SaveSystem.Instance == null)
        yield break;


    int slot = SaveSystem.Instance.SlotCarregamento;
   
    SaveData dados = SaveSystem.Instance.GetSaveData(slot);

    if (dados == null)
        yield break;

    int faseAtual = SceneManager.GetActiveScene().buildIndex;

    bool carregandoCheckpoint = slot == 0 && dados.hasCheckpoint && dados.checkpointLevel == faseAtual;
       

    if (!carregandoCheckpoint && dados.currentLevel != faseAtual)
        yield break;

    if (dados.hasCheckpoint)
    {
        checkpointAtivado = true;

        posicaoCheckpoint = new Vector3(
            dados.checkpointX,
            dados.checkpointY,
            dados.checkpointZ
        );

        moedasNoCheckpoint = dados.coinsAtCheckpoint;

        moedasColetadasNoCheckpoint =
            dados.checkpointCollectedCoins != null
            ? new List<string>(dados.checkpointCollectedCoins)
            : new List<string>();
    }

    PlayerCoins playerCoins = FindFirstObjectByType<PlayerCoins>();

    if (playerCoins == null)
        yield break;

    int moedasRestauradas;
    List<string> moedasRestauradasIDs;
    Vector3 posicaoRestaurada = Vector3.zero;
    bool restaurarPosicao = false;

    if (carregandoCheckpoint)
    {
        moedasRestauradas = dados.coinsAtCheckpoint;

        moedasRestauradasIDs =
            dados.checkpointCollectedCoins ?? new List<string>();

        posicaoRestaurada = posicaoCheckpoint;
        restaurarPosicao = true;
    }
    else
    {
        moedasRestauradas = dados.coinsAtCurrentLevel;

        moedasRestauradasIDs =
            dados.collectedCoins ?? new List<string>();

        if (dados.hasPlayerPosition)
        {
            posicaoRestaurada = new Vector3(
                dados.playerX,
                dados.playerY,
                dados.playerZ
            );

            restaurarPosicao = true;
        }
    }

    playerCoins.DefinirMoedas(moedasRestauradas);

    if (CoinManager.Instance != null)
    {
        CoinManager.Instance.RestaurarMoedas(
            moedasRestauradasIDs
        );
    }

    if (restaurarPosicao)
    {
        CharacterController controller =
            playerCoins.GetComponent<CharacterController>();

        if (controller != null)
            controller.enabled = false;

        playerCoins.transform.position = posicaoRestaurada;

        if (controller != null)
            controller.enabled = true;
    }

    Debug.Log("Progresso restaurado!");
    Debug.Log($"Moedas restauradas: {moedasRestauradas}");
    Debug.Log($"Posição restaurada: {posicaoRestaurada}");
}
    public void AtivarCheckpoint(Vector3 posicao)
    {
        checkpointAtivado = true;
        posicaoCheckpoint = posicao;

        PlayerCoins playerCoins = FindFirstObjectByType<PlayerCoins>();

        if (playerCoins == null || CoinManager.Instance == null)
        {
            Debug.LogError("Não foi possível registrar os dados do checkpoint!");
            return;
        }

        moedasNoCheckpoint = playerCoins.Coins;

        moedasColetadasNoCheckpoint =
            CoinManager.Instance.ObterMoedasColetadas();

        SalvarCheckpoint();

        Debug.Log("Checkpoint ativado!");
        Debug.Log($"Moedas registradas: {moedasNoCheckpoint}");
        Debug.Log($"Posição registrada: {posicaoCheckpoint}");
    }

    private void SalvarCheckpoint()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        SaveData dados = new SaveData();

        dados.currentLevel = SceneManager.GetActiveScene().buildIndex;

        dados.coinsAtCurrentLevel = moedasNoCheckpoint;

        dados.hasPlayerPosition = true;
        dados.checkpointLevel = SceneManager.GetActiveScene().buildIndex;
        
        dados.playerX = posicaoCheckpoint.x;
        dados.playerY = posicaoCheckpoint.y;
        dados.playerZ = posicaoCheckpoint.z;

        dados.hasCheckpoint = true;

        dados.checkpointX = posicaoCheckpoint.x;
        dados.checkpointY = posicaoCheckpoint.y;
        dados.checkpointZ = posicaoCheckpoint.z;

        dados.coinsAtCheckpoint = moedasNoCheckpoint;

        dados.collectedCoins =
            new List<string>(moedasColetadasNoCheckpoint);

        dados.checkpointCollectedCoins =
            new List<string>(moedasColetadasNoCheckpoint);

        SaveSystem.Instance.SetSaveData(dados, 0);
        SaveSystem.Instance.SaveDataInFile(0);

        Debug.Log("Checkpoint salvo automaticamente no slot 0!");
    }

    public List<string> ObterMoedasDoCheckpoint()
    {
        return new List<string>(moedasColetadasNoCheckpoint);
    }

    public void LimparCheckpoint()
    {
        checkpointAtivado = false;
        posicaoCheckpoint = Vector3.zero;
        moedasNoCheckpoint = 0;
        moedasColetadasNoCheckpoint.Clear();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}
