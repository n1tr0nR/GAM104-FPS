using UnityEngine;

namespace Weapon.Interaction
{
    public interface Interactable : Punchable, Shootable
    {
        void Shootable.OnShot(Weapon weapon, Transform player)
        {
            OnInteracted(weapon, player);
        }

        void Punchable.OnPunched(Weapon weapon, Transform player)
        {
            OnInteracted(weapon, player);
        }

        public void OnInteracted(Weapon weapon, Transform player);
    }
}