using UnityEngine;
using System.Collections;
using NUnit.Framework;

public class PlayerCamouflage : MonoBehaviour
{
    public bool IsHiddenInPlant { get; private set; }
    [SerializeField] private bool hasCamouflage = false;
    private SpriteRenderer spriteRenderer;
    [SerializeField] private KeyCode camouflageKey = KeyCode.C;
    [SerializeField] private float camouflageDuration = 10f;
    [SerializeField] private float camouflageCooldown = 10f;

    public bool IsCamouflaged { get; private set; }

    private bool canUseCamouflage = true;

    private void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
    }

    public void unlockedComouflage()
    {
        hasCamouflage = true;
        Debug.Log("comouflage unlocked");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("StealthZone"))
        {
            IsHiddenInPlant = true;
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("StealthZone"))
        {
            IsHiddenInPlant = false;
        }
    }



    private void Update()
    {
        if (Input.GetKeyDown(camouflageKey) && canUseCamouflage && hasCamouflage)
        {
            StartCoroutine(CamouflageRoutine());
        }
    }

    private IEnumerator CamouflageRoutine()
    {
        canUseCamouflage = false;
        IsCamouflaged = true;
        //turns transparent
        Color color = spriteRenderer.color;
        color.a = 0.3f;
        spriteRenderer.color = color;

        Debug.Log("Camouflage ON");

        yield return new WaitForSeconds(camouflageDuration);

        IsCamouflaged = false;
        Debug.Log("Camouflage OFF");

        //turns non transparent
        color.a = 1f;
        spriteRenderer.color = color;

        yield return new WaitForSeconds(camouflageCooldown);

        canUseCamouflage = true;
    }
}