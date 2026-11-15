using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem.Interactions;

public class MoveState : State
{
  public Entity entity;

  private bool isStopMoving = false;
  private float deltaPositionX = 0f;
  private float deltaPositionY = 0f;
  private float idleThreshold = 0.005f;
  private Vector2 prevPosition;
  private readonly SpriteRenderer spriteRenderer;
  private readonly Rigidbody2D rb;
  private Coroutine findMoveTargetRoutine;

  public MoveState(Entity entity)
  {
    this.entity = entity;

    prevPosition = entity.transform.position;
    spriteRenderer = entity.GetComponent<SpriteRenderer>();
    rb = entity.GetComponent<Rigidbody2D>();
  }


  public override void OnEnter()
  {
    if (!entity.gameObject.activeSelf) return;
    findMoveTargetRoutine = entity.StartCoroutine(FindMoveTarget());

    isStopMoving = false;
    entity.PlayMoveAnimation();
  }

  public override void OnExist()
  {
    if (!entity.gameObject.activeSelf) return;
    if (findMoveTargetRoutine != null)
    {
      entity.StopCoroutine(findMoveTargetRoutine);
    }

    entity.SetMoveTarget(null);
    entity.moveVector = Vector2.zero;
  }

  public override void OnFixedUpdate()
  {
    if (entity.isBinded) return;
    
    if (entity.attackTarget != null)
    {
      stateContext.TransitionTo(entity.attackState);
      return;
    }

    if (entity.moveTarget == null || !entity.moveTarget.activeSelf)
    {
      stateContext.TransitionTo(entity.idleState);
      return;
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

    entity.moveVector = entity.GetSpeed() * dir.normalized;
    Vector2 targetPosition = rb.position + entity.moveVector * Time.fixedDeltaTime;
    rb.MovePosition(targetPosition);

    // rb.linearVelocity = dir.normalized * entity.speed;

    Vector2 currentPosition = entity.transform.position;
    deltaPositionX = Mathf.Abs(currentPosition.x - prevPosition.x);
    deltaPositionY = Mathf.Abs(currentPosition.y - prevPosition.y);

    isStopMoving = (deltaPositionX < idleThreshold) && (deltaPositionY < idleThreshold);

    if (isStopMoving)
    {
      if (entity.currentAnimation == Entity.MoveHash)
      {
        entity.PlayIdleAnimation();
      }
    }
    else
    {
      if (entity.currentAnimation == Entity.IdleHash)
      {
        entity.PlayMoveAnimation();
      }
    }


    prevPosition = entity.transform.position;
    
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
        GameObject moveTarget = entity.FindMoveTarget();
        entity.SetMoveTarget(moveTarget);

        elapsedTime = 0f;
      }

      yield return null;
    }
  }
}
