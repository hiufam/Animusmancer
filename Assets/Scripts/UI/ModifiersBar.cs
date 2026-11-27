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
  [Header("UI")]
  public GameObject container;

  [Header("Objects")]
  public ModifierDisplay modifierDisplayPrefab;

  private List<ModifierDisplay> modifierDisplays = new();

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
    ModifierDisplay modifierDisplay = Instantiate(modifierDisplayPrefab, container.transform);
    modifierDisplay.Intitialize(modiferStruct);

    modifierDisplays.Add(modifierDisplay);
  }
}
