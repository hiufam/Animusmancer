using UnityEngine;

public class MoveState : State
{
  public Entity entity;

  public MoveState(Entity entity)
  {
    this.entity = entity;
  }

  public override void OnFixedUpdate()
  {
    Move(GetMoveDirection(entity.target.transform));
  }

  private void Move(Vector2 dir)
  {
    Vector2 targetPosition = entity.rb.position + entity.speed * Time.fixedDeltaTime * dir.normalized;
    entity.rb.MovePosition(targetPosition);
  }

  private Vector2 GetMoveDirection(Transform targetTransform)
  {
    return (targetTransform.position - entity.transform.position).normalized;
  }
}
