using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyAddon", menuName = "Addons/FriendlyAddon")]
public class FriendlyAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.Friendly;
}
