using System;
using TMPro;
using UnityEngine;

namespace Data.Messages
{
    /// <summary>
    /// Displays messages on the screen to help aid the player in what they have to do.
    /// Important Text: Shows up at the top of the screen, and it just to set the scene
    /// Location Text: Shows up when entering a new area for the first time
    /// Location Description: Shows under the Location Text 
    /// </summary>
    public class MessageManager : MonoBehaviour
    {
        public TextMeshProUGUI importantText;
        public TextMeshProUGUI locationText;
        public TextMeshProUGUI locationDescriptionText;
        public TextMeshProUGUI todoText;
        
        private string importantMessage;
        private string locationMessage;
        private string descriptionLocationMessage;
        private string currentTodo;

        private float importantTime;
        private float locationalTime;

        public void SendMessage(Message message)
        {
            switch (message.type)
            {
                case MessageType.IMPORTANT:
                    importantMessage = message.message;
                    importantTime = 6;
                    break;
                case MessageType.LOCATIONAL:
                    locationMessage = message.message;
                    locationalTime = 4;
                    break;
                case MessageType.LOCATIONAL_DESCRIPTION:
                    descriptionLocationMessage = message.message;
                    break;
                case MessageType.TODO:
                    currentTodo = message.message;
                    break;
                default:
                    throw new ArgumentOutOfRangeException();
            }
        }

        private void Update()
        {
            if (importantTime > 0)
            {
                importantTime -= Time.deltaTime;
                importantText.text = importantMessage;
                importantText.alpha = Mathf.Lerp(importantText.alpha, 1, 10 * Time.deltaTime);
                importantText.color = new Color(1.0F, 0.7F, 0.7F, importantText.alpha);
            }
            else
            {
                importantText.alpha = Mathf.Lerp(importantText.alpha, 0, 5 * Time.deltaTime);
            }
            if (locationalTime > 0)
            {
                locationalTime -= Time.deltaTime;
                locationText.text = locationMessage;
                locationText.alpha = Mathf.Lerp(locationText.alpha, 1, 10 * Time.deltaTime);
                
                locationDescriptionText.text = descriptionLocationMessage;
                locationDescriptionText.alpha = Mathf.Lerp(locationDescriptionText.alpha, 1, 10 * Time.deltaTime);
                locationDescriptionText.color = new Color(0.6F, 0.6F, 0.6F, locationDescriptionText.alpha);
            }
            else
            {
                locationText.alpha = Mathf.Lerp(locationText.alpha, 0, 5 * Time.deltaTime);
                locationDescriptionText.alpha = Mathf.Lerp(locationDescriptionText.alpha, 0, 5 * Time.deltaTime);
            }

            todoText.text = currentTodo;
        }
    }
}