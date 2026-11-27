using UnityEngine;

public enum WandItemType
{
  AttackSpeed,
  SanityDamage,
  Penetration,
  LifeSteal,
}

[CreateAssetMenu(fileName = "WandItem", menuName = "Items/WandItem")]
public class WandItem : Item
{
  public override ItemType IType => ItemType.Wand;
  public WandItemType PItype;
  public float value;

  public override string GetTypeString()
  {
    return IType.ToString() + "_" + PItype.ToString();
  }
}
