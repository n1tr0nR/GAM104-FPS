using System;
using TMPro;
using UnityEngine;

namespace Player
{
    public class TaskManager : MonoBehaviour
    {
        [HideInInspector] public Task currentTask;
        
        public TextMeshProUGUI taskText;
        public GameObject hideIfNoTask;

        public void TriggerTask()
        {
            currentTask = Task.PowerCells0;
        }

        private void Update()
        {
            if (currentTask == null)
            {
                hideIfNoTask.SetActive(false);
                return;
            }
            hideIfNoTask.SetActive(true);
            taskText.text = currentTask.Text;
            taskText.color = new Color(currentTask.Color.r, currentTask.Color.g, currentTask.Color.b, 1.0F);
        }
    }

    public class Task
    {
        public static readonly Task PowerCells0 = new ("Collect Power Cells (0/3)", Color.indianRed);
        public static readonly Task PowerCells1 = new ("Collect Power Cells (1/3)", Color.indianRed);
        public static readonly Task PowerCells2 = new ("Collect Power Cells (2/3)", Color.indianRed);
        public static readonly Task PowerCells3 = new ("Collect Power Cells (3/3)", Color.lightGreen);
        
        public readonly string Text;
        public readonly Color Color;

        private Task(string text, Color color)
        {
            Text = text;
            Color = color;
        }
    }
}