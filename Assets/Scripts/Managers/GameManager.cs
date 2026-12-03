using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
  // NOTE TO SELF: Could make this into observer pattern but lazy and time crunch
  [Header("UI")]
  public ExpBar expBar;
  public TowerHealth towerHealth;
  public CustomButton startButton;
  public CustomButton restartButton;
  public GameObject controls;

  [Header("Reading")]
  public bool isGamePaused = false;
  public bool isGameStarted = false;

  public static GameManager Instance { get; private set; }

  [HideInInspector]
  public Tower tower;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    restartButton.gameObject.SetActive(false);
  }

  public void RegisterTower(Tower tower)
  {
    this.tower = tower;
  }

  public void StartGame()
  {
    isGameStarted = true;
    startButton.gameObject.SetActive(false);
    controls.gameObject.SetActive(false);

    expBar.Show();
    towerHealth.Show();

    EnemyManager.Instance.StartSpawners();
  }

  public void StopGame()
  {
    isGameStarted = false;
    restartButton.gameObject.SetActive(true);

    EnemyManager.Instance.StopSpawners();
  }

  public void RestartGame()
  {
    ReloadScene();
    UnPauseGame();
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

  private void ReloadScene()
  {
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
  }
}
