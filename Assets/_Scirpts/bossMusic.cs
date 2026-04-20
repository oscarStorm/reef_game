using System.Net.Mail;
using UnityEngine;

public class BossMusicTrigger : MonoBehaviour
{
    [SerializeField] private AudioSource bossMusic;
    [SerializeField] private AudioSource normalMusic;

    private bool triggered = false;

    private void OnTriggerEnter2D(Collider2D other)
    {

        if (other.CompareTag("Squid"))
        {
            if (normalMusic != null)
                normalMusic.Stop();

            bossMusic.Play();
            triggered = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Squid"))
        {
            if (bossMusic != null)
            {
                bossMusic.Stop();
                normalMusic.Play();
                triggered = false;
            }

        }
    }
}