using UnityEngine;
using UnityEngine.Events;

namespace TheOneFramework.Gameplay
{
    /// <summary>
    /// A sword (or any weapon) the player can pick up. Picking it up:
    /// - turns on attacking (Player Abilities > Combat),
    /// - puts the weapon in the player's right hand and plays sword attacks instead of punches,
    /// - optionally adds an item to the inventory.
    /// Like every framework object, pick it up by touching it (Activate On Touch) or with a ProximityTrigger (E).
    /// </summary>
    public class SwordPickup : PlayerActivatable
    {
        [Tooltip("The weapon model that goes into the player's hand. Empty = a copy of this object's model.")]
        public GameObject weaponModel;
        [Tooltip("Point the weapon's up axis (the blade) out of the fist automatically. Off: use Hand Position and Hand Rotation.")]
        public bool alignToHand = true;
        [Tooltip("Where the grip is on the weapon model, measured from its pivot (when Align To Hand is on).")]
        public Vector3 gripPoint = new Vector3(0f, -0.1f, 0f);
        [Tooltip("Position of the weapon in the hand (when Align To Hand is off).")]
        public Vector3 handPosition = new Vector3(0f, 0.05f, 0.03f);
        [Tooltip("Rotation of the weapon in the hand (when Align To Hand is off).")]
        public Vector3 handRotation = new Vector3(0f, 0f, 90f);
        [Tooltip("Damage per hit with this weapon.")]
        public int damage = 2;
        [Tooltip("Reach of the attack with this weapon.")]
        public float range = 1.4f;
        [Tooltip("Optional: also add this item to the inventory.")]
        public InventoryItem inventoryItem;

        public UnityEvent onPickedUp = new UnityEvent();

        protected override void OnActivate()
        {
            Player player = Player.Instance;
            if (player == null) return;

            PlayerAbilities abilities = player.GetComponent<PlayerAbilities>();
            if (abilities) abilities.SetCombat(true);

            MeleeAttack melee = player.GetComponent<MeleeAttack>();
            if (melee)
            {
                melee.enabled = true;
                melee.damage = damage;
                melee.range = range;
            }

            Animator animator = player.GetComponent<Animator>();
            if (animator)
            {
                foreach (AnimatorControllerParameter p in animator.parameters)
                {
                    if (p.name == "Sword" && p.type == AnimatorControllerParameterType.Bool) animator.SetBool("Sword", true);
                }
                Transform hand = animator.isHuman ? animator.GetBoneTransform(HumanBodyBones.RightHand) : null;
                if (hand) PutInHand(animator, hand);
            }

            if (inventoryItem && Inventory.Instance) Inventory.Instance.Add(inventoryItem);

            onPickedUp.Invoke();
            gameObject.SetActive(false);
        }

        private void PutInHand(Animator animator, Transform hand)
        {
            GameObject source = weaponModel ? weaponModel : gameObject;
            GameObject copy = Instantiate(source, hand);
            copy.name = name + " (in hand)";
            if (!weaponModel) copy.transform.localScale = Vector3.one;

            Transform index = animator.GetBoneTransform(HumanBodyBones.RightIndexProximal);
            Transform little = animator.GetBoneTransform(HumanBodyBones.RightLittleProximal);
            Transform middle = animator.GetBoneTransform(HumanBodyBones.RightMiddleProximal);
            if (alignToHand && index && little && middle)
            {
                // A fist holds a sword across the knuckles: the blade points from the little finger to the index finger.
                // Tilt it a bit along the fingers, so the blade points forward and slightly down.
                Vector3 knuckles = (index.position - little.position).normalized;
                Vector3 fingers = (middle.position - hand.position).normalized;
                Vector3 bladeDirection = Vector3.Slerp(knuckles, fingers, 0.35f).normalized;
                Vector3 grip = Vector3.Lerp(hand.position, middle.position, 0.6f);
                Vector3 palmForward = Vector3.Cross(bladeDirection, middle.position - hand.position).normalized;
                Quaternion rotation = Quaternion.LookRotation(palmForward, bladeDirection);
                copy.transform.SetPositionAndRotation(grip - rotation * gripPoint, rotation);
            }
            else
            {
                copy.transform.localPosition = handPosition;
                copy.transform.localRotation = Quaternion.Euler(handRotation);
            }

            // The copy is only for show: no colliders, no scripts.
            foreach (Collider c in copy.GetComponentsInChildren<Collider>()) Destroy(c);
            foreach (MonoBehaviour m in copy.GetComponentsInChildren<MonoBehaviour>()) Destroy(m);
            copy.SetActive(true);
        }
    }
}
