using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
  [Header("Objects")]
  public TowerDetection towerDetection;

  private HealthComponent healthComponent;

  private void Awake()
  {
    healthComponent = GetComponent<HealthComponent>();

    GameManager.Instance.RegisterTower(this);
  }

  public List<Entity> GetDectectedEntities()
  {
    return towerDetection.entities;
  }

  public void Heal(float value)
  {
    healthComponent.AffectHealth(value);
  }
}
