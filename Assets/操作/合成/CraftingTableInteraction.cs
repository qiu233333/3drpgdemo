using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class CraftingTableInteraction : MonoBehaviour
{
    [Header("合成 UI")]
    public CraftingUI craftingUI;

    [Header("提示文字")]
    public TMP_Text interactTipText;

    [Header("按键")]
    public Key interactKey = Key.F;

    private bool playerInRange = false;
    private bool craftingOpen = false;

    private void Start()
    {
        if (interactTipText != null)
        {
            interactTipText.gameObject.SetActive(false);
        }

        if (craftingUI == null)
        {
            craftingUI = FindFirstObjectByType<CraftingUI>();
        }
    }

    private void Update()
    {
        if (!playerInRange) return;

        if (Keyboard.current != null && Keyboard.current[interactKey].wasPressedThisFrame)
        {
            ToggleCrafting();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;

        if (interactTipText != null && !craftingOpen)
        {
            interactTipText.gameObject.SetActive(true);
            interactTipText.text = "按 F 打开合成台";
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;

        if (interactTipText != null)
        {
            interactTipText.gameObject.SetActive(false);
        }

        CloseCrafting();
    }

    private void ToggleCrafting()
    {
        if (craftingOpen)
        {
            CloseCrafting();
        }
        else
        {
            OpenCrafting();
        }
    }

    private void OpenCrafting()
    {
        craftingOpen = true;

        if (interactTipText != null)
        {
            interactTipText.gameObject.SetActive(false);
        }

        if (craftingUI != null)
        {
            craftingUI.OpenCrafting();
        }
    }

    public void CloseCrafting()
    {
        craftingOpen = false;

        if (craftingUI != null)
        {
            craftingUI.CloseCrafting();
        }

        if (playerInRange && interactTipText != null)
        {
            interactTipText.gameObject.SetActive(true);
            interactTipText.text = "按 F 打开合成台";
        }
    }
}