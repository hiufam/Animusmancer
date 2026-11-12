using UnityEngine;

[CreateAssetMenu(fileName = "EnemyWizardAddon", menuName = "Addons/EnemyWizardAddon")]
public class EnemyWizardAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Negative;
  public override AddonTargetType AddonTargetType => AddonTargetType.EnemyWizard;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsWizardSpawningEnabled();
  }
}
