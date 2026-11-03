using System.Collections;
using UnityEngine;

public class AttackState : State
{
  public Entity entity;

  private HealthComponent targetHealthComponet;

  private Coroutine attackRoutine;

  public AttackState(Entity entity)
  {
    this.entity = entity;
  }

  public override void OnEnter()
  {
    attackRoutine = entity.StartCoroutine(Attack());
  }

  public override void OnExist()
  {
    if (attackRoutine != null)
    {
      entity.StopCoroutine(attackRoutine);
    }

    targetHealthComponet = null;
  }

  private IEnumerator Attack()
  {
    float elapsedTime = 0f;

    while (elapsedTime < entity.attackInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= entity.attackInterval)
      {
        // Deal damage
        if (!targetHealthComponet && entity.attackTarget && entity.attackTarget.TryGetComponent(out HealthComponent healthComponent))
        {
          targetHealthComponet = healthComponent;
        }

        DealDamage(targetHealthComponet, entity.damage);
        elapsedTime = 0f;
      }

      yield return null;
    }
  }

  private void DealDamage(HealthComponent healthComponent, float damage)
  {
    if (healthComponent == null) return;
    healthComponent.AffectHealth(-damage);
  }
}
