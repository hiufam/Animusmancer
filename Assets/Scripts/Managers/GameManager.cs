using UnityEngine;

public class GameManager : MonoBehaviour
{
  [Header("Reading")]
  public bool isGamePaused = false;

  public static GameManager Instance { get; private set; }

  [HideInInspector]
  public Tower tower;

  private void Awake()
  {
    Instance = this;
  }

  public void RegisterTower(Tower tower)
  {
    this.tower = tower;
  }

  public void PauseGame()
  {
    Time.timeScale = 0f;
    isGamePaused = true;
  }
  
  public void UnPauseGame()
  {
    Time.timeScale = 1f;
    isGamePaused = false;
  }
}
