using UnityEngine;

public class GameManager : MonoBehaviour
{
  public static GameManager instance;

  [HideInInspector]
  public Tower tower;

  private void Awake()
  {
    instance = this;
  }

  public void RegisterTower(Tower tower)
  {
    this.tower = tower;
  }
}
