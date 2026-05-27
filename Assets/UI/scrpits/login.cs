using System.Text;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class login : MonoBehaviour
{
    public TMP_InputField usernameInput;
    public TMP_InputField passwordInput;
    public TMP_Text MassageText;

    public void OnLoginButtonClick()
    {
        string username = usernameInput.text.Trim();
        string password = passwordInput.text;

        StringBuilder messageBuilder = new StringBuilder();

        // 检测用户名
        if (string.IsNullOrEmpty(username))
        {
            messageBuilder.AppendLine("用户名不能为空！");
        }
        else
        {
            if (username.Length < 3 || username.Length > 9)
            {
                messageBuilder.AppendLine("用户名必须为 3-9 位！");
            }

            if (!Regex.IsMatch(username, @"^[A-Za-z0-9_]+$"))
            {
                messageBuilder.AppendLine("用户名只能包含字母、数字和下划线！");
            }
        }

        // 检测密码
        if (string.IsNullOrEmpty(password))
        {
            messageBuilder.AppendLine("密码不能为空！");
        }
        else
        {
            if (password.Length <= 6)
            {
                messageBuilder.AppendLine("密码长度必须大于 6 位！");
            }

            if (!Regex.IsMatch(password, @"[A-Za-z]"))
            {
                messageBuilder.AppendLine("密码必须包含至少一个字母！");
            }

            if (!Regex.IsMatch(password, @"\d"))
            {
                messageBuilder.AppendLine("密码必须包含至少一个数字！");
            }
        }

        // 如果有错误，统一显示
        if (messageBuilder.Length > 0)
        {
            ShowMessage(messageBuilder.ToString());
            return;
        }

        // 全部检测通过
        ShowMessage("登录成功，正在进入游戏...");
        GameData.Username = username;

        SceneManager.LoadScene("GameScene");
    }

    private void ShowMessage(string message)
    {
        Debug.Log(message);

        if (MassageText != null)
        {
            MassageText.text = message;
        }
    }
}