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

  public override void Attack(Vector2? direction)
  {
    // RotateArm(predictedDir);

    if (direction == null || direction.Value == Vector2.zero) return;

    Vector2 attackDirection = direction.Value;

    UseWeapon(attackDirection);
  }

  public override void StopAttack()
  {
    elbow.transform.localRotation = Quaternion.identity;
  }

  public override void Destruct()
  {
    EnableRagdoll(ragdollDirection);
    DarkenSpritesColor();

    StartCoroutine(Delay(6f, () =>
    {
      WizardPool.Instance.pool.Release(this);
    }));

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