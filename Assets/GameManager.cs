using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public int stage = 1;
    public int finalStage = 9;
    public int playerArmyValue = 500;
    public int enemyArmyValue = 500;
    public int finalEnemyValue = 5000;

    public TextMeshProUGUI stageText;
    public TextMeshProUGUI playerArmyValueText;
    public TextMeshProUGUI enemyArmyValueText;
    public TextMeshProUGUI resultText;

    public Transform playerSpawnPoint;
    public Transform enemySpawnPoint;
    public GameObject playerPrefab;
    public GameObject enemyPrefab;
    public GameObject winImage;


    private List<GameObject> playerArmy = new List<GameObject>();
    private List<GameObject> enemyArmy = new List<GameObject>();

    private void Start()
    {
        winImage.SetActive(false);
        playerArmyValueText.text = playerArmyValue.ToString();
        SpawnPlayerClone(); // Initial player
        SpawnEnemiesForStage();
    }

    public void ProcessBattleResult(RPSManager.RPS playerChoice, RPSManager.RPS enemyChoice)
{
    int battleResult = RPSManager.GetBattleResult(playerChoice, enemyChoice);

    resultText.text = $"You chose {playerChoice}, Enemy chose {enemyChoice}.\n";

    if (stage == finalStage)
    {
        if (playerArmyValue > finalEnemyValue)
        {
            resultText.text += $"Final Army: {playerArmyValue} vs {finalEnemyValue}\nYou defeated the final army! You win!";
            winImage.SetActive(true);
        }
        else
        {
            resultText.text += $"Final Army: {playerArmyValue} vs {finalEnemyValue}\nYour army was too weak. You lose.";
        }

        DisableRPSButtons();
        return;
    }

    if (battleResult == 1)
    {
        resultText.text += $"You win this round!\n" +
                           $"+{enemyArmyValue} units gained.\n";
        playerArmyValue += enemyArmyValue;
        playerArmyValueText.text = playerArmyValue.ToString();
        SpawnPlayerClone();
    }
    else if (battleResult == -1)
    {
        int lostUnits = playerArmyValue / 3;
        playerArmyValue -= lostUnits;
        resultText.text += $"You lost this round!\n" +
                           $"-{lostUnits} units lost.\n";
        playerArmyValueText.text = playerArmyValue.ToString();
    }
    else
    {
        resultText.text += "It's a draw!";
        return; // No progression on draw
    }

    stage++;
    SpawnEnemiesForStage();
    stageText.text = $"Stage {stage}";
}


    void SpawnPlayerClone()
    {
        float spacing = 0.15f;
        Vector3 spawnPos = playerSpawnPoint.position + new Vector3(spacing * playerArmy.Count, 0, 0);
        GameObject newPlayer = Instantiate(playerPrefab, spawnPos, Quaternion.identity);
        playerArmy.Add(newPlayer);
    }

    void SpawnEnemiesForStage()
    {
        foreach (var enemy in enemyArmy)
        {
            Destroy(enemy);
        }
        enemyArmy.Clear();

        float spacing = 0.3f;

        for (int i = 0; i < stage; i++)
        {
            Vector3 spawnPos = enemySpawnPoint.position + new Vector3(spacing * i, 0, 0);
            GameObject newEnemy = Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
            enemyArmy.Add(newEnemy);
        }

        enemyArmyValue = 500 * stage;
        enemyArmyValueText.text = enemyArmyValue.ToString();
    }

    void DisableRPSButtons()
    {
        FindObjectOfType<RPSManager>().DisableRPSButtons();
    }
}
