using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct WizardOriginalAttributes
{
  public float leaderChanceIncrease;
}

public class Wizard : Entity
{
  [Header("Wizard Attributes")]
  public float baseLeaderChance = 0.02f;
  public WizardOriginalAttributes wizardOriginalAttributes;

  [Header("Wizard Objects")]
  public GameObject leaderAccessory;
  public GameObject hand;
  public GameObject elbow;
  public WizardBuffArea wizardBuffArea;

  [Header("Wizard Reading")]
  public bool isLeader;
  public float leaderChanceIncrease = 0.1f;
  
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
    base.Destruct();

    wizardBuffArea.gameObject.SetActive(false);

    StartCoroutine(Delay(6f, () =>
    {
      WizardPool.Instance.pool.Release(this);
    }));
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



  public override void InitializeAttributes()
  {
    base.InitializeAttributes();

    leaderChanceIncrease = wizardOriginalAttributes.leaderChanceIncrease;
  }

  public override void InitializeAddons(Addon[] addons)
  {
    base.InitializeAddons(addons);
    
    if (addons == null) return;
    for (int i = 0; i < addons.Length; i++)
    {
      Addon addon = addons[i];

      List<WizardFloatModifer> wizardFloatModifers = new();
      if (addon.AddonTargetType == AddonTargetType.EnemyWizard && EType == EntityType.Enemy)
      {
        wizardFloatModifers = ((EnemyWizardAddon)addon).wizardFloatModifers;
      }
      if (addon.AddonTargetType == AddonTargetType.FriendlyWizard && EType == EntityType.Friendly)
      {
        wizardFloatModifers = ((FriendlyWizardAddon)addon).wizardFloatModifers;
      }
    
      wizardFloatModifers.ForEach((modier) =>
      {
        switch (modier.type)
        {
          case WizardFloatAddonModifyType.leaderChance:
            leaderChanceIncrease += modier.value;
            break;
        }
      });
    }

    CheckLeader();
  }

  public override void InitializeComponentsAttributes()
  {
    healthComponent.SetMaxHealth((int)(GetHealth() * (isLeader ? 2f : 1f)), refillHealth: false);
    sanityComponent.SetMaxSanity((int)(GetSanity() * (isLeader ? 2.5f : 1f)), refillSanity: true);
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

  private void CheckLeader()
  {
    if (EType == EntityType.Enemy)
    {
      isLeader = UnityEngine.Random.value < (baseLeaderChance + leaderChanceIncrease);
    }
    else
    {
      isLeader = false;
    }

    wizardBuffArea.gameObject.SetActive(isLeader);
    leaderAccessory.SetActive(isLeader);
  }
}
