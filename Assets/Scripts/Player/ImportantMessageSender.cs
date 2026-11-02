using Data;
using Weapon;

namespace Player
{
    public class ImportantMessageSender : MessageSender
    {
        public string message;
        
        public override void SendMessage()
        {
            PlayerVariables.instance.messageManager.SendMessage(new Message(MessageType.IMPORTANT, message));
        }
    }
}