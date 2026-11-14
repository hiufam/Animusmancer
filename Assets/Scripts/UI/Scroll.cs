
using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Scroll : MonoBehaviour, IPointerClickHandler
{
  [Header("UI")]
  public Image icon;
  public TextMeshProUGUI description;

  [Header("Reading")]
  public Item item;

  public void Hide()
  {
    gameObject.SetActive(false);
  }

  public void Show()
  {
    gameObject.SetActive(true);
  }

  public void Choose()
  {
    if (item == null) return;
    int index = Array.IndexOf(ItemsManager.Instance.pickableItems, item);
    ItemsManager.Instance.ChooseScroll(index);
  }


  public void InsertItem(Item item)
  {
    if (item == null) return;
    
    this.item = item;
    string desc = ParseItem(item);

    description.SetText(desc);
    icon.sprite = item.icon;
  }

  public string ParseItem(Item item)
  {
    string target = "";
    string modifedValue = "";

    switch (item.IType)
    {
      case ItemType.Wand:
        target = "Wand ";
        modifedValue = WandItem((WandItem)item);
        break;

      case ItemType.Tower:
        target = "Tower ";
        modifedValue = TowerItem((TowerItem)item);
        break;

      case ItemType.Misc:
        modifedValue = MiscItem((MiscItem)item);
        break;
    }

    string desc = string.Format("{0}{1}", target, modifedValue);
    return desc;
  }

  public string WandItem(WandItem WandItem)
  {
    string opString = WandItem.value >= 0 ? "Gains" : "Loses";
    string op = WandItem.value >= 0 ? "+" : "-";
    string target = "";
    string value = WandItem.value.ToString();

    switch (WandItem.PItype)
    {
      case WandItemType.AttackSpeed:
        target = "Attack Speed";
        break;
      
      case WandItemType.LifeSteal:
        target = "Life Steal";
        break;
      
      case WandItemType.SanityDamage:
        target = "Sanity Damage";
        break;
      
      case WandItemType.Penetration:
        target = "Penetration";
        break;
    }

    return string.Format("{0} {1}{2} {3}", opString, op, value, target);
  }

  public string TowerItem(TowerItem towerItem)
  {
    string opString = towerItem.value >= 0 ? "Gains" : "Loses";
    string op = towerItem.value >= 0 ? "+" : "-";
    string target = "";
    string value = towerItem.value.ToString();

    switch (towerItem.TItype)
    {
      case TowerItemType.Health:
        target = "Max Health";
        break;

      
      case TowerItemType.Heal:
        target = "Renegrated Health";
        break;
    }

    return string.Format("{0} {1}{2} {3}", opString, op, value, target);
  }

  public string MiscItem(MiscItem miscItem)
  {
    string opString = miscItem.value >= 0 ? "Gains" : "Loses";
    string op = miscItem.value >= 0 ? "+" : "-";
    string target = "";
    string value = miscItem.value.ToString();

    switch (miscItem.MItype)
    {
      case MiscItemType.Refresh:
        target = "Refresh for each Plaques";
        break;

      case MiscItemType.FriendlyHealthGain:
        value = miscItem.value * 100 + "%";
        return string.Format("Upon Friendly Conversion, The Unit Heals {0} of Max Health", value);
    }

    return string.Format("{0} {1}{2} {3}", opString, op, value, target);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    Choose();
  }
}
