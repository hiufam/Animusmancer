using UnityEngine;

public class Wand : Weapon
{
  public override WeaponType WType => WeaponType.Wand;

  [Header("Wand Attributes")]
  public float lifeSteal = 0f;
  public float increasedPenetration = 0f;

  [Header("Wand Objects")]
  public MagicProjectile magicProjectilePrefab;

  public void Initialization(float increasedPenetration = 0f, float lifeSteal = 0f)
  {
    this.increasedPenetration = increasedPenetration;
    this.lifeSteal = lifeSteal;
  }

  public override void Use(Vector2? dir = null, float increasedDamage = 0, float increasedSanityDamage = 0)
  {
    base.Use(dir, increasedDamage, increasedSanityDamage);

    Vector2 spawnPos = projectileOrigin != null ? projectileOrigin.position : transform.position;
    MagicProjectile magicProjectile = Instantiate(magicProjectilePrefab, spawnPos, Quaternion.identity);
    
    if (dir != null)
    {
      magicProjectile.Initialize(dir.Value, increasedDamage, increasedSanityDamage, increasedPenetration);
      magicProjectile.OnImpact = MagicProjectileImpact;
    }
  }

  private void MagicProjectileImpact(GameObject _)
  {
    HealTower(lifeSteal);
  }

  private void HealTower(float healAmount = 0f)
  {
    Tower tower = TowerManager.Instance.tower;
    tower.Heal(healAmount);
  }
}
