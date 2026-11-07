using System;
using System.Collections.Generic;
using UnityEngine;

public enum AddonType
{
  Entity,
}

public enum AddonTargetType
{
  Player,
  Enemy,
  Friendly,
  EnemyKnight,
  FriendlyKnight,
  EnemyArcher,
  FriendlyArcher,
}

public enum FloatAddonModifyType
{
  Health,
  Sanity,
  AttackSpeed,
  Speed,
  Damage,
  SanityDamage,
}

public enum KnightFloatAddonModifyType
{
  leaderChance,
}

[Serializable]
public struct FloatModifer
{
  public FloatAddonModifyType type;
  public float value;
}

[Serializable]
public struct KnightFloatModifer
{
  public KnightFloatAddonModifyType type;
  public float value;
}

public abstract class Addon : ScriptableObject
{
  public abstract AddonType AddonType { get; }
  public abstract AddonTargetType AddonTargetType { get; }
  public int tier;
}
