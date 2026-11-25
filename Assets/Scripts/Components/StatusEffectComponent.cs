using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class StatusEffectComponent : MonoBehaviour
{
  public List<StatusEffect> statusEffects = new();

  public void AddStatusEffect(StatusEffect statusEffect)
  {
    if (!statusEffects.Contains(statusEffect))
    {
      statusEffects.Add(statusEffect);
      StartCoroutine(StatusEffectDecay(statusEffect.data.duration, statusEffect));
    }
    else if (statusEffect.data.stackable)
    {
      statusEffects.Add(statusEffect);
      StartCoroutine(StatusEffectDecay(statusEffect.data.duration, statusEffect));
    }
  }
  
  public void RemoveAllStatusEffect()
  {
    statusEffects = new();
  }

  public void RemoveStatusEffect(StatusEffect statusEffect, bool removeAll = false)
  {
    if (statusEffect && statusEffects.Contains(statusEffect))
    {
      if (removeAll)
      {
        statusEffects.RemoveAll((s) => s.data.statusEffectType == statusEffect.data.statusEffectType);        
      }
      else
      {
        statusEffects.Remove(statusEffect);
      }
    }
  }

  public bool ContainStatusEffect(StatusEffectType type)
  {
    return statusEffects.Find((s) => s.data.statusEffectType == type);    
  }

  public StatusEffect GetStatusEffect(StatusEffectType type)
  {
    return statusEffects.Find((s) => s.data.statusEffectType == type);    
  }

  public List<StatusEffect> GetStatusEffects(StatusEffectType type)
  {
    return statusEffects.Where(d => d.data.statusEffectType == type).ToList();
  }

  private IEnumerator StatusEffectDecay(float lifeTime, StatusEffect statusEffect)
  {
    if (lifeTime == 0) yield break;
    yield return new WaitForSeconds(lifeTime);
    RemoveStatusEffect(statusEffect);
  }
}
