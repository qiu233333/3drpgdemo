using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PickupItem : MonoBehaviour
{
    [Header("物品信息")]
    public string itemName = "药水";
    public ItemData itemData;

    [Header("背包系统")]
    public BagItemUI bagItemUI;

    [Header("提示 UI")]
    public TMP_Text pickupTipText;
    public MessageTipUI messageTipUI;

    [Header("按键")]
    public Key pickupKey = Key.F;

    private bool playerInRange = false;

    private void Start()
    {
        if (pickupTipText != null)
        {
            pickupTipText.gameObject.SetActive(false);
        }

        if (bagItemUI == null)
        {
            bagItemUI = FindFirstObjectByType<BagItemUI>();
        }

        if (messageTipUI == null)
        {
            messageTipUI = FindFirstObjectByType<MessageTipUI>();
        }
    }

    private void Update()
    {
        if (!playerInRange) return;

        if (Keyboard.current != null && Keyboard.current[pickupKey].wasPressedThisFrame)
        {
            Pickup();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;

        if (pickupTipText != null)
        {
            pickupTipText.gameObject.SetActive(true);
            pickupTipText.text = "按 F 拾取 " + itemName;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = false;

        if (pickupTipText != null)
        {
            pickupTipText.gameObject.SetActive(false);
        }
    }

    private void Pickup()
    {
        if (bagItemUI == null)
        {
            Debug.LogError("没有找到 BagItemUI，无法添加到背包！");
            return;
        }

        if (itemData == null)
        {
            Debug.LogError("物品 " + itemName + " 没有设置 itemIcon！");
            return;
        }

        bool addSuccess = bagItemUI.AddItem(itemData);

        if (!addSuccess)
        {
            if (messageTipUI != null)
            {
                messageTipUI.ShowMessage("背包已满，无法拾取 " + itemName);
            }

            return;
        }

        if (pickupTipText != null)
        {
            pickupTipText.gameObject.SetActive(false);
        }

        if (messageTipUI != null)
        {
            messageTipUI.ShowMessage("获取 " + itemName);
        }

        Destroy(gameObject);
    }
}