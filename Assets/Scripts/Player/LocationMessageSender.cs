using Data;
using Weapon;

namespace Player
{
    public class LocationMessageSender : MessageSender
    {
        public string message;
        public string description;

        private bool sent;
        
        public override void SendMessage()
        {
            if (sent) return;
            PlayerVariables.instance.messageManager.SendMessage(new Message(MessageType.LOCATIONAL_DESCRIPTION, description));
            PlayerVariables.instance.messageManager.SendMessage(new Message(MessageType.LOCATIONAL, message));

            sent = true;
        }
    }
}