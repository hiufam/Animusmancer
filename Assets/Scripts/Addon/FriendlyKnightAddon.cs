using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyKnightAddon", menuName = "Addons/FriendlyKnightAddon")]
public class FriendlyKnightAddon : EnemyAddon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyKnight;
  public List<KnightFloatModifer> knightFloatModifers;
}
