using UnityEngine;

namespace TheOneFramework.Gameplay
{
    /// <summary>Turns an object round and round (a mill wheel, a windmill, a magic crystal).</summary>
    public class Spin : MonoBehaviour
    {
        public Vector3 axis = Vector3.up;
        [Tooltip("Degrees per second.")]
        public float speed = 30f;

        void Update() => transform.Rotate(axis, speed * Time.deltaTime, Space.Self);
    }
}
