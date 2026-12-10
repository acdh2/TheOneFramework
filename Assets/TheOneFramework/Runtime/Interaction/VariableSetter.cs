using UnityEngine;

namespace TheOneFramework
{
    /// <summary>
    /// Changes a number variable in your Yarn script, for example $coins.
    /// </summary>
    public class VariableSetter : PlayerActivatable
    {
        public enum Operation
        {
            Add,
            Subtract,
            Set
        }

        [Tooltip("The name of the Yarn variable, for example $coins.")]
        public string identifier;

        public Operation operation = Operation.Add;

        public float value = 1f;

        protected override void OnActivate()
        {
            var storage = FrameworkManager.Instance.VariableStorage;
            if (storage == null || string.IsNullOrEmpty(identifier))
            {
                Debug.LogError($"{name}: VariableSetter can't find the variable storage, or has no identifier.", this);
                return;
            }

            // Yarn variable names always start with a $.
            string variableName = identifier.StartsWith("$") ? identifier : "$" + identifier;

            storage.TryGetValue(variableName, out float currentValue);

            switch (operation)
            {
                case Operation.Add:
                    currentValue += value;
                    break;
                case Operation.Subtract:
                    currentValue -= value;
                    break;
                case Operation.Set:
                    currentValue = value;
                    break;
            }

            storage.SetValue(variableName, currentValue);
        }
    }
}
