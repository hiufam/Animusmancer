using UnityEngine;

public class StaffProjectile : Projectile
{
  [Header("Staff Attributes")]
  public float initalSpeed = 10f;

  [Header("Objects")]
  public SpriteRenderer spriteRenderer;
  public EntityRoleComponent entityRoleComponent;

  protected override void Start()
  {
    base.Start();

    OnImpact += Impact;
  }

  private void FixedUpdate()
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

    Rotate(direction);
  }

  private void Move(Vector2 direction)
  {
    transform.position = speed * Time.fixedDeltaTime * direction + (Vector2)transform.position; 
  }

  private void Rotate(Vector2 direction)
  {    
    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  public override void Hit(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out Border _))
    {
      Destroy(this.gameObject);
      return;
    }

    base.Hit(gameObject);
  }

  private void Impact(GameObject gameObject)
  {
    if (gameObject.TryGetComponent(out Entity entity))
    {
      Vector2 dir = (gameObject.transform.position - transform.position).normalized;
      entity.RecieveRagdollValues(dir);
    }
  }
}
