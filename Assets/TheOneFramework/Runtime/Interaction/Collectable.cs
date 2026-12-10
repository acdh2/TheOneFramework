namespace TheOneFramework
{
    /// <summary>
    /// Removes the object from the scene when it is activated.
    /// Combine it with AddInventoryItem to make something the player can pick up.
    /// </summary>
    public class Collectable : PlayerActivatable
    {
        protected override void OnActivate()
        {
            Destroy(gameObject);
        }
    }
}
