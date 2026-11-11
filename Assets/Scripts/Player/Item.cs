using Data;
using Player.ItemHandler;
using UnityEditor;
using UnityEngine;

namespace Player
{
    /// <summary>
    /// Item class used for objects that can be picked up and held in each of the player's hands.
    /// </summary>
    [CreateAssetMenu(fileName = "item", menuName = "Solitude/Item/Default", order = 0)]
    public class Item : ScriptableObject
    {
        public Sprite leftHandIcon; ///The sprite the LEFT hand uses when holding
        public Sprite rightHandIcon; ///The sprite the RIGHT hand uses when holding
        public AudioChunk pickupSound; /// The Sound made when the item is picked up.
        public AudioChunk throwSound; /// The Sound made when the item is thrown.
        public AudioChunk hitSound; /// The Sound made when the world object collides with another object
        public GameObject dropPrefab; /// The prefab for when the item is dropped

        public virtual InteractionResult Interact(Weapon.Weapon weapon)
        {
            return InteractionResult.Fail;
        }

        public virtual Sprite GetSprite(Weapon.Weapon weapon, bool isBeingUsed)
        {
            return weapon.leftHand ? leftHandIcon : rightHandIcon;
        }
    }
}