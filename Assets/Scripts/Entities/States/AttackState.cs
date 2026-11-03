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

  public override void OnEnter()
  {
    if (!entity.gameObject.activeSelf) return;
    
    // Deal damage
    attackRoutine = entity.StartCoroutine(Attack());
  }

  public override void OnExist()
  {
    if (!entity.gameObject.activeSelf) return;
    if (attackRoutine != null)
    {
      entity.StopCoroutine(attackRoutine);
    }

    entity.ResetAttack();
  }

  private IEnumerator Attack()
  {
    float elapsedTime = entity.attackInterval - 0.01f;

    while (elapsedTime < entity.attackInterval)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= entity.attackInterval)
      {
        entity.Attack();
        
        if (entity.attackTarget)
        {
          Vector2 attackDir = entity.attackTarget.transform.position - entity.transform.position;
          FlipObject(attackDir);
        }
    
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

  private void FlipObject(Vector2 dir)
  {
    entity.gameObject.transform.localScale = new Vector3(dir.x > 0 ? -1 : 1, 1, 1);
  }
}
