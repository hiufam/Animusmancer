using System;
using UnityEngine;

public class SanityComponent : MonoBehaviour
{
  public float maxSanity = 3;
  public float sanity = 3;
  public bool isInvulnerable = false;
  public bool isPanic = false;
  public bool affectSelfOnly = false;

  public Func<float, float> ModifyAffectedValue;

  public Action OnNoSanity;
  public Action OnSanityGain;
  public Action OnSanityReset;
  public Action<GameObject> OnSanityLose;
  public Action<GameObject, float> OnSanityChange;

  void Start()
  {
    sanity = maxSanity;
  }

  public float GetSanity()
  {
    return sanity;
  }

  public void ResetSanity()
  {
    isPanic = false;
    sanity = maxSanity;

    OnSanityReset?.Invoke();
  }

  public void SetMaxSanity(float value, bool revive = false, bool refillSanity = true)
  {
    if (refillSanity)
    {
      SetSanity(Mathf.Max(value, sanity), revive);
    }
    else
    {
      SetSanity(Mathf.Min(value, sanity), revive);      
    }

    maxSanity = value;
  }

  public void SetSanity(float value, bool revive = false)
  {
    if (revive) 
      isPanic = false;

    sanity = value;

    OnSanityChange?.Invoke(null, sanity);
  }

  public void AffectSanity(float value, GameObject affectSanitySource = null, bool ignoreInvulnerbility = false, Action NoSanity = null)
  {
    if (affectSelfOnly && affectSanitySource && affectSanitySource != gameObject) return;
    if (!ignoreInvulnerbility && isInvulnerable && value < 0) return;

    float affectedValue = ModifyAffectedValue != null ? ModifyAffectedValue.Invoke(value) : value;

    // Set sanity
    if (sanity >= 0)
    {
      if (affectedValue < 0) OnSanityLose?.Invoke(affectSanitySource);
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
        NoSanity?.Invoke();
      }
    }

    OnSanityChange?.Invoke(affectSanitySource, sanity);
  }
}
