using UnityEngine;

namespace Player.ItemHandler
{
    public abstract class ItemInteraction : MonoBehaviour
    {
        public virtual InteractionResult Interact(Weapon.Weapon weapon)
        {
            return InteractionResult.Fail;
        }
    }

    public enum InteractionResult
    {
        Success,
        Fail
    }
}