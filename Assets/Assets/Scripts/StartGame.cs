using UnityEngine;

public class StartGameButton : MonoBehaviour
{
    public PlayerScore playerScore;

    public void PressButton()
    {
        if (playerScore != null)
        {
            playerScore.StartOrRestartGame();
        }
    }
}