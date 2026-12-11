using System;
using System.Collections.Generic;
using UnityEngine;
using Unity.Scripting.LifecycleManagement;

namespace TheOneFramework
{
    /// <summary>
    /// The player's inventory. It lives on the Framework, so it is kept when you switch scenes.
    /// Use Inventory.Instance to reach it from your own scripts.
    /// </summary>
    [NoAutoStaticsCleanup]
    public class Inventory : MonoBehaviour
    {
        public static Inventory Instance { get; private set; }

        /// <summary>Called every time an item is added or removed.</summary>
        public event Action OnChanged;

        private readonly List<InventoryItem> items = new List<InventoryItem>();

        public IReadOnlyList<InventoryItem> Items
        {
            get { return items; }
        }

        public int SlotCount
        {
            get { return FrameworkSettings.Instance.inventorySlots; }
        }

        private void Awake()
        {
            Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this)
            {
                Instance = null;
            }
        }

        /// <summary>Adds an item. Returns false if the player already has it or the inventory is full.</summary>
        public bool Add(InventoryItem item)
        {
            if (item == null || items.Contains(item))
            {
                return false;
            }

            if (items.Count >= SlotCount)
            {
                Debug.LogWarning($"The inventory is full, so '{item.name}' can't be added.");
                return false;
            }

            items.Add(item);
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Adds the item with this name, for example "key".</summary>
        public bool Add(string itemName)
        {
            InventoryItem item = FrameworkSettings.Instance.FindInventoryItem(itemName);
            if (item == null)
            {
                Debug.LogError($"There is no InventoryItem called '{itemName}'. Create one via Assets > Create > TheOneFramework > Inventory Item.");
                return false;
            }
            return Add(item);
        }

        /// <summary>Removes the item with this name. Returns false if the player didn't have it.</summary>
        public bool Remove(string itemName)
        {
            int index = items.FindIndex(item => item.name == itemName);
            if (index < 0)
            {
                return false;
            }

            items.RemoveAt(index);
            OnChanged?.Invoke();
            return true;
        }

        /// <summary>Does the player have the item with this name?</summary>
        public bool Has(string itemName)
        {
            return items.Exists(item => item.name == itemName);
        }
    }
}
