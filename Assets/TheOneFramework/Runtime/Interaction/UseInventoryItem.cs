using UnityEngine;
using UnityEngine.Serialization;

namespace TheOneFramework
{
    /// <summary>
    /// Locks the other PlayerActivatables on the target until the player has a certain item.
    /// For example: put this on a door, together with a SimpleAnimationTrigger.
    /// The door only opens when the player has the key.
    /// </summary>
    public class UseInventoryItem : PlayerActivatable
    {
        [Tooltip("The item the player needs.")]
        public InventoryItem item;

        [Tooltip("Remove the item from the inventory when it is used.")]
        [FormerlySerializedAs("shouldRemoveFromInventory")]
        public bool removeItem = true;

        [Tooltip("Turn this around: only unlock when the player does NOT have the item.")]
        [FormerlySerializedAs("invertItemCheck")]
        public bool unlockWithoutItem = false;

        [Tooltip("The object to unlock. Leave empty to unlock this object.")]
        [FormerlySerializedAs("targetGameObject")]
        public GameObject target;

        private void Awake()
        {
            SetTargetUnlocked(false);
        }

        protected override void OnActivate()
        {
            if (item == null)
            {
                Debug.LogError($"{name}: UseInventoryItem has no item set.", this);
                return;
            }

            bool hasItem = Inventory.Instance.Has(item.name);
            if (hasItem == unlockWithoutItem)
            {
                // The player can't use this yet. Allow trying again later.
                AllowAnotherActivation();
                return;
            }

            if (removeItem && hasItem)
            {
                Inventory.Instance.Remove(item.name);
            }

            SetTargetUnlocked(true);
            ActivateTarget();
        }

        private GameObject GetTarget()
        {
            return target != null ? target : gameObject;
        }

        private void SetTargetUnlocked(bool unlocked)
        {
            foreach (PlayerActivatable activatable in GetTarget().GetComponents<PlayerActivatable>())
            {
                if (activatable != this)
                {
                    activatable.canBeActivated = unlocked;
                }
            }
        }

        private void ActivateTarget()
        {
            foreach (PlayerActivatable activatable in GetTarget().GetComponents<PlayerActivatable>())
            {
                if (activatable != this)
                {
                    activatable.Activate();
                }
            }
        }
    }
}
