using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyBomberAddon", menuName = "Addons/EnemyBomberAddon")]
public class EnemyBomberAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Negative;
  public override AddonTargetType AddonTargetType => AddonTargetType.EnemyBomber;
  public List<BomberFloatModifer> bomberFloatModifers;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsBomberSpawningEnabled();
  }
}
