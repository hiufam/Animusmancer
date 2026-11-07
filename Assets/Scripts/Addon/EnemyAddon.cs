using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAddon", menuName = "Addons/EnemyAddon")]
public class EnemyAddon : EntityAddon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.Enemy;
}
