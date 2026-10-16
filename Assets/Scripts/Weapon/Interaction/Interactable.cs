using UnityEngine;

namespace Weapon.Interaction
{
    /// <summary>
    /// Both punchable and shootable, mainly used for enemies and buttons but can be
    /// used for other specific things
    /// </summary>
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