using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[Serializable]
public class AddOnItem
{
  public AddonTargetType type;
  public List<Addon> addons;
}

public class AddonsManager : MonoBehaviour
{
  [Header("Attributes")]
  public List<AddOnItem> addonsList = new();

  [Header("UI")]
  public Plaque plaque;

  public static AddonsManager Instance { get; private set; }

  private readonly Dictionary<AddonTargetType, Addon[]> addonsDictionary = new();

  private void Awake()
  {
    Instance = this;

    LoadAddons();
  }

  private void Start()
  {
    InsertAddon(AddonTargetType.Enemy, addonsDictionary[AddonTargetType.Enemy][0]);
    InsertAddon(AddonTargetType.Enemy, addonsDictionary[AddonTargetType.Enemy][0]);
    InsertAddon(AddonTargetType.Enemy, addonsDictionary[AddonTargetType.Enemy][1]);

    InsertAddon(AddonTargetType.EnemyKnight, addonsDictionary[AddonTargetType.EnemyKnight][0]);

    InsertAddon(AddonTargetType.Friendly, addonsDictionary[AddonTargetType.Friendly][0]);
  }

  public List<Addon> GetAddons(AddonTargetType type)
  {
    AddOnItem addOnItem = addonsList.Find(i => i.type == type);
    if (addOnItem == null) return null;
    return addOnItem.addons;
  }

  public void InsertAddon(AddonTargetType type, Addon addon)
  {
    AddOnItem addOnItem = addonsList.Find((i) => i.type == type);
    
    if (addOnItem == null)
    {
      AddOnItem newAddonItem = new()
      {
        type = type,
        addons = new(),
      };

      newAddonItem.addons.Add(addon);
      addonsList.Add(newAddonItem);
    } 
    else
    {
      addOnItem.addons.Add(addon);
    }
  }

  private void LoadAddon(AddonTargetType type, string path)
  {
    Addon[] addOns = Resources.LoadAll<Addon>("Addons/" + path); 
    addonsDictionary.Add(type, addOns);
  }

  private void LoadAddons()
  {
    LoadAddon(AddonTargetType.Enemy, "Enemy");
    LoadAddon(AddonTargetType.EnemyKnight, "Enemy Knight");
    LoadAddon(AddonTargetType.Friendly, "Friendly");
  }
}
