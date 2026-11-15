using System.Collections;
using UnityEngine;

public class IdleState : State
{
  public Entity entity;

  private Coroutine findMoveTargetRoutine;

  public IdleState(Entity entity)
  {
    this.entity = entity;
  }

  public override void OnEnter()
  {
    if (!entity.gameObject.activeSelf) return;
    findMoveTargetRoutine = entity.StartCoroutine(FindMoveTarget());

    entity.PlayIdleAnimation();
  }

  public override void OnExist()
  {
    if (!entity.gameObject.activeSelf) return;
    if (findMoveTargetRoutine != null)
    {
      entity.StopCoroutine(findMoveTargetRoutine);
    }
  }

  public override void OnFixedUpdate()
  {
    if (!entity.gameObject.activeSelf) return;
    if (entity.moveTarget != null)
    {
      stateContext.TransitionTo(entity.moveState);
      return;
    }
  }

  private IEnumerator FindMoveTarget()
  {
    float elapsedTime = 0f;

    while (elapsedTime < entity.findEnemyInterval)
    {
      elapsedTime += Time.deltaTime;
      if (elapsedTime >= entity.findEnemyInterval)
      {
        GameObject moveTarget = entity.FindMoveTarget();
        entity.SetMoveTarget(moveTarget);

        elapsedTime = 0f;
      }

      yield return null;
    }
  }
}
