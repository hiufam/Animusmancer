using TMPro;
using UnityEngine;

public class TowerManager : MonoBehaviour
{
  [Header("Attributes")]
  public Tower tower;

  [Header("UI")]
  public TextMeshProUGUI healthDisplay;

  public static TowerManager Instance {get; private set;}

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    ObserveHealth(tower, healthDisplay);
  }

  private void ObserveHealth(Tower tower, TextMeshProUGUI healthText)
  {
    if (tower.TryGetComponent(out HealthComponent healthComponent))
    {
      healthText.SetText("{0}", healthComponent.maxHealth);
      healthComponent.OnHealthChange += (_, value) =>
      {
        healthText.SetText("{0}", (int)value);
      };
    }
  }
}
