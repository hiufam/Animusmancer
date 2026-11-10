using UnityEngine;

public class MagicProjectile : Projectile
{
  [Header("Magic Attributes")]
  public float initalSpeed = 10f;

  public void FixedUpdate()
  {
    Move(direction);
  }

  public void Init(Vector2 direction)
  {
    this.direction = direction;
    this.speed = initalSpeed;
  }

  private void Move(Vector2 direction)
  {
    transform.position = speed * Time.fixedDeltaTime * direction + (Vector2)transform.position; 
  }
}
