using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyKnightAddon", menuName = "Addons/EnemyKnightAddon")]
public class EnemyKnightAddon : EnemyAddon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.EnemyKnight;
  public List<KnightFloatModifer> knightFloatModifers;

}
