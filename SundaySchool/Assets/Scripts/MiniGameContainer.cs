using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MiniGameContainer : MonoBehaviour
{
    [Header("Мини-игры этого уровня (по порядку)")]
    public List<GameObject> miniGames = new List<GameObject>();

    [Header("Сцена, куда вернуться после уровня")]
    public string levelSelectSceneName = "LevelSelect";

    private int currentIndex = 0;
    private GameObject currentMiniGame;

    void Start()
    {
        ShowNextMiniGame();
    }

    public void ShowNextMiniGame()
    {
        // Удаляем текущую мини-игру
        if (currentMiniGame != null)
        {
            Destroy(currentMiniGame);
        }

        // Если все мини-игры пройдены
        if (currentIndex >= miniGames.Count)
        {
            Debug.Log("Уровень пройден! Возвращаемся к витражу.");
            SceneManager.LoadScene(levelSelectSceneName);
            return;
        }

        // Создаём следующую мини-игру
        GameObject prefab = miniGames[currentIndex];
        currentMiniGame = Instantiate(prefab, transform);
        currentIndex++;
    }

    // Вызывай этот метод из мини-игры, когда она закончена
    public void MiniGameFinished()
    {
        ShowNextMiniGame();
    }
}
