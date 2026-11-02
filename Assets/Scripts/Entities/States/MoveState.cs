using UnityEngine;

public class MoveState : State
{
  public Entity entity;

  private readonly SpriteRenderer spriteRenderer;
  private readonly Rigidbody2D rb;

  public MoveState(Entity entity)
  {
    this.entity = entity;

    spriteRenderer = entity.GetComponent<SpriteRenderer>();
    rb = entity.GetComponent<Rigidbody2D>();
  }

  public override void OnFixedUpdate()
  {
    Move(GetMoveDirection(entity.moveTarget.transform));
  }

  private void Move(Vector2 dir)
  {
    Vector2 targetPosition = rb.position + entity.speed * Time.fixedDeltaTime * dir.normalized;
    rb.MovePosition(targetPosition);

    spriteRenderer.flipX = dir.x > 0;
  }

  private Vector2 GetMoveDirection(Transform targetTransform)
  {
    return (targetTransform.position - entity.transform.position).normalized;
  }
}
