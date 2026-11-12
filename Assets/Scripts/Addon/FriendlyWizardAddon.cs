using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyWizardAddon", menuName = "Addons/FriendlyWizardAddon")]
public class FriendlyWizardAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyWizard;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsWizardSpawningEnabled();
  }
}
