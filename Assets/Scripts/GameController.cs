using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    public Image opponentImage;
    public Text resultText;
    public Text streakText;
    public Sprite rockSprite;
    public Sprite paperSprite;
    public Sprite scissorsSprite;
    public Sprite unknownSprite;

    private int winStreak = 0;
    private const int WIN_CONDITION = 3;

    public void OnRockClick() { PlayTurn(0); }
    public void OnPaperClick() { PlayTurn(1); }
    public void OnScissorsClick() { PlayTurn(2); }

    void PlayTurn(int playerChoice)
    {
        // 0: Rock, 1: Paper, 2: Scissors
        int opponentChoice = Random.Range(0, 3);
        
        // Update Opponent Image
        switch (opponentChoice)
        {
            case 0: opponentImage.sprite = rockSprite; break;
            case 1: opponentImage.sprite = paperSprite; break;
            case 2: opponentImage.sprite = scissorsSprite; break;
        }

        // Determine Result
        if (playerChoice == opponentChoice)
        {
            resultText.text = "It's a Draw!";
            winStreak = 0; // Reset streak on draw? Or keep it? Usually strict streak resets.
            // Let's reset it to be challenging.
        }
        else if ((playerChoice == 0 && opponentChoice == 2) || 
                 (playerChoice == 1 && opponentChoice == 0) || 
                 (playerChoice == 2 && opponentChoice == 1))
        {
            resultText.text = "You Win!";
            winStreak++;
        }
        else
        {
            resultText.text = "You Lose!";
            winStreak = 0;
        }

        UpdateStreakUI();

        if (winStreak >= WIN_CONDITION)
        {
            Invoke("WinMatch", 1.0f); // Delay slightly so player sees the win
        }
    }

    void UpdateStreakUI()
    {
        if (streakText != null)
        {
            streakText.text = "Streak: " + winStreak + "/" + WIN_CONDITION;
        }
    }

    void WinMatch()
    {
        SceneManager.LoadScene("GameOverScene");
    }

    public void BackToMenu()
    {
        SceneManager.LoadScene("MenuScene");
    }
}
