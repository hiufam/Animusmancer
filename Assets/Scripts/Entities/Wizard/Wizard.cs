using System;
using UnityEngine;

public class Wizard : Entity
{
  [Header("Objects")]
  public GameObject hand;
  public GameObject elbow;

  public override RoleType RType => RoleType.Wizard;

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
    // RotateArm(predictedDir);

    // Ignore increase damage for now
    weapon.Use(initDir, increasedDamage: 0, increasedSanityDamage);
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
    WizardPool.Instance.pool.Release(this);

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
        addonTargetTypes[0] = AddonTargetType.EnemyWizard;
        break;

      case EntityType.Friendly:
        addonTargetTypes[0] = AddonTargetType.FriendlyWizard;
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
}