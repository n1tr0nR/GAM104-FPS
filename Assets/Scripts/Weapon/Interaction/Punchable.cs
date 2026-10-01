using UnityEngine;

namespace Weapon.Interaction
{
    public interface Punchable
    {
        public void OnPunched(Weapon weapon, Transform player);
    }
}