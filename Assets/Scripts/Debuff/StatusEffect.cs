
using System;
using System.Collections.Generic;
using UnityEngine;

public enum StatusEffectType
{
  Speed,
  WizardSanity,
}

public enum StatusEffectRole
{
  Buff,
  Debuff
}

[Serializable]
public struct EffectData
{
  public StatusEffectType statusEffectType;
  public StatusEffectRole role; 
  public bool stackable;
  public float value;
  public float duration;
}

[CreateAssetMenu(fileName = "Status Effect", menuName = "Effects/Status Effect")]
public class StatusEffect : ScriptableObject
{
  public EffectData data;

  public static float ApplySpeedEffect(float value, List<StatusEffect> speedEffects)
  {
    if (speedEffects == null || speedEffects.Count <= 0) return value;
    float maxValue = speedEffects[0].data.value;

    for (int i = 0; i < speedEffects.Count; i++)
    {
      StatusEffect speedEffect = speedEffects[i];
      if (speedEffect.data.value > maxValue)
      {
        maxValue = speedEffect.data.value;
      }
    }
    
    return value * maxValue;
  }

  public static float ApplyPercentageEffect(float value, StatusEffect statusEffect)
  {
    if (statusEffect == null) return value;    
    return value * statusEffect.data.value;
  }
}
