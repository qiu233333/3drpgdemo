using UnityEngine;
using System;

[System.Serializable]
public class EnemyDropData
{
    [Header("掉落物品数据")]
    public ItemData itemData;

    [Header("掉落物 Prefab")]
    public GameObject dropPrefab;

    [Header("掉落数量")]
    public int count = 1;

    [Header("掉落概率 0~1")]
    [Range(0f, 1f)]
    public float dropChance = 1f;
}

public class EnemyHealth : MonoBehaviour, IDamageable
{
    [Header("生命值")]
    public int maxHP = 100;
    public int currentHP = 100;

    [Header("死亡掉落")]
    public EnemyDropData[] drops;
    public Transform dropPoint;
    public float dropUpForce = 3f;
    public float dropSideForce = 1.5f;

    public event Action<int, int> OnHealthChanged;

    private bool dead = false;

    private void Start()
    {
        currentHP = maxHP;
        NotifyHealthChanged();
    }

    public void TakeDamage(int damage)
    {
        if (dead) return;
        if (damage <= 0) return;

        currentHP -= damage;
        currentHP = Mathf.Clamp(currentHP, 0, maxHP);

        NotifyHealthChanged();

        Debug.Log(gameObject.name + " 受到伤害：" + damage + "，剩余血量：" + currentHP);

        if (currentHP <= 0)
        {
            Die();
        }
    }

    public float GetHealthPercent()
    {
        if (maxHP <= 0) return 0f;

        return (float)currentHP / maxHP;
    }

    private void NotifyHealthChanged()
    {
        OnHealthChanged?.Invoke(currentHP, maxHP);
    }

    private void Die()
    {
        if (dead) return;

        dead = true;

        DropItems();

        Debug.Log(gameObject.name + " 死亡");

        Destroy(gameObject);
    }

    private void DropItems()
    {
        if (drops == null || drops.Length == 0) return;

        Vector3 spawnPosition = dropPoint != null
            ? dropPoint.position
            : transform.position + Vector3.up * 0.8f;

        for (int i = 0; i < drops.Length; i++)
        {
            EnemyDropData drop = drops[i];

            if (drop == null) continue;
            if (drop.dropPrefab == null) continue;
            if (drop.itemData == null) continue;
            if (drop.count <= 0) continue;

            if (UnityEngine.Random.value > drop.dropChance)
            {
                continue;
            }

            Vector3 randomOffset = new Vector3(
                UnityEngine.Random.Range(-0.4f, 0.4f),
                0f,
                UnityEngine.Random.Range(-0.4f, 0.4f)
            );

            GameObject dropObj = Instantiate(
                drop.dropPrefab,
                spawnPosition + randomOffset,
                Quaternion.identity
            );

            WorldDropItem worldDropItem = dropObj.GetComponent<WorldDropItem>();

            if (worldDropItem != null)
            {
                worldDropItem.itemData = drop.itemData;
                worldDropItem.count = drop.count;
            }

            Rigidbody rb = dropObj.GetComponent<Rigidbody>();

            if (rb != null)
            {
                Vector3 force = Vector3.up * dropUpForce;

                force += new Vector3(
                    UnityEngine.Random.Range(-dropSideForce, dropSideForce),
                    0f,
                    UnityEngine.Random.Range(-dropSideForce, dropSideForce)
                );

                rb.AddForce(force, ForceMode.Impulse);
            }
        }
    }
}