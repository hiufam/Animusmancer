using System.Collections;
using System.Collections.Generic;
using System.Linq;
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

  public void RemoveStatusEffect(StatusEffect statusEffect)
  {
    if (statusEffect && statusEffects.Contains(statusEffect))
    {
      statusEffects.Remove(statusEffect);
    }
  }

  public List<StatusEffect> GetStatusEffects(StatusEffectType type)
  {
    return statusEffects.Where(d => d.data.statusEffectType == type).ToList();
  }

  private IEnumerator StatusEffectDecay(float lifeTime, StatusEffect statusEffect)
  {
    yield return new WaitForSeconds(lifeTime);
    RemoveStatusEffect(statusEffect);
  }
}
