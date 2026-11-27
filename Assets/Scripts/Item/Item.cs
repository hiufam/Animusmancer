using UnityEngine;


public enum ItemType
{
  Wand,
  Tower,
  Entity,
  Misc,
}

public abstract class Item : ScriptableObject
{
  public Sprite icon;
  public abstract ItemType IType { get; }
  public abstract string GetTypeString();
}
