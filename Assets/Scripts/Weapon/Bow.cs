using UnityEngine;

public class Bow : Weapon
{
  [Header("Attributes")]
  public float strength = 10f;
  public float angle = Mathf.PI / 4;

  [Header("Item")]
  public Arrow arrowPrefab;

  [Header("Reading")]
  public float aimDistance = 0f;
  
  private EntityRoleComponent entityRoleComponent;

  public override WeaponType WType => WeaponType.Bow;

  private void Awake()
  {
    entityRoleComponent = GetComponent<EntityRoleComponent>();
  }

  public override void Use(Vector2? dir = null)
  {
    base.Use(dir);

    if (dir != null)
    {
      InitializeArrow(entityRoleComponent.type, dir.Value, strength, angle);
    }

    EndUse();
  }

  public override void EndUse()
  {
    base.EndUse();
  }

  public void Prepare(float aimDistance)
  {
    this.aimDistance = aimDistance;

    // Prepare force
    strength = Mathf.Sqrt(aimDistance * arrowPrefab.GetDownForce() / Mathf.Sin(2 * angle));
  }

  private void InitializeArrow(EntityType entityType, Vector2 direction, float strength, float angle)
  {
    Arrow arrow = Instantiate(arrowPrefab, transform.position, Quaternion.identity);
    arrow.Initialize(entityType, direction, strength, angle);
  }
}
