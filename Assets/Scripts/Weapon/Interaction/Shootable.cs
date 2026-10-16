using UnityEngine;

namespace Weapon.Interaction
{
    /// <summary>
    /// When shot, call OnShot
    /// </summary>
    public interface Shootable
    {
        public void OnShot(Weapon weapon, Transform player);
    }
}