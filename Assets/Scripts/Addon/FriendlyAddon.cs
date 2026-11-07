using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyAddon", menuName = "Addons/FriendlyAddon")]
public class FriendlyAddon : EntityAddon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.Friendly;
}
