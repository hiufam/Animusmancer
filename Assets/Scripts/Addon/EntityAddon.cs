using System;
using System.Collections.Generic;

public enum EntityFloatAddonModifyType
{
  HealthIncrease,
  SanityIncrease,
  AttackSpeedIncrease,
  SpeedIncrease,
  DamageIncrease,
  SanityDamageIncrease,
}

[Serializable]
public struct EntityFloatModifer
{
  public EntityFloatAddonModifyType type;
  public float value;
}


public enum KnightFloatAddonModifyType
{
  leaderChance,
}

public enum BomberFloatAddonModifyType
{
  leaderChance,
}

public enum WizardFloatAddonModifyType
{
  leaderChance,
}

[Serializable]
public struct KnightFloatModifer
{
  public KnightFloatAddonModifyType type;
  public float value;
}

[Serializable]
public struct BomberFloatModifer
{
  public BomberFloatAddonModifyType type;
  public float value;
}

[Serializable]
public struct WizardFloatModifer
{
  public WizardFloatAddonModifyType type;
  public float value;
}

public abstract class EntityFloatAddon : Addon
{
  public override AddonType AddonType => AddonType.EntityFloat;
  public List<EntityFloatModifer> entityFloatModifers;
}
