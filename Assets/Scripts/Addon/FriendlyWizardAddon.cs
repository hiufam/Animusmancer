using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyWizardAddon", menuName = "Addons/FriendlyWizardAddon")]
public class FriendlyWizardAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyWizard;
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
