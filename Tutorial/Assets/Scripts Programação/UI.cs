
using UnityEngine;

public class UI : MonoBehaviour
{
    [SerializeField] private GameObject panelNewGame;
    [SerializeField] private GameObject textnoProgress;
    [SerializeField] private GameObject buttonContinue;


    private void Start()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        buttonContinue.SetActive(SaveSystem.Instance.SaveExists(0));
    }
    
    public void Play()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        if (SaveSystem.Instance.SaveExists(0))
        {
            panelNewGame.SetActive(true);
            return;
        }

        IniciarNovoJogo();
    }

    // Load Game: carrega o salvamento manual (slot 1).
    public void Load()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        if (!SaveSystem.Instance.SaveExists(1))
        {
            textnoProgress.SetActive(true);
            return;
        }

        SaveSystem.Instance.CarregarJogo(1);
    }

    // Continue Game: carrega o autosave (slot 0).
    public void Continue()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        if (!SaveSystem.Instance.SaveExists(0))
        {
            textnoProgress.SetActive(true);
            return;
        }

        SaveSystem.Instance.CarregarJogo(0);
    }

    public void ConfirmarNovoJogo()
    {
        panelNewGame.SetActive(false);
        IniciarNovoJogo();
    }

    public void CancelarNovoJogo()
    {
        panelNewGame.SetActive(false);
    }

    private void IniciarNovoJogo()
    {
        SaveSystem.Instance.NovoJogo();
    }

    // Save Game: salva no slot 1 e replica no slot 0.
    public void Save()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        SaveSystem.Instance.SalvarJogo(1);
    }

    // Load Game do menu de pausa.
    public void LoadPause()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        if (!SaveSystem.Instance.SaveExists(1))
        {
            textnoProgress.SetActive(true);
            return;
        }

        SaveSystem.Instance.CarregarJogo(1);
    }

    public void BackToMenu()
    {
        if (GameManager.Instance == null)
        {
            Debug.LogError("GameManager não encontrado!");
            return;
        }

        Time.timeScale = 1f;

        GameManager.Instance.CarregarMenu();
    }

    public void Quit()
    {
        Application.Quit();
    }
}
