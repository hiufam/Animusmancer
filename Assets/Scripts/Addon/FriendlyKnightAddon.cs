using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyKnightAddon", menuName = "Addons/FriendlyKnightAddon")]
public class FriendlyKnightAddon : EntityAddon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyKnight;
  public List<KnightFloatModifer> knightFloatModifers;
}
