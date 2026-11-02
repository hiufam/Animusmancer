using UnityEngine;

public class GameManager : MonoBehaviour
{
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
}
