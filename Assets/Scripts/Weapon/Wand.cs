using UnityEngine;

public class Wand : Weapon
{
  public override WeaponType WType => WeaponType.Wand;

  [Header("Objects")]
  public MagicProjectile magicProjectilePrefab;

  public override void Use(Vector2? dir = null, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    base.Use(dir, increasedDamage, increasedSanityDamage);

    Vector2 spawnPos = projectileOrigin != null ? projectileOrigin.position : transform.position;
    MagicProjectile magicProjectile = Instantiate(magicProjectilePrefab, spawnPos, Quaternion.identity);
    
    if (dir != null)
    {
      magicProjectile.Init(dir.Value);    
    }
  }
}
