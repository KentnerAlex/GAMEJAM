using System.Collections.Generic;
using UnityEngine;

public class TrayInventory : MonoBehaviour
{
    public List<string> items = new List<string>();

    public void AddItem(string itemName)
    {
        if (items.Count < 5)
        {
            items.Add(itemName);
            Debug.Log(itemName + " добавлен");
        }
    }

    public void RemoveItem(string itemName)
    {
        items.Remove(itemName);
    }
}