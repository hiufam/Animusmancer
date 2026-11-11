using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyKnightAddon", menuName = "Addons/FriendlyKnightAddon")]
public class FriendlyKnightAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyKnight;
  public List<KnightFloatModifer> knightFloatModifers;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsKnightSpawningEnabled();
  }
}
