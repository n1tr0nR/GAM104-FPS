using Objects;
using Player.ItemHandler;
using UnityEngine;
using Weapon;

namespace Player.Items
{
    [CreateAssetMenu(fileName = "item", menuName = "Solitude/Item/Power Cell", order = 0)]
    public class PowerCellItem : Item
    {
        public override InteractionResult Interact(Weapon.Weapon weapon)
        {
            var raycast = Physics.Raycast(PlayerVariables.instance.cam.transform.position,
                PlayerVariables.instance.cam.transform.forward, out var hit, 3);
            
            if (!raycast) return InteractionResult.Fail;
            
            if (hit.transform.TryGetComponent<PowerCellSlot>(out var slot))
                slot.OnInteracted(weapon);

            return InteractionResult.Success;
        }
    }
}