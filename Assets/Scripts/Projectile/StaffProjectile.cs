using UnityEngine;

public class StaffProjectile : Projectile
{
  [Header("Staff Attributes")]
  public float initalSpeed = 10f;

  [Header("Objects")]
  public SpriteRenderer spriteRenderer;
  public EntityRoleComponent entityRoleComponent;

  public void FixedUpdate()
  {
    Move(direction);
  }

  public void Initialize(EntityType entityType, Vector2 direction, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    this.direction = direction;
    this.speed = initalSpeed;
    this.increasedDamage = increasedDamage;
    this.increasedSanityDamage = increasedSanityDamage;

    entityRoleComponent.ChangeRole(entityType);
  }

  private void Move(Vector2 direction)
  {
    transform.position = speed * Time.fixedDeltaTime * direction + (Vector2)transform.position; 
  }
}
