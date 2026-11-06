using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyAddon", menuName = "Addons/FriendlyAddon")]
public class FriendlyAddon : Addon
{
  public override AddonTargetType AddonTargetType => AddonTargetType.Friendly;
}
