using UnityEngine;

public class Staff : Weapon
{
  [Header("Item")]
  public StaffProjectile staffProjectilePrefab;
  
  private EntityRoleComponent entityRoleComponent;

  public override WeaponType WType => WeaponType.Staff;

  private void Awake()
  {
    entityRoleComponent = GetComponent<EntityRoleComponent>();
  }

  public override void Use(Vector2? dir = null, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    base.Use(dir, increasedDamage, increasedSanityDamage);

    if (dir != null)
    {
      InitializeStaffProjectile(entityRoleComponent.type, dir.Value, increasedDamage, increasedSanityDamage);
    }

    EndUse();
  }

  public override void EndUse()
  {
    base.EndUse();
  }

  private void InitializeStaffProjectile(EntityType entityType, Vector2 direction, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    StaffProjectile staffProjectile = Instantiate(staffProjectilePrefab, projectileOrigin.position, Quaternion.identity);
    staffProjectile.Initialize(entityType, direction, increasedDamage, increasedSanityDamage);
  }
}
