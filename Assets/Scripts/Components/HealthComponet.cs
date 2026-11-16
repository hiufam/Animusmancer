using System;
using UnityEngine;

public class HealthComponent : MonoBehaviour
{
  public float maxHealth = 3;
  public float health = 3;
  public bool isInvulnerable = false;
  public bool isDead = false;
  public bool affectSelfOnly = false;
  public bool IsFullHealth => health >= maxHealth;

  public Action OnNoHealth;
  public Action OnHealthGain;
  public Action OnHealthReset;
  public Action<GameObject> OnHealthLose;
  public Action<GameObject, float> OnHealthChange;

  void Start()
  {
    health = maxHealth;
  }

  public float GetHealth()
  {
    return health;
  }

  public void ResetHealth()
  {
    isDead = false;
    health = maxHealth;

    OnHealthReset?.Invoke();
  }

  public void SetMaxHealth(float value, bool revive = false, bool refillHealth = true)
  {
    if (refillHealth)
    {
      SetHealth(Mathf.Max(value, health), revive);
    }
    else
    {
      SetHealth(Mathf.Min(value, health), revive);      
    }

    maxHealth = value;
  }

  public void SetHealth(float value, bool revive = false)
  {
    if (revive) 
      isDead = false;

    health = value;
  }

  public void AffectHealth(float value, GameObject affectHealthSource = null, bool ignoreInvulnerbility = false)
  {
    if (affectSelfOnly && affectHealthSource && affectHealthSource != gameObject) return;
    if (!ignoreInvulnerbility && isInvulnerable && value < 0) return;

    float affectedValue = value;

    // Set health
    if (health >= 0)
    {
      if (affectedValue < 0) OnHealthLose?.Invoke(affectHealthSource);
      if (affectedValue > 0) OnHealthGain?.Invoke();
      
      health += affectedValue;
    }

    // Clam values
    if (health > maxHealth) health = maxHealth;
    if (health <= 0)
    {
      health = 0;

      if (!isDead)
      {
        isDead = true;
        OnNoHealth?.Invoke();
      }
    }

    OnHealthChange?.Invoke(affectHealthSource, health);
  }
}
