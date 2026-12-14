using TMPro;
using UnityEngine;

public class UiGUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI coins;

    private void OnEnable()
    {
        PlayerOM.ChangeCoins += UpdateCoinsText;
    }

    private void OnDisable()
    {
        PlayerOM.ChangeCoins -= UpdateCoinsText;
    }

    private void UpdateCoinsText(int quantidade)
    {
        if (coins == null)
            return;

        coins.text = quantidade.ToString();
    }
}