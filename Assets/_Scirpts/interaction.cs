using UnityEngine;

public class NPCInteraction : MonoBehaviour
{
    [SerializeField] private Vector3 dialogueOffset = new Vector3(0, 1.5f, 0);
    [SerializeField] private GameObject interactText;
    [SerializeField] private GameObject dialoguePanel;
    private bool playerInRange = false;
    private PlayerCamouflage playerCamouflage;

    private void Update()
    {
        if (playerInRange && Input.GetKeyDown(KeyCode.E))
        {
            Interact();
            interactText.SetActive(false);
        }

        if (dialoguePanel != null && dialoguePanel.activeSelf)
        {
            float moveX = Input.GetAxisRaw("Horizontal");
            float moveY = Input.GetAxisRaw("Vertical");

            if (moveX != 0 || moveY != 0)
            {
                if (dialoguePanel != null)
                    dialoguePanel.SetActive(false);

                if (playerInRange && interactText != null)
                    interactText.SetActive(true);
            }
        }
    }

    private void Interact()
    {
        Vector3 screenPos = Camera.main.WorldToScreenPoint(transform.position + dialogueOffset);
        dialoguePanel.transform.position = screenPos;

        dialoguePanel.SetActive(true);
        interactText.SetActive(false);

        if (playerCamouflage != null)
        {
            playerCamouflage.unlockedComouflage();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Squid"))
        {
            playerInRange = true;
            interactText.SetActive(true);
            playerCamouflage = other.GetComponent<PlayerCamouflage>();
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Squid"))
        {
            if (interactText != null)
                interactText.SetActive(false);

            if (dialoguePanel != null)
                dialoguePanel.SetActive(false);

            playerInRange = false;
        }
    }
}
