using UnityEngine;

namespace TheOneFramework
{
    /// <summary>Puts an item in the player's inventory.</summary>
    public class AddInventoryItem : PlayerActivatable
    {
        [Tooltip("The item to add. Create items via Assets > Create > TheOneFramework > Inventory Item.")]
        public InventoryItem item;

        protected override void OnActivate()
        {
            if (item == null)
            {
                Debug.LogError($"{name}: AddInventoryItem has no item set.", this);
                return;
            }
            Inventory.Instance.Add(item);
        }
    }
}
