using UnityEngine;


public enum ItemType
{
  Player,
  Tower,
  Entity,
  Misc,
}

public abstract class Item : ScriptableObject
{
  public abstract ItemType IType { get; }
}
