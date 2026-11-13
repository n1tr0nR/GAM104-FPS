using Hud;
using Player.ItemHandler;
using UnityEngine;
using Weapon;

namespace Player.Items
{
    
    [CreateAssetMenu(fileName = "item", menuName = "Solitude/Item/Audio Log", order = 0)]
    public class AudioLogItem : Item
    {
        public SoundSubtitle use;
        public Sprite leftUsingSprite;
        public Sprite rightUsingSprite;

        public override InteractionResult Interact(Weapon.Weapon weapon)
        {
            weapon.EquipItem(null);
            PlayerVariables.instance.PlaySound(use);
            
            return InteractionResult.Fail;
        }

        public override Sprite GetSprite(Weapon.Weapon weapon, bool isBeingUsed)
        {
            return weapon.leftHand ? (isBeingUsed ? leftUsingSprite : leftHandIcon) : (isBeingUsed ? rightUsingSprite : rightHandIcon);
        }
    }
}