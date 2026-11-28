using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ModifierDisplay : MonoBehaviour
{
  [Header("UI")]
  public Image icon;
  public Image subIcon;
  public TextMeshProUGUI countDisplay;

  [Header("Reading")]
  public string id;

  public void Intitialize(ModiferStruct modiferStruct)
  {
    UpdateAttributes(modiferStruct);
  }

  public void UpdateAttributes(ModiferStruct modiferStruct)
  {
    id = modiferStruct.id;
    icon.sprite = modiferStruct.icon;

    if (modiferStruct.subIcon == null)
    {
      subIcon.gameObject.SetActive(false);
    }
    else
    {
      subIcon.gameObject.SetActive(true);
      subIcon.sprite = modiferStruct.subIcon;
    }

    countDisplay.SetText("{0}", modiferStruct.count);
  }
}
