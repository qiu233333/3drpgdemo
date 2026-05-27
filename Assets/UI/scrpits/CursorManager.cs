using UnityEngine;
using System.Collections.Generic;

public class CursorManager : MonoBehaviour
{
    public static CursorManager Instance;

    private HashSet<string> showCursorRequests = new HashSet<string>();

    public bool IsUICursorMode
    {
        get
        {
            return showCursorRequests.Count > 0;
        }
    }

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        SetGameCursor();
    }

    public void ShowCursor(string source)
    {
        if (!showCursorRequests.Contains(source))
        {
            showCursorRequests.Add(source);
        }

        ApplyCursorState();
    }

    public void HideCursor(string source)
    {
        if (showCursorRequests.Contains(source))
        {
            showCursorRequests.Remove(source);
        }

        ApplyCursorState();
    }

    public void ForceGameCursor()
    {
        showCursorRequests.Clear();
        ApplyCursorState();
    }

    private void ApplyCursorState()
    {
        if (showCursorRequests.Count > 0)
        {
            SetUICursor();
        }
        else
        {
            SetGameCursor();
        }
    }

    private void SetGameCursor()
    {
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void SetUICursor()
    {
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }
}