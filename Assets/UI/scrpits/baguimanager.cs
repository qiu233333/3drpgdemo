using UnityEngine;
using UnityEngine.InputSystem;

public class BagController : MonoBehaviour
{
    public GameObject bag;

    private bool isBagOpen = false;

    private void Start()
    {
        if (bag == null)
        {
            bag = GameObject.Find("bag");
        }

        if (bag != null)
        {
            bag.SetActive(false);
        }
        else
        {
            Debug.LogError("没有找到名为 bag 的背包物体！");
        }
    }

    private void Update()
    {
        if (Keyboard.current != null && Keyboard.current.bKey.wasPressedThisFrame)
        {
            ToggleBag();
        }
    }

    public void ToggleBag()
    {
        if (bag == null) return;

        isBagOpen = !isBagOpen;
        bag.SetActive(isBagOpen);

        if (CursorManager.Instance != null)
        {
            if (isBagOpen)
            {
                CursorManager.Instance.ShowCursor("Bag");
            }
            else
            {
                CursorManager.Instance.HideCursor("Bag");
            }
        }
    }

    public void CloseBag()
    {
        if (bag == null) return;

        isBagOpen = false;
        bag.SetActive(false);

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.HideCursor("Bag");
        }
    }
}