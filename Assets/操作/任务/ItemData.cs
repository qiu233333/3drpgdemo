using UnityEngine;

[CreateAssetMenu(fileName = "NewItemData", menuName = "RPG/Item Data")]
public class ItemData : ScriptableObject
{
    public string itemId;
    public string itemName;

    [TextArea(2, 5)]
    public string description;

    public Sprite icon;

    [Header("∂—µ˛…Ë÷√")]
    public int maxStack = 99;
}