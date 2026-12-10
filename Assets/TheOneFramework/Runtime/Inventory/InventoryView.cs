using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace TheOneFramework
{
    /// <summary>
    /// Shows the inventory on screen. Press Tab (or I) to show or hide it.
    /// While it is open, the dialogue boxes move up so they don't cover it.
    /// </summary>
    public class InventoryView : MonoBehaviour
    {
        [Tooltip("The prefab for one slot. Its first child must have an Image for the item icon.")]
        public GameObject inventoryItemPrefab;

        [Tooltip("The object the slots are placed in.")]
        public Transform inventoryItemContainer;

        public string openStateName = "InventoryShowAnimation";
        public string closeStateName = "InventoryHideAnimation";

        [Tooltip("While the inventory is open, the dialogue boxes move up so they stay this far above it.")]
        public float dialogueMargin = 16f;

        private readonly List<Image> slotImages = new List<Image>();
        private Animator animator;
        private bool isVisible = false;

        // The dialogue boxes of Yarn Spinner, and where they normally are.
        private readonly List<RectTransform> dialogueBoxes = new List<RectTransform>();
        private readonly List<Vector2> dialogueBoxPositions = new List<Vector2>();
        private readonly Vector3[] corners = new Vector3[4];

        private void Start()
        {
            animator = GetComponent<Animator>();
            FindDialogueBoxes();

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

        private void FindDialogueBoxes()
        {
            FrameworkManager framework = FrameworkManager.Instance;
            if (framework == null || framework.dialogueRunner == null)
            {
                return;
            }

            foreach (Yarn.Unity.DialoguePresenterBase presenter in framework.dialogueRunner.GetComponentsInChildren<Yarn.Unity.DialoguePresenterBase>(true))
            {
                bool isDialogueBox = presenter is Yarn.Unity.LinePresenter || presenter is Yarn.Unity.OptionsPresenter;
                if (isDialogueBox && presenter.transform is RectTransform box)
                {
                    dialogueBoxes.Add(box);
                    dialogueBoxPositions.Add(box.anchoredPosition);
                }
            }
        }

        // Moves the dialogue boxes up while the inventory covers the bottom of the screen.
        private void LateUpdate()
        {
            // The top of the inventory bar, in screen pixels. It follows the show/hide animation.
            RectTransform bar = (RectTransform)inventoryItemContainer;
            bar.GetWorldCorners(corners);
            float inventoryTop = Mathf.Max(corners[1].y, 0f);

            for (int i = 0; i < dialogueBoxes.Count; i++)
            {
                RectTransform box = dialogueBoxes[i];
                float scale = box.GetComponentInParent<Canvas>().rootCanvas.scaleFactor;

                // How far the box must go up (in its own canvas units) to stay above the inventory.
                float boxBottom = dialogueBoxPositions[i].y * scale;
                float raise = inventoryTop > 0f ? (inventoryTop - boxBottom) / scale + dialogueMargin : 0f;

                box.anchoredPosition = dialogueBoxPositions[i] + new Vector2(0f, Mathf.Max(raise, 0f));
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
