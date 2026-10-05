using UnityEngine;
using Weapon.Interaction;

namespace Objects
{
    public class PowerCell : MonoBehaviour, Punchable
    {
        public void OnPunched(Weapon.Weapon weapon, Transform player)
        {
            weapon.SetPowerCell(true);
            Destroy(gameObject);
        }
    }
}