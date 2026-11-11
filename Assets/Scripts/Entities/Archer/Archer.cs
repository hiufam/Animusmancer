using System;
using UnityEngine;

public class Archer : Entity
{
  [Header("Objects")]
  public GameObject hand;
  public GameObject elbow;

  public override RoleType RType => RoleType.Archer;

  protected override void Start()
  {
    base.Start();
    
    if (weapon)
    {
      weapon.SetOwner(gameObject, hand.transform);
    }
  }

  public override void Attack(Vector2? initDir, float increasedDamage, float increasedSanityDamage, Action OnEnd)
  {
    Vector2? value = PrepareWeapon(attackPosition);
    Vector2? predictedDir = value != null ? value : initDir; 

    RotateArm(predictedDir);

    weapon.Use(predictedDir, increasedDamage, increasedSanityDamage);
    weapon.OnEndUse = OnEnd;
  }

  public override void ResetAttack()
  {
    // knightArm.Reset();
    // elbow.transform.rotation = Quaternion.identity;
  }

  public override void StopAttack()
  {
    elbow.transform.rotation = Quaternion.identity;
  }

  public override void Destruct()
  {
    ArchersPool.Instance.pool.Release(this);

    if (EType == EntityType.Enemy)
    {
      ExperienceManager.Instance.GainExp(exp);
    }
  }
  public override AddonTargetType[] GetAddonTags()
  {
    AddonTargetType[] entityAddonTargetTypes =  base.GetAddonTags();
    AddonTargetType[] addonTargetTypes = new AddonTargetType[2];
    
    switch (EType)
    {
      case EntityType.Enemy:
        addonTargetTypes[0] = AddonTargetType.EnemyArcher;
        break;

      case EntityType.Friendly:
        addonTargetTypes[0] = AddonTargetType.FriendlyArcher;
        break;
    }

    addonTargetTypes[1] = entityAddonTargetTypes[0];
    
    return addonTargetTypes;
  }

    private void RotateArm(Vector2? initDir = null, float offset = -30f)
  {
    if (initDir == null && attackTarget == null) return;
    Vector2 dir = initDir != null ? initDir.Value : attackTarget.transform.position - elbow.transform.position;

    float angle = transform.localScale.x > 0 ? 
      Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg + offset + 180 : 
      Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - offset;
    elbow.transform.rotation = Quaternion.Euler(new Vector3(0, 0, angle));
  }

  private Vector2? PrepareWeapon(Vector2? attackPosition)
  {
    if (weapon.WType != WeaponType.Bow || attackPosition == null) return null;
    if (attackTarget != null && attackTarget.TryGetComponent(out Entity entity))
    {
      return ((Bow)weapon).Prepare(attackPosition.Value, predictedTime: 0.5f, entity);
    }
    else
    {
      return ((Bow)weapon).Prepare(attackPosition.Value);      
    }
  }
}
