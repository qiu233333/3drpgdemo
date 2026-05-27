using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewRecipeData", menuName = "RPG/Recipe Data")]
public class RecipeData : ScriptableObject
{
    [Header("配方名称")]
    public string recipeName;

    [Header("是否忽略位置")]
    public bool ignorePosition = false;

    [Header("9格材料，顺序为从左到右，从上到下")]
    public ItemData[] materials = new ItemData[9];

    [Header("合成结果")]
    public ItemData result;

    private void OnValidate()
    {
        if (materials == null || materials.Length != 9)
        {
            ItemData[] newArray = new ItemData[9];

            if (materials != null)
            {
                for (int i = 0; i < Mathf.Min(materials.Length, newArray.Length); i++)
                {
                    newArray[i] = materials[i];
                }
            }

            materials = newArray;
        }
    }

    public bool Matches(ItemData[] inputItems)
    {
        if (result == null) return false;
        if (inputItems == null || inputItems.Length != 9) return false;

        if (ignorePosition)
        {
            return MatchesIgnorePosition(inputItems);
        }

        return MatchesExactPosition(inputItems);
    }

    private bool MatchesExactPosition(ItemData[] inputItems)
    {
        for (int i = 0; i < 9; i++)
        {
            if (!IsSameItem(materials[i], inputItems[i]))
            {
                return false;
            }
        }

        return true;
    }

    private bool MatchesIgnorePosition(ItemData[] inputItems)
    {
        Dictionary<string, int> recipeCount = new Dictionary<string, int>();
        Dictionary<string, int> inputCount = new Dictionary<string, int>();

        for (int i = 0; i < 9; i++)
        {
            AddCount(recipeCount, materials[i]);
            AddCount(inputCount, inputItems[i]);
        }

        if (recipeCount.Count != inputCount.Count)
        {
            return false;
        }

        foreach (var pair in recipeCount)
        {
            if (!inputCount.ContainsKey(pair.Key)) return false;
            if (inputCount[pair.Key] != pair.Value) return false;
        }

        return true;
    }

    private void AddCount(Dictionary<string, int> dict, ItemData item)
    {
        if (item == null) return;

        string key = GetItemKey(item);

        if (!dict.ContainsKey(key))
        {
            dict[key] = 0;
        }

        dict[key]++;
    }

    private bool IsSameItem(ItemData a, ItemData b)
    {
        if (a == null && b == null) return true;
        if (a == null || b == null) return false;

        return GetItemKey(a) == GetItemKey(b);
    }

    private string GetItemKey(ItemData item)
    {
        if (item == null) return "";

        if (!string.IsNullOrEmpty(item.itemId))
        {
            return item.itemId;
        }

        return item.name;
    }
}