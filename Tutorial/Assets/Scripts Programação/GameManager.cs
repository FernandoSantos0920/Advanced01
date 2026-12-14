
using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private PlayerInput playerInput;
    private State changeState;

    public enum State
    {
        Iniciando,
        MenuPrincipal,
        Gameplay
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            changeState = State.Iniciando;
            Debug.Log(changeState);
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    private void Start()
    {
        StartCoroutine(IniciarDepoisDoBoot());
    }

    private IEnumerator IniciarDepoisDoBoot()
    {
        for (int i = 0; i < 5; i++)
            yield return null;

        SceneManager.LoadScene(1);
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode == LoadSceneMode.Additive)
            return;

        playerInput = FindFirstObjectByType<PlayerInput>();

        if (scene.name == "Menu")
        {
            ChangeState(State.MenuPrincipal);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (scene.name != "Boot")
        {
            ChangeState(State.Gameplay);
        }
    }

    public void ChangeState(State newState)
    {
        if (changeState == newState)
            return;

        changeState = newState;

        switch (changeState)
        {
            case State.Iniciando:
                DesativarInput();
                break;

            case State.MenuPrincipal:
                Debug.Log(changeState);
                DesativarInput();
                break;

            case State.Gameplay:
                Debug.Log(changeState);
                AtivarInput();
                break;
        }
    }

    public void TrocaDeCena(string nomeCena, string nomeCena2)
    {
        SceneManager.LoadScene(nomeCena);

        if (!string.IsNullOrEmpty(nomeCena2))
        {
            SceneManager.LoadScene(
                nomeCena2,
                LoadSceneMode.Additive
            );
        }
    }

    public void CarregarFase(int indice)
    {
        if (indice < 5 || indice >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.LogError("Índice de fase inválido!");
            return;
        }

        StartCoroutine(CarregarFaseComGUI(indice));
    }

    private IEnumerator CarregarFaseComGUI(int indice)
    {
        SceneManager.LoadScene(indice);

        yield return null;

        if (!SceneManager.GetSceneByName("GUI").isLoaded)
        {
            SceneManager.LoadScene(
                "GUI",
                LoadSceneMode.Additive
            );
        }
    }

    public void RecarregarFase()
    {
        int faseAtual = SceneManager.GetActiveScene().buildIndex;
        CarregarFase(faseAtual);
    }

    public void CarregarProximaFase()
    {
        int proximaFase =
            SceneManager.GetActiveScene().buildIndex + 1;

        if (proximaFase >= SceneManager.sceneCountInBuildSettings)
        {
            Debug.Log("Não existem mais fases!");
            return;
        }

        if (SaveSystem.Instance != null)
        {
            SaveSystem.Instance.SalvarTransicaoDeFase(proximaFase);
        }

        CarregarFase(proximaFase);
    }

    public void CarregarMenu()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("Menu");
    }

    public void DesativarInput()
    {
        if (playerInput != null)
            playerInput.DeactivateInput();
    }

    public void AtivarInput()
    {
        if (playerInput != null)
            playerInput.ActivateInput();
    }
}
