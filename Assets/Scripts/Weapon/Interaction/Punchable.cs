using UnityEngine;

namespace Weapon.Interaction
{
    /// <summary>
    /// When punched, call OnPunched
    /// </summary>
    public interface Punchable
    {
        public void OnPunched(Weapon weapon, Transform player);
    }
}