using UnityEngine;

public enum TowerItemType
{
  Health,
  Heal,
  SauronEye,
  SlimeGuy,
}

[CreateAssetMenu(fileName = "TowerItem", menuName = "Items/TowerItem")]
public class TowerItem : Item
{
  public override ItemType IType => ItemType.Tower;
  public TowerItemType TItype;
  public float value;

  public override string GetTypeString()
  {
    return IType.ToString() + "_" + TItype.ToString();
  }
}
