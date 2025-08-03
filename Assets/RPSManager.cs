using UnityEngine;
using UnityEngine.UI;

public class RPSManager : MonoBehaviour
{
    public enum RPS { Rock, Paper, Scissors }

    public Button rockButton;
    public Button paperButton;
    public Button scissorsButton;

    public static RPS GetRandomChoice()
    {
        return (RPS)Random.Range(0, 3);
    }

    public static int GetBattleResult(RPS playerChoice, RPS enemyChoice)
    {
        if (playerChoice == enemyChoice) return 0;
        if ((playerChoice == RPS.Rock && enemyChoice == RPS.Scissors) ||
            (playerChoice == RPS.Paper && enemyChoice == RPS.Rock) ||
            (playerChoice == RPS.Scissors && enemyChoice == RPS.Paper))
            return 1;
        return -1;
    }

   public void DisableRPSButtons()
{
    if (rockButton != null) rockButton.interactable = false;
    if (paperButton != null) paperButton.interactable = false;
    if (scissorsButton != null) scissorsButton.interactable = false;
}

}
