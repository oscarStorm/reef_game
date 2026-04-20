using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerAfterWin : MonoBehaviour
{
    [SerializeField] private GameObject restartButton;

    public void RestartGame()
    {
        SceneManager.LoadScene("SampleScene");
    }
}