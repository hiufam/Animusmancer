using System.Collections;
using UnityEngine;

public class AttackState : State
{
  public Entity entity;
  private Coroutine attackRoutine;

  public AttackState(Entity entity)
  {
    this.entity = entity;
  }

  private Vector2 attackDir;

  public override void OnEnter()
  {
    if (!entity.gameObject.activeSelf) return;    
    attackRoutine = entity.StartCoroutine(Attack());
  }

  public override void OnExist()
  {
    if (!entity.gameObject.activeSelf) return;

    if (attackRoutine != null)
    {
      entity.StopCoroutine(attackRoutine);
    }

    entity.SetAttackTarget(null);
  }

  public override void OnUpdate()
  {
    base.OnUpdate();

    if (entity.attackTarget)
    {
      Transform targetTransform = entity.attackTarget.transform;

      attackDir = (targetTransform.position - entity.transform.position).normalized;
      entity.SetAttackPosition(targetTransform.position); 
    }
  }

  private IEnumerator Attack()
  {
    float elapsedTime = 0f;
    float currentAttackSpeed = entity.GetAttackSpeed();

    while (elapsedTime < currentAttackSpeed)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= currentAttackSpeed)
      {
        FlipObject(attackDir);
        entity.Attack(attackDir, entity.damageIncrease, entity.sanityDamageIncrease, OnEnd: EndAttack);

        currentAttackSpeed = entity.GetAttackSpeed();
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

  private void EndAttack()
  {
    entity.ResetAttack();

    if (entity.attackTarget == null)
    {
      entity.SetAttackPosition(null);
      entity.StopAttack();

      stateContext.TransitionTo(entity.idleState);
    }
  }

  private void FlipObject(Vector2 dir)
  {
    entity.gameObject.transform.localScale = new Vector3(dir.x > 0 ? -1 : 1, 1, 1);
  }
}
