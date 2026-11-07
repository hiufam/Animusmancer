using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyKnightAddon", menuName = "Addons/EnemyKnightAddon")]
public class EnemyKnightAddon : EntityAddon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.EnemyKnight;
  public List<KnightFloatModifer> knightFloatModifers;

}
