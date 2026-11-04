using UnityEngine;

public class Arrow : MonoBehaviour
{
  [Header("Attributes")]
  public float damage = 1f;

  [Header("Objects")]
  public ProjectileComponent projectileComponent;
  public EntityRoleComponent entityRoleComponent;

  public void Initialize(EntityType entityType, Vector2 direction, float strength, float angle)
  {
    projectileComponent.Initialize(direction, strength, angle);
    entityRoleComponent.ChangeRole(entityType);
  }

  public float GetDownForce()
  {
    return projectileComponent.downForce;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out HealthComponent healthComponent))
    {
      healthComponent.AffectHealth(-damage);
      Destroy(gameObject);
    }
  }
}
