using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
  [Header("Objects")]
  public TowerDetection towerDetection;

  private void Awake()
  {
    GameManager.Instance.RegisterTower(this);
  }

  public List<Entity> GetDectectedEntities()
  {
    return towerDetection.entities;
  }
}
