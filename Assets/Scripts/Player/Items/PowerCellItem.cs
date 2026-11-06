using Player.ItemHandler;
using UnityEngine;

namespace Player.Items
{
    [CreateAssetMenu(fileName = "item", menuName = "Solitude/Item/Power Cell", order = 0)]
    public class PowerCellItem : Item
    {
        public override InteractionResult Interact(Weapon.Weapon weapon)
        {
            weapon.Bump();
            return base.Interact(weapon);
        }
    }
}