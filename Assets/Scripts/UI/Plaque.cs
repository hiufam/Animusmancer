using TMPro;
using UnityEngine;

public class Plaque : MonoBehaviour
{
  [Header("Attributes")]
  public int maxPositionAddons = 2;
  public int maxNegativeAddons = 2;

  [Header("UI")]
  public TextMeshProUGUI[] positiveAddonsDisplay;
  public TextMeshProUGUI[] negativeAddonsDisplay;

  public void Awake()
  {
    RemoveAddons();
  }

  public void InsertAddons(Addon[] positiveAddons, Addon[] negativeAddons)
  {
    RemoveAddons();

    for (int i = 0; i < Mathf.Min(maxPositionAddons, positiveAddons.Length); i++)
    {
      positiveAddonsDisplay[i].SetText(ParseAddon(positiveAddons[i]));
      positiveAddonsDisplay[i].gameObject.SetActive(true);
    }

    for (int i = 0; i < Mathf.Min(maxNegativeAddons, negativeAddons.Length); i++)
    {
      negativeAddonsDisplay[i].SetText(ParseAddon(negativeAddons[i]));
      negativeAddonsDisplay[i].gameObject.SetActive(true);
    }
  }

  private void RemoveAddons()
  {
    for (int i = 0; i < positiveAddonsDisplay.Length; i++)
    {
      positiveAddonsDisplay[i].gameObject.SetActive(false);
    }

    for (int i = 0; i < negativeAddonsDisplay.Length; i++)
    {
      negativeAddonsDisplay[i].gameObject.SetActive(false);
    }
  }

  private string ParseAddon(Addon addon)
  {
    string description  = "";

    switch (addon.AddonType)
    {
      case AddonType.EntityFloat:
        EntityFloatAddon entityFloatAddon = (EntityFloatAddon)addon;
        print(entityFloatAddon.entityFloatModifers.Count);
        entityFloatAddon.entityFloatModifers.ForEach((modifer) =>
        {
          description += ParseEntityFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
        });
        break;
    }

    return description;
  }

  private string ParseEntityFloatAddon(AddonTargetType targetType, EntityFloatAddonModifyType modifyType, float value)
  {
    string operationString = value >= 0 ? "Gains" : "Loses";
    string opeartionIcon = value >= 0 ? "+" : "-"; 
    string target = "";
    string modify = "";

    switch (targetType)
    {
      case AddonTargetType.Player: 
        target = "Player";
        break;

      case AddonTargetType.Enemy: 
        target = "Enemy";
        break;

      case AddonTargetType.EnemyKnight: 
        target = "Enemy Knight";
        break;

      case AddonTargetType.EnemyArcher: 
        target = "Enemy Archer";
        break;

      case AddonTargetType.Friendly: 
        target = "Friendly";
        break;

      case AddonTargetType.FriendlyArcher: 
        target = "Friendly Archer";
        break;

      case AddonTargetType.FriendlyKnight: 
        target = "Friendly Knight";
        break;
    }

    switch (modifyType)
    {
      case EntityFloatAddonModifyType.Health: 
        modify = "Health";
        break;

      case EntityFloatAddonModifyType.Sanity: 
        modify = "Sanity";
        break;

      case EntityFloatAddonModifyType.AttackSpeed: 
        modify = "Attack Speed";
        break;

      case EntityFloatAddonModifyType.Speed: 
        modify = "Speed";
        break;

      case EntityFloatAddonModifyType.Damage: 
        modify = "Damage";
        break;

      case EntityFloatAddonModifyType.SanityDamage: 
        modify = "Sanity Damage";
        break;
    }

    return string.Format("{0} {1} {2}{3} {4}", target, operationString, opeartionIcon, value, modify);
  }
}
