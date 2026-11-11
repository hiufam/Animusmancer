using UnityEngine;

[CreateAssetMenu(fileName = "EnemyArcherAddon", menuName = "Addons/EnemyArcherAddon")]
public class EnemyArcherAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Negative;
  public override AddonTargetType AddonTargetType => AddonTargetType.EnemyArcher;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsArcherSpawningEnabled();
  }
}
