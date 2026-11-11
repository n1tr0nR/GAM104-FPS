using UnityEngine;

namespace Player.Items
{
    
    [CreateAssetMenu(fileName = "item", menuName = "Solitude/Item/Audio Log", order = 0)]
    public class AudioLogItem : Item
    {
        public Sprite leftUsingSprite;
        public Sprite rightUsingSprite;

        public override Sprite GetSprite(Weapon.Weapon weapon, bool isBeingUsed)
        {
            return weapon.leftHand ? (isBeingUsed ? leftUsingSprite : leftHandIcon) : (isBeingUsed ? rightUsingSprite : rightHandIcon);
        }
    }
}