
using System;
using System.Collections.Generic;
using UnityEngine;

public enum DebuffType
{
  Speed,
}

[Serializable]
public struct DebuffData
{
  public DebuffType debuffType;
  public bool stackable;
  public float value;
  public float duration;
}

[CreateAssetMenu(fileName = "Debuff", menuName = "Debuffs/Debuff")]
public class Debuff : ScriptableObject
{
  public DebuffData data;

  public static float ApplySpeedDebuff(float value, List<Debuff> speedDebuffs)
  {
    if (speedDebuffs == null || speedDebuffs.Count <= 0) return value;
    float maxValue = speedDebuffs[0].data.value;

    for (int i = 0; i < speedDebuffs.Count; i++)
    {
      Debuff speedDebuff = speedDebuffs[i];
      if (speedDebuff.data.value > maxValue)
      {
        maxValue = speedDebuff.data.value;
      }
    }
    
    return value * maxValue;
  }
}
