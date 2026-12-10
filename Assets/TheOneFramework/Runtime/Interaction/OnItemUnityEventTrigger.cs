using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;

namespace TheOneFramework
{
    /// <summary>
    /// Checks if the player has an item, and runs a different UnityEvent for yes and no.
    /// </summary>
    public class OnItemUnityEventTrigger : PlayerActivatable
    {
        [Tooltip("The item to check for.")]
        public InventoryItem item;

        [Tooltip("Remove the item from the inventory when the player has it.")]
        [FormerlySerializedAs("shouldRemoveFromInventory")]
        public bool removeItem = true;

        [Tooltip("Runs when the player has the item.")]
        public UnityEvent onItemCheckPasses;

        [Tooltip("Runs when the player doesn't have the item.")]
        public UnityEvent onItemCheckFails;

        protected override void OnActivate()
        {
            if (item == null)
            {
                Debug.LogError($"{name}: OnItemUnityEventTrigger has no item set.", this);
                return;
            }

            if (Inventory.Instance.Has(item.name))
            {
                if (removeItem)
                {
                    Inventory.Instance.Remove(item.name);
                }
                onItemCheckPasses.Invoke();
            }
            else
            {
                onItemCheckFails.Invoke();
            }
        }
    }
}
