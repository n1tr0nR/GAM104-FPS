using System;
using Data;
using UnityEngine;
using Weapon.Interaction;

namespace Objects
{
    public class PowerCellSlot : MonoBehaviour, IHaveAHint
    {
        public bool top;
        public PowerCellHolder holder;
        public Transform target;
        public AudioChunk insert;

        private bool equipped;

        private Vector3 setPos;
        private Vector3 setEuler;
        
        private void Awake()
        {
            setPos = target.position;
            setEuler = target.eulerAngles;
        }

        public void OnInteracted(Weapon.Weapon weapon)
        {
            switch (top)
            {
                case true when !holder.equippedTop:
                    holder.equippedTop = true;
                    weapon.SetPowerCell(false);
                    target.position = setPos + new Vector3(0, 0, 0.5F);
                    target.rotation = Quaternion.Euler(setEuler + new Vector3(45, 0, 0));
                    insert.Play(transform.position);
                    equipped = true;
                    break;
                case false when !holder.equippedBottom:
                    holder.equippedBottom = true;
                    weapon.SetPowerCell(false);
                    target.position = setPos + new Vector3(0, 0, 0.5F);
                    target.rotation = Quaternion.Euler(setEuler + new Vector3(45, 0, 0));
                    insert.Play(transform.position);
                    equipped = true;
                    break;
            }
        }

        private void Update()
        {
            target.position = Vector3.Lerp(target.position, setPos, 5 * Time.deltaTime);
            target.rotation = Quaternion.Euler(Vector3.Lerp(target.eulerAngles, setEuler, 5 * Time.deltaTime));
        }

        public bool ShouldRender(Weapon.Weapon weapon)
        {
            return !equipped && weapon.powerCell;
        }
    }
}