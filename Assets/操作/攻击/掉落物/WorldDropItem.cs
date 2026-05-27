using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class WorldDropItem : MonoBehaviour
{
    [Header("物品数据")]
    public ItemData itemData;
    public int count = 1;

    [Header("背包")]
    public BagItemUI bagItemUI;

    [Header("提示 UI")]
    public TMP_Text pickupTipText;
    public MessageTipUI messageTipUI;

    [Header("拾取按键")]
    public Key pickupKey = Key.F;

    [Header("旋转设置")]
    public Transform rotateTarget;
    public float rotateSpeed = 90f;

    [Header("落地设置")]
    public Rigidbody rb;
    public float groundCheckDelay = 0.3f;

    private bool playerInRange = false;
    private bool canStickToGround = false;
    private bool landed = false;

    private void Start()
    {
        if (rb == null)
        {
            rb = GetComponent<Rigidbody>();
        }

        if (rotateTarget == null)
        {
            rotateTarget = transform;
        }

        if (bagItemUI == null)
        {
            bagItemUI = FindFirstObjectByType<BagItemUI>();
        }

        if (messageTipUI == null)
        {
            messageTipUI = FindFirstObjectByType<MessageTipUI>();
        }

        // 自动查找隐藏状态下的 Fpickup
        if (pickupTipText == null)
        {
            TMP_Text[] allTexts = FindObjectsByType<TMP_Text>(
                FindObjectsInactive.Include,
                FindObjectsSortMode.None
            );

            foreach (TMP_Text text in allTexts)
            {
                if (text.gameObject.name == "Fpickup")
                {
                    pickupTipText = text;
                    break;
                }
            }
        }

        if (pickupTipText != null)
        {
            pickupTipText.gameObject.SetActive(false);
        }
        else
        {
            Debug.LogWarning("没有找到 Fpickup，请确认场景中有名为 Fpickup 的 TMP_Text");
        }

        Invoke(nameof(EnableGroundStick), groundCheckDelay);
    }

    private void Update()
    {
        if (rotateTarget != null)
        {
            rotateTarget.Rotate(Vector3.up, rotateSpeed * Time.deltaTime, Space.World);
        }

        if (!playerInRange) return;

        if (Keyboard.current != null && Keyboard.current[pickupKey].wasPressedThisFrame)
        {
            PickUp();
        }
    }

    private void EnableGroundStick()
    {
        canStickToGround = true;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!canStickToGround) return;
        if (landed) return;

        landed = true;

        if (rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
            rb.isKinematic = true;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        playerInRange = true;

        if (pickupTipText != null)
        {
            pickupTipText.gameObject.SetActive(true);
            pickupTipText.text = "按 F 拾取 " + GetItemName();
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

    private void PickUp()
    {
        if (itemData == null)
        {
            Debug.LogError(gameObject.name + " 没有设置 ItemData！");
            return;
        }

        if (bagItemUI == null)
        {
            Debug.LogError("没有找到 BagItemUI，无法拾取！");
            return;
        }

        bool success = bagItemUI.AddItem(itemData, count);

        if (!success)
        {
            if (messageTipUI != null)
            {
                messageTipUI.ShowMessage("背包空间不足，无法拾取 " + GetItemName());
            }

            return;
        }

        if (pickupTipText != null)
        {
            pickupTipText.gameObject.SetActive(false);
        }

        if (messageTipUI != null)
        {
            messageTipUI.ShowMessage("获取 " + GetItemName() + " x" + count);
        }

        Destroy(gameObject);
    }

    private string GetItemName()
    {
        if (itemData != null && !string.IsNullOrEmpty(itemData.itemName))
        {
            return itemData.itemName;
        }

        return "物品";
    }
}