namespace Data
{
    public class Message
    {
        public readonly MessageType type;
        public readonly string message;
        
        public Message(MessageType type, string message)
        {
             this.type = type;
             this.message = message;
        }
    }

    public enum MessageType
    {
        IMPORTANT,
        LOCATIONAL,
        LOCATIONAL_DESCRIPTION,
        TODO
    }
}