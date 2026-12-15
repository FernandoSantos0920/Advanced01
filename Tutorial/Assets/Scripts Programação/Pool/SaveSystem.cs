
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveSystem : MonoBehaviour
{
    public static SaveSystem Instance;

    private string dataPath;

    private List<SaveData> saveDatas = new List<SaveData>();

    private const int TotalSlots = 2;
    private const int PrimeiraFase = 5;

    
    public int slotCarregamento = 0;
    public int SlotCarregamento => slotCarregamento;
    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        dataPath = Path.Combine(Application.persistentDataPath, "save");

        for (int i = 0; i < TotalSlots; i++)
        {
            saveDatas.Add(new SaveData());
        }

        for (int i = 0; i < TotalSlots; i++)
        {
            LoadDataInFile(i);
        }

        Debug.Log("SaveSystem inicializado!");
    }

    public void NovoJogo()
    {
        ClearSlot(0);

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        GameManager.Instance.CarregarFase(PrimeiraFase);

        Debug.Log("Novo jogo iniciado!");
    }

    public bool SalvarJogo(int slot = 1)
    {
        if (!ValidarSlot(slot))
            return false;

        PlayerCoins playerCoins = FindFirstObjectByType<PlayerCoins>();

        if (playerCoins == null || CoinManager.Instance == null)
        {
            Debug.LogError(
                "Não foi possível encontrar os dados do jogador ou das moedas!"
            );
            return false;
        }

        SaveData dados = new SaveData();

        // Fase atual
        dados.currentLevel = SceneManager.GetActiveScene().buildIndex;

        // Progresso atual
        dados.coinsAtCurrentLevel = playerCoins.Coins;

        Vector3 posicaoJogador = playerCoins.transform.position;

        dados.hasPlayerPosition = true;

        dados.playerX = posicaoJogador.x;
        dados.playerY = posicaoJogador.y;
        dados.playerZ = posicaoJogador.z;

        // Moedas coletadas na fase
        dados.collectedCoins =
            CoinManager.Instance.ObterMoedasColetadas();

        // Dados do checkpoint
        CheckpointManager checkpoint = CheckpointManager.Instance;

        if (checkpoint != null && checkpoint.CheckpointAtivado)
        {
            dados.hasCheckpoint = true;
            
            dados.checkpointLevel = SceneManager.GetActiveScene().buildIndex;

            Vector3 posicaoCheckpoint = checkpoint.PosicaoCheckpoint;

            dados.checkpointX = posicaoCheckpoint.x;
            dados.checkpointY = posicaoCheckpoint.y;
            dados.checkpointZ = posicaoCheckpoint.z;

            dados.coinsAtCheckpoint = checkpoint.MoedasNoCheckpoint;

            dados.checkpointCollectedCoins =
                checkpoint.ObterMoedasDoCheckpoint();
        }

        // Salvar no slot escolhido
        SetSaveData(dados, slot);
        SaveDataInFile(slot);

      /*  // Replicar o salvamento manual para o autosave
        if (slot == 1)
        {
            SaveData copia = JsonUtility.FromJson<SaveData>(
                JsonUtility.ToJson(dados)
            );

            SetSaveData(copia, 0);
            SaveDataInFile(0);
        }
    */
        Debug.Log($"Progresso salvo manualmente no slot {slot}!");

        return true;
    }

    public void SalvarTransicaoDeFase(int proximaFase)
    {
        SaveData dadosAnteriores = GetSaveData(0);

        SaveData dados = new SaveData();

        dados.currentLevel = proximaFase;
        dados.coinsAtCurrentLevel = 0;
        dados.hasPlayerPosition = false;

        dados.collectedCoins = new List<string>();

        // Preserva o último checkpoint
        if (dadosAnteriores != null && dadosAnteriores.hasCheckpoint)
        {
            dados.hasCheckpoint = true;

            dados.checkpointLevel = dadosAnteriores.checkpointLevel;

            dados.checkpointX = dadosAnteriores.checkpointX;
            dados.checkpointY = dadosAnteriores.checkpointY;
            dados.checkpointZ = dadosAnteriores.checkpointZ;

            dados.coinsAtCheckpoint = dadosAnteriores.coinsAtCheckpoint;

            dados.checkpointCollectedCoins =
                dadosAnteriores.checkpointCollectedCoins != null
                    ? new List<string>(dadosAnteriores.checkpointCollectedCoins)
                    : new List<string>();
        }

        SetSaveData(dados, 0);
        SaveDataInFile(0);

        Debug.Log($"Autosave da próxima fase: {proximaFase}");
    }

    public bool CarregarCheckpoint()
    {
        if (!LoadDataInFile(0))
            return false;

        SaveData dados = GetSaveData(0);

        if (dados == null || !dados.hasCheckpoint)
        {
            Debug.LogWarning("Nenhum checkpoint encontrado!");
            return false;
        }

        if (dados.checkpointLevel < PrimeiraFase ||
            dados.checkpointLevel >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Fase do checkpoint inválida!");
            return false;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return false;
        }

        slotCarregamento = 0;
        GameManager.Instance.CarregarFase(dados.checkpointLevel);

        Debug.Log($"Carregando checkpoint da fase {dados.checkpointLevel}");

        return true;
    }
    
    
    
    public bool CarregarJogo(int slot = 0)
    {
        if (!LoadDataInFile(slot))
        {
            Debug.LogWarning($"Não foi possível carregar o slot {slot}!");
            return false;
        }

        SaveData dados = GetSaveData(slot);

        if (dados == null)
            return false;

        if (dados.currentLevel < 0 ||
            dados.currentLevel >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("A fase registrada no salvamento é inválida!");
            return false;
        }

        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return false;
        }


        slotCarregamento = slot;
        GameManager.Instance.CarregarFase(dados.currentLevel);
        
        /* if (slot == 1)
        {
            SaveData copia = JsonUtility.FromJson<SaveData>(
                JsonUtility.ToJson(dados)
            );

            SetSaveData(copia, 0);
            SaveDataInFile(0);
        }
  */
        GameManager.Instance.CarregarFase(dados.currentLevel);

        Debug.Log($"Carregando fase {dados.currentLevel} do slot {slot}!");

        return true;
    }

    public void SetSaveData(SaveData data, int slot = 0)
    {
        if (!ValidarSlot(slot))
            return;

        saveDatas[slot] = data;
    }

    public SaveData GetSaveData(int slot = 0)
    {
        if (!ValidarSlot(slot))
            return null;

        return saveDatas[slot];
    }

    public void SaveDataInFile(int slot = 0)
    {
        if (!ValidarSlot(slot))
            return;

        try
        {
            string json = JsonUtility.ToJson(saveDatas[slot]);

            string encrypted = Encryptor.Encrypt(json);

            File.WriteAllText(
                dataPath + slot,
                encrypted
            );

            Debug.Log($"Slot {slot} salvo com sucesso!");
        }
        catch (Exception e)
        {
            Debug.LogError($"Erro ao salvar slot {slot}: {e.Message}");
        }
    }

    public bool LoadDataInFile(int slot = 0)
    {
        if (!ValidarSlot(slot))
            return false;

        string file = dataPath + slot;

        if (!File.Exists(file))
            return false;

        try
        {
            string encrypted = File.ReadAllText(file);

            string json = Encryptor.Decrypt(encrypted);

            SaveData loadedData = JsonUtility.FromJson<SaveData>(json);

            if (loadedData == null)
                throw new Exception("Dados de salvamento inválidos.");

            saveDatas[slot] = loadedData;

            Debug.Log($"Slot {slot} carregado com sucesso!");

            return true;
        }
        catch (Exception e)
        {
            Debug.LogError(
                $"Não foi possível carregar o slot {slot}: {e.Message}"
            );

            saveDatas[slot] = new SaveData();

            return false;
        }
    }

    public bool SaveExists(int slot = 0)
    {
        if (!ValidarSlot(slot))
            return false;

        return File.Exists(dataPath + slot);
    }

    public void ClearSlot(int slot)
    {
        if (!ValidarSlot(slot))
            return;

        saveDatas[slot] = new SaveData();

        string file = dataPath + slot;

        if (File.Exists(file))
        {
            File.Delete(file);
        }

        Debug.Log($"Slot {slot} limpo!");
    }

    private bool ValidarSlot(int slot)
    {
        if (slot < 0 || slot >= TotalSlots)
        {
            Debug.LogError($"Slot inválido: {slot}");
            return false;
        }

        return true;
    }

    private static class Encryptor
    {
        private static readonly byte[] Key =
            SHA256.Create().ComputeHash(
                Encoding.UTF8.GetBytes("MinhaChaveAES256Projeto")
            );

        private static readonly byte[] HmacKey =
            SHA256.Create().ComputeHash(
                Encoding.UTF8.GetBytes("MinhaChaveHMACProjeto")
            );

        public static string Encrypt(string data)
        {
            byte[] iv = new byte[16];

            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(iv);
            }

            byte[] encrypted;

            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                {
                    byte[] bytes = Encoding.UTF8.GetBytes(data);

                    encrypted = encryptor.TransformFinalBlock(
                        bytes, 0, bytes.Length
                    );
                }
            }

            byte[] content = new byte[iv.Length + encrypted.Length];

            Buffer.BlockCopy(iv, 0, content, 0, iv.Length);

            Buffer.BlockCopy(
                encrypted, 0, content, iv.Length, encrypted.Length
            );

            byte[] hmac;

            using (HMACSHA256 algorithm = new HMACSHA256(HmacKey))
            {
                hmac = algorithm.ComputeHash(content);
            }

            byte[] finalData = new byte[content.Length + hmac.Length];

            Buffer.BlockCopy(content, 0, finalData, 0, content.Length);

            Buffer.BlockCopy(
                hmac, 0, finalData, content.Length, hmac.Length
            );

            return Convert.ToBase64String(finalData);
        }

        public static string Decrypt(string encryptedData)
        {
            byte[] finalData = Convert.FromBase64String(encryptedData);

            if (finalData.Length < 64)
                throw new CryptographicException("Arquivo inválido.");

            int contentLength = finalData.Length - 32;

            byte[] content = new byte[contentLength];
            byte[] receivedHmac = new byte[32];

            Buffer.BlockCopy(finalData, 0, content, 0, contentLength);

            Buffer.BlockCopy(
                finalData, contentLength, receivedHmac, 0, 32
            );

            byte[] expectedHmac;

            using (HMACSHA256 algorithm = new HMACSHA256(HmacKey))
            {
                expectedHmac = algorithm.ComputeHash(content);
            }

            if (!CryptographicOperations.FixedTimeEquals(
                receivedHmac, expectedHmac))
            {
                throw new CryptographicException(
                    "Integridade do arquivo comprometida."
                );
            }

            byte[] iv = new byte[16];
            byte[] ciphertext = new byte[contentLength - 16];

            Buffer.BlockCopy(content, 0, iv, 0, 16);

            Buffer.BlockCopy(
                content, 16, ciphertext, 0, ciphertext.Length
            );

            using (Aes aes = Aes.Create())
            {
                aes.Key = Key;
                aes.IV = iv;
                aes.Mode = CipherMode.CBC;
                aes.Padding = PaddingMode.PKCS7;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    byte[] decrypted = decryptor.TransformFinalBlock(
                        ciphertext, 0, ciphertext.Length
                    );

                    return Encoding.UTF8.GetString(decrypted);
                }
            }
        }
    }
}