using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "FriendlyKnightAddon", menuName = "Addons/FriendlyKnightAddon")]
public class FriendlyKnightAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Positive;
  public override AddonTargetType AddonTargetType => AddonTargetType.FriendlyKnight;
  public List<KnightFloatModifer> knightFloatModifers;

  public override bool IsEnabled()
  {
    return EnemyManager.Instance.IsKnightSpawningEnabled();
  }

  public override string GetTypeString(string append = null)
  {
    string appendStr = ""; 
    knightFloatModifers.ForEach(mod =>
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
