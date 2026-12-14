using UnityEngine;
using UnityEngine.InputSystem;

public class PauseManager : MonoBehaviour
{
    public static PauseManager Instance;

    [SerializeField] private GameObject menuPause;

    private bool jogoPausado;

    public bool JogoPausado => jogoPausado;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        menuPause.SetActive(false);

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void OnPause(InputValue value)
    {
        if (!value.isPressed)
            return;

        AlternarPausa();
    }

    private void AlternarPausa()
    {
        jogoPausado = !jogoPausado;

        menuPause.SetActive(jogoPausado);

        Time.timeScale = jogoPausado ? 0f : 1f;

        if (jogoPausado)
        {
            // Liberar o mouse para interagir com o menu.
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else
        {
            // Travar o mouse novamente durante o gameplay.
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        Debug.Log(jogoPausado ? "Jogo pausado!" : "Jogo retomado!");
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
            Time.timeScale = 1f;

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }
}