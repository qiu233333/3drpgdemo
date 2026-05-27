using UnityEngine;

public class CameraInputBlocker : MonoBehaviour
{
    [Header("UI打开时禁用这些组件")]
    public Behaviour[] disableWhenUIOpen;

    private void Update()
    {
        bool uiOpen = CursorManager.Instance != null && CursorManager.Instance.IsUICursorMode;

        for (int i = 0; i < disableWhenUIOpen.Length; i++)
        {
            if (disableWhenUIOpen[i] != null)
            {
                disableWhenUIOpen[i].enabled = !uiOpen;
            }
        }
    }
}