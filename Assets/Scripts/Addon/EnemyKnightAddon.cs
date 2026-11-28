using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "EnemyKnightAddon", menuName = "Addons/EnemyKnightAddon")]
public class EnemyKnightAddon : EntityFloatAddon
{
  public override AddonStatusType StatusType => AddonStatusType.Negative;
  public override AddonTargetType AddonTargetType => AddonTargetType.EnemyKnight;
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
