using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace TheOneFramework
{
    /// <summary>
    /// A keypad where the player types a code. Show it with a ShowMenu or &lt;&lt;show_menu "CodeLock"&gt;&gt;.
    /// When the player presses Ok, a Yarn node is started (and/or a UnityEvent is run).
    /// The buttons are recognised by their text: digits, "&lt;" (backspace), "Ok" and "Close".
    /// </summary>
    public class CodeLock : MonoBehaviour
    {
        [Tooltip("The code that opens the lock.")]
        [FormerlySerializedAs("CorrectCode")]
        public string correctCode = "1234";

        [Tooltip("How many digits the player can type.")]
        [FormerlySerializedAs("CodeLength")]
        public int codeLength = 4;

        [Header("Yarn nodes (optional)")]
        [Tooltip("The Yarn node that starts when the code is right.")]
        public string rightAnswerNode;

        [Tooltip("The Yarn node that starts when the code is wrong.")]
        public string wrongAnswerNode;

        [Header("Events (optional)")]
        public UnityEvent<string> onRightAnswer;
        public UnityEvent<string> onWrongAnswer;

        private TMP_Text display;
        private string typedCode = "";

        private void Awake()
        {
            display = transform.Find("Display").GetComponentInChildren<TMP_Text>();

            foreach (Button button in GetComponentsInChildren<Button>(true))
            {
                string label = button.GetComponentInChildren<TMP_Text>().text;
                button.onClick.AddListener(() => OnButtonClicked(label));
            }
        }

        private void OnEnable()
        {
            typedCode = "";
            UpdateDisplay();
        }

        private void OnButtonClicked(string label)
        {
            if (label == "<")
            {
                if (typedCode.Length > 0)
                {
                    typedCode = typedCode.Substring(0, typedCode.Length - 1);
                }
            }
            else if (label == "Ok")
            {
                Close();
                CheckCode();
                return;
            }
            else if (label == "Close")
            {
                Close();
                return;
            }
            else if (typedCode.Length < codeLength)
            {
                typedCode += label;
            }

            UpdateDisplay();
        }

        private void CheckCode()
        {
            if (typedCode == correctCode)
            {
                onRightAnswer.Invoke(typedCode);
                StartNode(rightAnswerNode);
            }
            else
            {
                onWrongAnswer.Invoke(typedCode);
                StartNode(wrongAnswerNode);
            }
        }

        private static void StartNode(string nodeName)
        {
            if (!string.IsNullOrEmpty(nodeName))
            {
                FrameworkManager.Instance.StartDialogue(nodeName);
            }
        }

        private void Close()
        {
            // Hide the whole UI screen this code lock is part of.
            Canvas canvas = GetComponentInParent<Canvas>();
            GameObject screen = canvas != null ? canvas.rootCanvas.gameObject : gameObject;
            screen.SetActive(false);
        }

        private void UpdateDisplay()
        {
            // Shows the code like "1 2 _ _".
            string paddedCode = typedCode.PadRight(codeLength, '_');

            StringBuilder builder = new StringBuilder();
            for (int i = 0; i < paddedCode.Length; i++)
            {
                if (i > 0)
                {
                    builder.Append(' ');
                }
                builder.Append(paddedCode[i]);
            }

            display.SetText(builder.ToString());
        }
    }
}
