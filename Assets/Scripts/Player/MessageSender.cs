using UnityEngine;

namespace Player
{
    public abstract class MessageSender : MonoBehaviour
    {
        private void OnTriggerEnter(Collider other)
        {
            if (other.CompareTag("Player"))
            {
                SendMessage();
            }
        }

        public abstract void SendMessage();
    }
}