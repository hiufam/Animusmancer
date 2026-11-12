using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyBomberAddon", menuName = "Addons/FriendlyBomberAddon")]
public class FriendlyBomberAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyBomber;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsBomberSpawningEnabled();
  }
}
