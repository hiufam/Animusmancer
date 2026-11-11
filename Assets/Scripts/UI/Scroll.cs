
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
  }

  public string ParseItem(Item item)
  {
    string target = "";
    string modifedValue = "";

    switch (item.IType)
    {
      case ItemType.Player:
        target = "Player";
        modifedValue = ParsePlayerItem((PlayerItem)item);
        break;
    }

    string desc = string.Format("{0} {1}", target, modifedValue);
    return desc;
  }

  public string ParsePlayerItem(PlayerItem playerItem)
  {
    string opString = playerItem.value >= 0 ? "Gains" : "Loses";
    string op = playerItem.value >= 0 ? "+" : "-";
    string target = "";
    string value = playerItem.value.ToString();

    switch (playerItem.PItype)
    {
      case PlayerItemType.AttackSpeed:
        target = "Attack Speed";
        break;
      
      case PlayerItemType.LifeSteal:
        target = "Life Steal";
        break;
      
      case PlayerItemType.SanityDamage:
        target = "Sanity Damage";
        break;
      
      case PlayerItemType.Penetration:
        target = "Penetration";
        break;
    }

    return string.Format("{0} {1}{2} {3}", opString, op, value, target);
  }

  public void OnPointerClick(PointerEventData eventData)
  {
    Choose();
  }
}
