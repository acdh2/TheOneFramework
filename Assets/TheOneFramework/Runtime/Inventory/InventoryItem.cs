using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// An item that can be in the player's inventory.
    /// Create one via Assets > Create > TheOneFramework > Inventory Item.
    /// The name of the file is the name you use in Yarn, for example &lt;&lt;give_item "key"&gt;&gt;.
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "TheOneFramework/Inventory Item")]
    public class InventoryItem : ScriptableObject
    {
        [Tooltip("The picture shown in the inventory.")]
        public Sprite icon;
    }
}
