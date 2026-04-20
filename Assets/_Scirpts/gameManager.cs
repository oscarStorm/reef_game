using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    [SerializeField] private GameObject restartButton;
    [SerializeField] private GameObject deathText;

    public void ShowRestart()
    {
        restartButton.SetActive(true);
        deathText.SetActive(true);
    }

    public void RestartGame()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}