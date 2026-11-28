using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyWizardAddon", menuName = "Addons/EnemyWizardAddon")]
public class EnemyWizardAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Negative;
  public override AddonTargetType AddonTargetType => AddonTargetType.EnemyWizard;
  public List<WizardFloatModifer> wizardFloatModifers;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsWizardSpawningEnabled();
  }

  public override string GetTypeString(string append = null)
  {
    string appendStr = ""; 
    wizardFloatModifers.ForEach(mod =>
    {
      appendStr += "_" + mod.type.ToString();
    });

    if (append != null)
    {
      appendStr += append;
    }

    return base.GetTypeString(appendStr);
  }
}
