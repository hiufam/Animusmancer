using UnityEngine;

[CreateAssetMenu(fileName = "EnemyAddon", menuName = "Addons/EnemyAddon")]
public class EnemyAddon : Addon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.Enemy;
}
