using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore;

public class WizardBuffArea : MonoBehaviour
{
  [Header("Objects")]
  public StatusEffect sanityBuff;
  public Wizard wizard;
  public GameObject auraPrefab;


  private List<Entity> buffedEntities = new();
  private Dictionary<Entity, GameObject> auraBookeep = new();

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Entity entity))
    {
      ApplyBuff(entity);
    }
  }

  private void OnTriggerExit2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Entity entity))
    {
      RemoveBuff(entity);
    }
  }

  private void ApplyBuff(Entity entity)
  {
    if (entity.EType == wizard.EType && !entity.HasStatusEffect(StatusEffectType.WizardSanity) && !buffedEntities.Contains(entity))
    {
      GameObject aura = Instantiate(auraPrefab, entity.feet.transform);      
      aura.transform.localPosition = Vector2.zero;

      entity.ApplyStatusEffect(sanityBuff);

      buffedEntities.Add(entity);
      auraBookeep.Add(entity, aura);
    }
  }

  private void RemoveBuff(Entity entity)
  {
    if (buffedEntities.Contains(entity))
    {
      entity.DispelStatusEffect(sanityBuff);
      
      if (auraBookeep.ContainsKey(entity))
      {
        Destroy(auraBookeep[entity]);
      }

      buffedEntities.Remove(entity);
      auraBookeep.Remove(entity);
    }
  }
}
