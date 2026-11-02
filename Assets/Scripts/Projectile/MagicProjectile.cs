using UnityEngine;

public class MagicProjectile : Projectile
{
  [Header("Attributes")]
  public float speed = 10f;
  public Vector2 dir = Vector2.zero;

  public void FixedUpdate()
  {
    Move(dir);
  }

  public void Init(Vector2 dir)
  {
    this.dir = dir;
  }

  private void Move(Vector2 dir)
  {
    transform.position = speed * Time.fixedDeltaTime * dir + (Vector2)transform.position; 
  }
}