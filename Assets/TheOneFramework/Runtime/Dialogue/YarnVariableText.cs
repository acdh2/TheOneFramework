using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Shows Yarn variables in a TextMeshPro text.
    /// Write the variable between curly brackets in the text, for example:  Score: {$score}
    /// </summary>
    [RequireComponent(typeof(TMP_Text))]
    public class YarnVariableText : MonoBehaviour
    {
        // Finds things like {$score} or {score} in the text.
        private static readonly Regex VariablePattern = new Regex(@"\{\$?([a-zA-Z_][a-zA-Z0-9_]*)\}");

        private TMP_Text text;
        private string template;
        private string lastShownText;

        private void Start()
        {
            text = GetComponent<TMP_Text>();
            template = text.text;
        }

        private void LateUpdate()
        {
            // If another script changed the text, use that as the new template.
            if (text.text != lastShownText)
            {
                template = text.text;
            }

            lastShownText = VariablePattern.Replace(template, match => GetValue("$" + match.Groups[1].Value));
            text.SetText(lastShownText); // SetText also updates layouts (Content Size Fitter)
        }

        private static string GetValue(string variableName)
        {
            FrameworkManager framework = FrameworkManager.Instance;
            if (framework == null || framework.VariableStorage == null)
            {
                return "?";
            }

            if (framework.VariableStorage.TryGetValue(variableName, out object value))
            {
                return value.ToString();
            }
            return "?";
        }
    }
}
