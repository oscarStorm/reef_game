using UnityEngine;
using UnityEngine.SceneManagement;



public class PlayerHealth : MonoBehaviour
{
    private GameObject whaleObj;
    [SerializeField] private GameManager gameManager;
    public int maxHealth = 5;
    public int currentHealth;

    public HealthBar healthBar;

    private void Start()
    {

        currentHealth = maxHealth;
        healthBar.SetMaxHealth(maxHealth);
    }

    public void TakeDamage(int damage)
    {
        currentHealth -= damage;
        Debug.Log("Squid took damage. Health: " + currentHealth);

        healthBar.SetHealth(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("Squid died");
        gameManager.ShowRestart();
        gameObject.SetActive(false); // hides squid
    }
}