using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHealthBar : MonoBehaviour
{
    [Header("数据来源")]
    public EnemyHealth enemyHealth;

    [Header("血条 UI")]
    public GameObject healthBarRoot;
    public Slider hpSlider;
    public TMP_Text hpText;

    [Header("显示设置")]
    public float showRange = 8f;
    public Vector3 headOffset = new Vector3(0, 2f, 0);
    public bool hideWhenFullHP = false;

    [Header("跟随目标")]
    public Transform player;
    public Camera targetCamera;

    private void Start()
    {
        if (enemyHealth == null)
        {
            enemyHealth = GetComponent<EnemyHealth>();
        }

        if (player == null)
        {
            GameObject playerObj = GameObject.FindGameObjectWithTag("Player");

            if (playerObj != null)
            {
                player = playerObj.transform;
            }
        }

        if (targetCamera == null)
        {
            targetCamera = Camera.main;
        }

        if (enemyHealth != null)
        {
            enemyHealth.OnHealthChanged += UpdateHealthBar;
            UpdateHealthBar(enemyHealth.currentHP, enemyHealth.maxHP);
        }

        if (healthBarRoot != null)
        {
            healthBarRoot.SetActive(false);
        }
    }

    private void OnDestroy()
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnHealthChanged -= UpdateHealthBar;
        }
    }

    private void LateUpdate()
    {
        if (enemyHealth == null || healthBarRoot == null || player == null)
        {
            return;
        }

        UpdateVisibleState();
        UpdatePosition();
        UpdateRotation();
    }

    private void UpdateVisibleState()
    {
        float distance = Vector3.Distance(player.position, transform.position);

        bool inRange = distance <= showRange;
        bool hasHP = enemyHealth.currentHP > 0;
        bool shouldShow = inRange && hasHP;

        if (hideWhenFullHP && enemyHealth.currentHP >= enemyHealth.maxHP)
        {
            shouldShow = false;
        }

        if (healthBarRoot.activeSelf != shouldShow)
        {
            healthBarRoot.SetActive(shouldShow);
        }
    }

    private void UpdatePosition()
    {
        healthBarRoot.transform.position = transform.position + headOffset;
    }

    private void UpdateRotation()
    {
        if (targetCamera == null) return;

        healthBarRoot.transform.forward = targetCamera.transform.forward;
    }

    private void UpdateHealthBar(int currentHP, int maxHP)
    {
        float percent = maxHP > 0 ? (float)currentHP / maxHP : 0f;

        if (hpSlider != null)
        {
            hpSlider.value = percent;
        }

        if (hpText != null)
        {
            hpText.text = currentHP + "/" + maxHP;
        }
    }
}