using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class DebuffComponent : MonoBehaviour
{
  public List<Debuff> debuffs = new();

  public void AddDebuff(Debuff debuff)
  {
    if (!debuffs.Contains(debuff))
    {
      debuffs.Add(debuff);
      StartCoroutine(DebuffDecay(debuff.data.duration, debuff));
    }
    else if (debuff.data.stackable)
    {
      debuffs.Add(debuff);
      StartCoroutine(DebuffDecay(debuff.data.duration, debuff));
    }
  }
  
  public void RemoveAllDebuff()
  {
    debuffs = new();
  }

  public void RemoveDebuff(Debuff debuff)
  {
    if (debuff && debuffs.Contains(debuff))
    {
      debuffs.Remove(debuff);
    }
  }

  public List<Debuff> GetDebuffs(DebuffType type)
  {
    return debuffs.Where(d => d.data.debuffType == type).ToList();
  }

  private IEnumerator DebuffDecay(float lifeTime, Debuff debuff)
  {
    yield return new WaitForSeconds(lifeTime);
    RemoveDebuff(debuff);
  }
}
