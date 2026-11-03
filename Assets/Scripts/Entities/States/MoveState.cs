using System.Collections;
using UnityEngine;

public class MoveState : State
{
  public Entity entity;

  private readonly SpriteRenderer spriteRenderer;
  private readonly Rigidbody2D rb;

  private Coroutine findMoveTargetRoutine;

  public MoveState(Entity entity)
  {
    this.entity = entity;

    spriteRenderer = entity.GetComponent<SpriteRenderer>();
    rb = entity.GetComponent<Rigidbody2D>();
  }


  public override void OnEnter()
  {
    findMoveTargetRoutine = entity.StartCoroutine(FindMoveTarget());
  }

  public override void OnExist()
  {
    if (findMoveTargetRoutine != null)
    {
      entity.StopCoroutine(findMoveTargetRoutine);
    }
  }

  public override void OnFixedUpdate()
  {
    if (entity.moveTarget == null || !entity.moveTarget.activeSelf)
    {
      stateContext.TransitionTo(entity.idleState);
    }
    Move(GetMoveDirection(entity.moveTarget.transform));
  }

  private void Move(Vector2 dir, bool moveToOpposite = true)
  {
    if (moveToOpposite && entity.moveTarget.layer == entity.gameObject.layer)
    {
      entity.SetMoveTarget(null);
      stateContext.TransitionTo(entity.idleState);
      return;
    } 

    // Vector2 targetPosition = rb.position + entity.speed * Time.fixedDeltaTime * dir.normalized;
    // rb.MovePosition(targetPosition);

    rb.linearVelocity = dir.normalized * entity.speed;

    FlipObject(dir);
  }

  private Vector2 GetMoveDirection(Transform targetTransform)
  {
    return (targetTransform.position - entity.transform.position).normalized;
  }

  private void FlipObject(Vector2 dir)
  {
    entity.gameObject.transform.localScale = new Vector3(dir.x > 0 ? -1 : 1, 1, 1);
  }

  private IEnumerator FindMoveTarget()
  {
    float elapsedTime = 0f;

    while (elapsedTime < entity.findEnemyInterval)
    {
      elapsedTime += Time.deltaTime;
      if (elapsedTime >= entity.findEnemyInterval)
      {
        entity.FindMoveTarget();
      }

      yield return null;
    }
  }
}
