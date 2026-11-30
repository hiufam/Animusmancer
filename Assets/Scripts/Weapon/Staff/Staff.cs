using UnityEngine;

public class Staff : Weapon
{
  [Header("Staff SFX")]
  public AudioClip shootAudio;

  [Header("Staff Item")]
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

    SoundFXManager.Instance.PlaySoundFXClip(shootAudio, transform, 0.25f, pitch: new(1f, 1.2f));
  }

  public override void EndUse()
  {
    base.EndUse();
  }

  private void InitializeStaffProjectile(EntityType entityType, Vector2 direction, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    // StaffProjectile staffProjectile = Instantiate(staffProjectilePrefab, projectileOrigin.position, Quaternion.identity);
    StaffProjectile staffProjectile = StaffProjectilesPool.Instance.pool.Get();
    
    staffProjectile.transform.position = projectileOrigin.position;
    staffProjectile.Initialize(entityType, direction, increasedDamage, increasedSanityDamage);
  }
}
