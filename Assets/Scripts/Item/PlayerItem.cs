using UnityEngine;

public enum PlayerItemType
{
  AttackSpeed,
  SanityDamage,
  Penetration,
  LifeSteal,
}

[CreateAssetMenu(fileName = "PlayerItem", menuName = "Items/PlayerItem")]
public class PlayerItem : Item
{
  public override ItemType IType => ItemType.Player;
  public PlayerItemType PItype;
  public float value;
}
