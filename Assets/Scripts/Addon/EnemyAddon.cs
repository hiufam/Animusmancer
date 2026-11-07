using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAddon", menuName = "Addons/EnemyAddon")]
public class EnemyAddon : EntityFloatAddon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.Enemy;
}
