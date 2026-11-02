using System.Collections;
using UnityEngine;

public class AttackState : State
{
  public Entity entity;

  private GameObject target;
  private HealthComponent targetHealthComponet;

  private Coroutine attackRoutine;

  public AttackState(Entity entity)
  {
    this.entity = entity;
  }

  public override void OnEnter()
  {
    target = entity.attackRange.target;

    entity.attackTarget = target;
  
    if (target.TryGetComponent(out HealthComponent healthComponent))
    {
      targetHealthComponet = healthComponent;
    }

    attackRoutine = entity.StartCoroutine(Attack());
  }

  public override void OnExist()
  {
    if (attackRoutine != null)
    {
      entity.StopCoroutine(attackRoutine);
    }

    target = null;
    targetHealthComponet = null;

    entity.attackTarget = null;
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
        DealDamage(targetHealthComponet, entity.damage);
        elapsedTime = 0f;
      }

      yield return null;
    }
  }

  private void DealDamage(HealthComponent healthComponent, float damage)
  {
    if (targetHealthComponet == null) return;
    healthComponent.AffectHealth(-damage);
  }
}
