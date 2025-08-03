using UnityEngine;

public class PlayerChoiceHandler : MonoBehaviour
{
    public GameManager gameManager;
    

    public void OnPlayerChoice(int choiceIndex)
    {
        RPSManager.RPS playerChoice = (RPSManager.RPS)choiceIndex;
        RPSManager.RPS enemyChoice = RPSManager.GetRandomChoice();
        gameManager.ProcessBattleResult(playerChoice, enemyChoice);
    }
}
