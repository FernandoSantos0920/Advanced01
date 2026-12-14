using UnityEngine;

public class UI : MonoBehaviour
{
    public void Play()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        SaveSystem.Instance.NovoJogo();
    }

    public void Load()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        SaveSystem.Instance.CarregarJogo(1);
    }

    public void Continue()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        SaveSystem.Instance.CarregarJogo(0);
    }

    public void Save()
    {
        if (SaveSystem.Instance == null)
        {
            Debug.LogError("SaveSystem não encontrado!");
            return;
        }

        SaveSystem.Instance.SalvarJogo(1);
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