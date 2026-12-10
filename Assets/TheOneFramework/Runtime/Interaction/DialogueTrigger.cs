using UnityEngine;
using UnityEngine.Serialization;

namespace TheOneFramework
{
    /// <summary>Starts a node in your Yarn script.</summary>
    public class DialogueTrigger : PlayerActivatable
    {
        [Tooltip("The title of the Yarn node to start.")]
        [FormerlySerializedAs("dialogueNodeName")]
        public string nodeName;

        protected override void OnActivate()
        {
            FrameworkManager.Instance.StartDialogue(nodeName);
        }

        // Can't be started again while the dialogue is still running.
        protected override bool IsBusy()
        {
            return base.IsBusy() || FrameworkManager.Instance.IsDialogueRunning;
        }
    }
}
