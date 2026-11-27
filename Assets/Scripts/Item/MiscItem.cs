using UnityEngine;

public enum MiscItemType
{
  Refresh,
  FriendlyHealthGain,
}

[CreateAssetMenu(fileName = "MiscItem", menuName = "Items/MiscItem")]
public class MiscItem : Item
{
  public override ItemType IType => ItemType.Misc;
  public MiscItemType MItype;
  public float value;

  public override string GetTypeString()
  {
    return IType.ToString() + "_" + MItype.ToString();
  }
}
