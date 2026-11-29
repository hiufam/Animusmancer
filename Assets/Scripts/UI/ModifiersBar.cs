using System.Collections.Generic;
using UnityEngine;


public struct ModiferStruct
{
  public string id;
  public Sprite icon;
  public Sprite subIcon;
  public int count;
}


public class ModifiersBar : MonoBehaviour
{
  [Header("Attributes")]
  public bool isVertical = false;
  public int itemsPerColumn = 12;

  [Header("UI")]
  public GameObject container;

  [Header("Objects")]
  public ModifierDisplay modifierDisplayPrefab;
  public GameObject modifersColumnPrefab;

  private List<ModifierDisplay> modifierDisplays = new();
  private List<GameObject> modifiersColumns = new();

  public void DisplayModifiers(ModiferStruct[] modiferStructs)
  {
    for (int i = 0; i < modiferStructs.Length; i++)
    {
      ModiferStruct modiferStruct = modiferStructs[i];
      
      ModifierDisplay existingModifierDisplay = FindModifierDisplay(modiferStruct.id);

      if (existingModifierDisplay)
      {
        UpdateModifierDisplay(existingModifierDisplay, modiferStruct);        
      }
      else
      {
        AddModifierDisplay(modiferStruct);
      }
    }
  }

  private ModifierDisplay FindModifierDisplay(string id)
  {
    return modifierDisplays.Find((m) => m.id == id);
  }

  private void UpdateModifierDisplay(ModifierDisplay modifierDisplay, ModiferStruct modiferStruct)
  {
    if (modiferStruct.id != modifierDisplay.id) return;
    modifierDisplay.UpdateAttributes(modiferStruct);
  }

  private void AddModifierDisplay(ModiferStruct modiferStruct)
  {
    ModifierDisplay modifierDisplay; 
    if (isVertical)
    {
      modifierDisplay = Instantiate(modifierDisplayPrefab, GetColumn(modifierDisplays.Count - 1).transform);
    }
    else
    {
      modifierDisplay = Instantiate(modifierDisplayPrefab, container.transform);
    }

    modifierDisplay.Intitialize(modiferStruct);

    modifierDisplays.Add(modifierDisplay);
  }

  private GameObject GetColumn(int index)
  {
    int columnIndex = (int)Mathf.Floor(index / (itemsPerColumn - 1));
    int addCount = columnIndex + 1 - modifiersColumns.Count;

    for (int i = 0; i < addCount; i++)
    {
      AddColumn();
    }

    return modifiersColumns[columnIndex];
  }

  private void AddColumn()
  {
    GameObject modifersColumn = Instantiate(modifersColumnPrefab, container.transform);
    modifiersColumns.Add(modifersColumn);
  }

  public void Hide()
  {
    gameObject.SetActive(false);
  }

  public void Show()
  {
    gameObject.SetActive(true);
  }
}
