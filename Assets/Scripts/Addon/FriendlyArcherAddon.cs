using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyArcherAddon", menuName = "Addons/FriendlyArcherAddon")]
public class FriendlyArcherAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyArcher;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsArcherSpawningEnabled();
  }
}
