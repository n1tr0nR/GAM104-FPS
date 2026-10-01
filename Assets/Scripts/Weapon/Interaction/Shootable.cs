using UnityEngine;

namespace Weapon.Interaction
{
    public interface Shootable
    {
        public void OnShot(Weapon weapon, Transform player);
    }
}