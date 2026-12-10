using Yarn.Unity;

namespace TheOneFramework
{
    /// <summary>
    /// A Yarn dialogue presenter that freezes the player and frees the mouse cursor
    /// while the player chooses between dialogue options.
    /// It is added to the Dialogue Runner's list of presenters in the Framework prefab.
    /// </summary>
    public class FreezePlayerDuringChoices : DialoguePresenterBase
    {
        public override async YarnTask<DialogueOption> RunOptionsAsync(DialogueOption[] options, LineCancellationToken cancellationToken)
        {
            if (Player.Instance != null)
            {
                Player.Instance.DisableControls(this);
            }

            // The Dialogue Runner cancels this as soon as the player has picked an option.
            await YarnTask.WaitUntilCanceled(cancellationToken.NextContentToken);

            if (Player.Instance != null)
            {
                Player.Instance.EnableControls(this);
            }

            // We don't pick an option ourselves; the Options Presenter does that.
            return null;
        }

        public override YarnTask RunLineAsync(LocalizedLine line, LineCancellationToken token)
        {
            return YarnTask.CompletedTask;
        }

        public override YarnTask OnDialogueStartedAsync()
        {
            return YarnTask.CompletedTask;
        }

        public override YarnTask OnDialogueCompleteAsync()
        {
            if (Player.Instance != null)
            {
                Player.Instance.EnableControls(this);
            }
            return YarnTask.CompletedTask;
        }
    }
}
