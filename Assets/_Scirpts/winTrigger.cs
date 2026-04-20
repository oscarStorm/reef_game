using UnityEngine;
using UnityEngine.SceneManagement;

public class WinTrigger : MonoBehaviour
{
    [SerializeField] private string winSceneName = "winScene";

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Squid"))
        {
            SceneManager.LoadScene(winSceneName);
        }
    }
}