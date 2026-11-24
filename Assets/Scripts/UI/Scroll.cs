
using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Scroll : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
  private static readonly int ShakeHash = Animator.StringToHash("Shake");
  private static readonly int HideHash = Animator.StringToHash("Hide");
  private static readonly int ShowHash = Animator.StringToHash("Show");

  [Header("UI")]
  public Image icon;
  public TextMeshProUGUI description;
  public GameObject outline;

  [Header("SFX")]
  public AudioClip outlineSound;
  public AudioClip selectSound;

  [Header("Obejcts")]
  public Animator objectAnimator;
  public Animator wrapperAnimator;

  [Header("Reading")]
  public int index;
  public Item item;
  public Scroll[] scrolls;

  private void Start()
  {
    scrolls = ItemsManager.Instance.scrolls;
    index = Array.IndexOf(scrolls, this);

    ItemsManager.Instance.OnSelectScroll += ShowOutlineOnSelect;
  }

  private void HideOutline()
  {
    outline.SetActive(false);

    transform.localScale = new Vector3(1f, 1f, 1f); 
  }

  private void ShowOutline()
  {
    outline.SetActive(true);

    wrapperAnimator.Play(ShakeHash);

    SoundFXManager.Instance.PlaySoundFXClip(outlineSound, transform, 0.1f, pitch: new(1f, 1.2f));
  }

  private void ShowOutlineOnSelect(List<int> selectedIndices)
  {
    if (selectedIndices.Contains(index))
    {
      ShowOutline();
    }
    else
    {
      HideOutline();
    }
  }

  public void Hide()
  {
    // gameObject.SetActive(false);
    objectAnimator.ResetTrigger(ShowHash);
    objectAnimator.SetTrigger(HideHash);
    HideOutline();
  }

  public void Show()
  {
    // gameObject.SetActive(true);
    objectAnimator.ResetTrigger(HideHash);
    objectAnimator.SetTrigger(ShowHash);
    HideOutline();
  }


  public void Choose()
  {
    ItemsManager.Instance.SelectScroll(index);

    if (!ItemsManager.Instance.selectedItemIndices.Contains(index))
    {
      transform.localScale = new Vector3(1f, 1f, 1f); 
    }
    else
    {
      transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);

      SoundFXManager.Instance.PlaySoundFXClip(selectSound, transform, 1f, pitch: new(1f, 1.2f));
    }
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
        target = "Life Steal (Heal tower when transform enemy with wand)";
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

      case TowerItemType.SauronEye:
        target = "Sauron Eye (periodically shoots sanity projectile)";
        break;

      case TowerItemType.SlimeGuy:
        target = "Slime Guy (shoots slime, slowing down enemy)";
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

   public void OnPointerEnter(PointerEventData eventData)
  {
    ShowOutline();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (!ItemsManager.Instance.selectedItemIndices.Contains(index))
    {
      HideOutline();
    }
  }
}
