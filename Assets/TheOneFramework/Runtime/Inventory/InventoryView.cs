using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TheOneFramework
{
    /// <summary>
    /// Shows the inventory on screen. Press Tab (or I) to show or hide it.
    /// </summary>
    public class InventoryView : MonoBehaviour
    {
        [Tooltip("The prefab for one slot. Its first child must have an Image for the item icon.")]
        public GameObject inventoryItemPrefab;

        [Tooltip("The object the slots are placed in.")]
        public Transform inventoryItemContainer;

        public string openStateName = "InventoryShowAnimation";
        public string closeStateName = "InventoryHideAnimation";

        private readonly List<Image> slotImages = new List<Image>();
        private Animator animator;
        private bool isVisible = false;

        private void Start()
        {
            animator = GetComponent<Animator>();

            for (int i = 0; i < Inventory.Instance.SlotCount; i++)
            {
                GameObject slot = Instantiate(inventoryItemPrefab, inventoryItemContainer, false);
                slotImages.Add(slot.transform.GetChild(0).GetComponent<Image>());
            }

            Inventory.Instance.OnChanged += Refresh;
            Refresh();
        }

        private void OnDestroy()
        {
            if (Inventory.Instance != null)
            {
                Inventory.Instance.OnChanged -= Refresh;
            }
        }

        private void Update()
        {
            if (FrameworkInput.ToggleInventory.WasPressedThisFrame())
            {
                SetVisible(!isVisible);
            }
        }

        public void SetVisible(bool visible)
        {
            isVisible = visible;
            if (animator != null)
            {
                animator.Play(visible ? openStateName : closeStateName);
            }
        }

        private void Refresh()
        {
            IReadOnlyList<InventoryItem> items = Inventory.Instance.Items;

            for (int i = 0; i < slotImages.Count; i++)
            {
                Image image = slotImages[i];
                if (i < items.Count)
                {
                    image.enabled = true;
                    image.sprite = items[i].icon;
                    image.name = items[i].name;
                }
                else
                {
                    image.enabled = false;
                    image.sprite = null;
                    image.name = "Empty";
                }
            }
        }
    }
}
