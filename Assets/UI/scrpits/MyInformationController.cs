using UnityEngine;
using UnityEngine.InputSystem;

public class MyInformationController : MonoBehaviour
{
    public GameObject MyInformation;

    private bool isOpen = false;

    private void Start()
    {
        if (MyInformation == null)
        {
            MyInformation = GameObject.Find("MyInformation");
        }

        if (MyInformation != null)
        {
            MyInformation.SetActive(false);
        }
        else
        {
            Debug.LogError("没有找到名为 MyInformation 的个人页物体！");
        }
    }

    private void Update()
    {
        // 按 I 打开/关闭个人页
        if (Keyboard.current != null && Keyboard.current.iKey.wasPressedThisFrame)
        {
            ToggleMyInformation();
        }
    }

    public void ToggleMyInformation()
    {
        if (MyInformation == null) return;

        isOpen = !isOpen;
        MyInformation.SetActive(isOpen);

        if (CursorManager.Instance != null)
        {
            if (isOpen)
            {
                CursorManager.Instance.ShowCursor("MyInformation");
            }
            else
            {
                CursorManager.Instance.HideCursor("MyInformation");
            }
        }
    }

    public void CloseMyInformation()
    {
        if (MyInformation == null) return;

        isOpen = false;
        MyInformation.SetActive(false);

        if (CursorManager.Instance != null)
        {
            CursorManager.Instance.HideCursor("MyInformation");
        }
    }
}