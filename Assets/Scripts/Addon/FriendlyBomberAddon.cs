using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyBomberAddon", menuName = "Addons/FriendlyBomberAddon")]
public class FriendlyBomberAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyBomber;
  public List<BomberFloatModifer> bomberFloatModifers;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsBomberSpawningEnabled();
  }

  public override string GetTypeString(string append = null)
  {
    string appendStr = ""; 
    bomberFloatModifers.ForEach(mod =>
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
