using System;
using UnityEngine;

public class SanityComponent : MonoBehaviour
{
  public float maxSanity = 3;
  public float sanity = 3;
  public bool isInvulnerable = false;
  public bool isPanic = false;
  public bool affectSelfOnly = false;

  public Action OnNoSanity;
  public Action OnSanityGain;
  public Action<GameObject> OnSanityLose;
  public Action<GameObject, float> OnSanityChange;

  void Start()
  {
    sanity = maxSanity;
  }

  public float GetHealth()
  {
    return sanity;
  }

  public void ResetHealth()
  {
    isPanic = false;
    sanity = maxSanity;

    OnSanityChange?.Invoke(null, sanity);
  }

  public void SetHealth(float value, bool revive = false)
  {
    if (revive) 
      isPanic = false;

    sanity = value;

    OnSanityChange?.Invoke(null, sanity);
  }

  public void AffectHealth(float value, GameObject affectHealthSource = null, bool ignoreInvulnerbility = false)
  {
    if (affectSelfOnly && affectHealthSource && affectHealthSource != gameObject) return;
    if (!ignoreInvulnerbility && isInvulnerable && value < 0) return;

    float affectedValue = value;

    // Set sanity
    if (sanity >= 0)
    {
      if (affectedValue < 0) OnSanityLose?.Invoke(affectHealthSource);
      if (affectedValue > 0) OnSanityGain?.Invoke();
      
      sanity += affectedValue;
    }

    // Clam values
    if (sanity > maxSanity) sanity = maxSanity;
    if (sanity <= 0)
    {
      sanity = 0;

      if (!isPanic)
      {
        isPanic = true;
        OnNoSanity?.Invoke();
      }
    }

    OnSanityChange?.Invoke(affectHealthSource, sanity);
  }
}
