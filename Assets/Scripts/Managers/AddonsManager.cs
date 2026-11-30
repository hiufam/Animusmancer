using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

[Serializable]
public class AddOnItem
{
  public List<Addon> addons;
  public AddonTargetType type;
}

[Serializable]
public struct TierSum
{
  public int[] sum;
}

[Serializable]
public struct TiersPick
{
  public int maxTier;
  public TierSum[] tierSums;
}

public class AddonsManager : MonoBehaviour
{
  [Header("Attributes")]
  public int refreshCounts = 0;
  public int maxTiersSum = 4;
  public int minTiersSum = 2;
  public int[] plaquesTiers = new int[3];
  public List<AddOnItem> addonsList = new();
  
  [Header("Items Effects")]
  public int increasedRefreshCounts = 0;

  [Header("UI")]
  public ModifiersBar enemyModifierDisplay;
  public ModifiersBar friendlyModifierDisplay;
  public Plaque[] plaques;
  public CustomButton confirmButton;
  public GameObject title;

  [Header("Reading")]
  public int selectedItemIndex = -1;
  public int usedRefresh = 0;
  public TiersPick[] tiersPicks;
  public Item[] currentItems;
  public int TotalRefreshCounts => refreshCounts + increasedRefreshCounts;
  public Action<int> OnSelectPlaque;

  private readonly Dictionary<AddonStatusType, Addon[]>[] addonsPlaques = new Dictionary<AddonStatusType, Addon[]>[3]; // Hardcoded value
  private readonly Dictionary<AddonTargetType, Addon[]> addonsDictionary = new();
  private readonly Dictionary<int, Dictionary<AddonStatusType, List<Addon>>> addonsTierStatusDictionary = new(); // Tier -> Status

  public static AddonsManager Instance { get; private set; }

  private void Awake()
  {
    Instance = this;

    LoadAddons();
  }

  private void Start()
  {
    // HidePlaques();
    HideConfirmButton();
    PopulateTiersPicks();

    ExperienceManager.Instance.OnLevelup += GeneratePlaques;
    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
    SettingManager.Instance.OnToggleModifersView += ToggleModifersDisplay;
  }

  private void HideConfirmButton()
  {
    confirmButton.gameObject.SetActive(false);
  }

  private void ShowConfirmButton()
  {
    confirmButton.gameObject.SetActive(true);
  }

  private void ShowTitle()
  {
    title.SetActive(true);
  }

  private void HideTitle()
  {
    title.SetActive(false);
  }

  public void ToggleModifersDisplay(bool value)
  {
    if (value)
    {
      friendlyModifierDisplay.Show();
      enemyModifierDisplay.Show();
    }
    else
    {
      friendlyModifierDisplay.Hide();
      enemyModifierDisplay.Hide();
    }
  }

  public Addon[] GetAddonsByTags(AddonTargetType[] tags)
  {
    List<Addon> addons = new();
    
    foreach (var tag in tags)
    {
      List<Addon> subAddons = GetAddons(tag);
      if (subAddons == null) continue;
      foreach (var item in subAddons)
      {
        addons.Add(item);
      }
    }
    Addon[] arr = addons.ToArray();
    return arr;
  }

  public void GeneratePlaques(int level)
  {
    if (level % 3 == 0) return;

    usedRefresh = 0;

    GetRandomAddons();
    ShowPlaques();
    ShowTitle();

    GameManager.Instance.PauseGame();
  }

  public void SelectPlaque(int index)
  {
    if (index == selectedItemIndex)
    {
      selectedItemIndex = -1;
      HideConfirmButton();
    }
    else
    {
      selectedItemIndex = index;
      ShowConfirmButton();
    }

    OnSelectPlaque?.Invoke(selectedItemIndex);
  }

  public void ConfirmPlaque()
  {
    if (selectedItemIndex == -1) return;

    ChoosePlaque(selectedItemIndex);
  
    selectedItemIndex = -1; 
    HideConfirmButton();
    HideTitle();
  }

  public void ChoosePlaque(int index)
  {
    if (index < 0 || index > addonsPlaques.Length) return;

    Dictionary<AddonStatusType, Addon[]> dict = addonsPlaques[index];
    
    Addon[] positiveAddons = dict[AddonStatusType.Positive];
    Addon[] negativeAddons = dict[AddonStatusType.Negative];

    for (int i = 0; i < positiveAddons.Length; i++)
    {
      Addon positiveAddon = positiveAddons[i];
      InsertAddon(positiveAddon);
    }

    for (int i = 0; i < negativeAddons.Length; i++)
    {
      Addon negativeAddon = negativeAddons[i];
      InsertAddon(negativeAddon);
    }

    HidePlaques();
    
    DisplayAddons();

    GameManager.Instance.UnPauseGame();
  }

  public void ShowPlaques()
  {
    for (int i = 0; i < plaques.Length; i++)
    {
      Plaque plaque = plaques[i];
      plaque.Show();
    }
  }

  public void HidePlaques()
  {
    for (int i = 0; i < plaques.Length; i++)
    {
      Plaque plaque = plaques[i];
      plaque.Hide();
    }
  }

  public List<Addon> GetAddons(AddonTargetType type)
  {
    AddOnItem addOnItem = addonsList.Find(i => i.type == type);
    if (addOnItem == null) return null;
    return addOnItem.addons;
  }

  public void InsertAddon(Addon addon)
  {
    if (addon == null) return;

    AddonTargetType type = addon.AddonTargetType;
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
      addonsList = addonsList.OrderBy((a) => a.type).ToList();
    } 
    else
    {
      addOnItem.addons.Add(addon);
    }
  }

  public Dictionary<AddonStatusType, Addon[]> RerollAddons(int index, int amount = 2, int totalTiers = 2)
  {
    if (index < 0 || index > addonsPlaques.Length || usedRefresh >= TotalRefreshCounts) return null;

    Dictionary<AddonStatusType, Addon[]> dict = new()
    {
      { AddonStatusType.Positive, PickRandomAddons(AddonStatusType.Positive, amount, totalTiers) },
      { AddonStatusType.Negative, PickRandomAddons(AddonStatusType.Negative, amount, totalTiers) }
    };

    addonsPlaques[index] = dict;

    usedRefresh += 1;

    plaques[index].InsertAddons(dict[AddonStatusType.Positive], dict[AddonStatusType.Negative]);

    foreach (var item in plaques)
    {
      item.SetRefreshCount(TotalRefreshCounts - usedRefresh);
    }

    return dict;
  }

  public Dictionary<AddonStatusType, Addon[]>[] GetRandomAddons(int amount = 2, int totalTiers = 2)
  {
    for (int i = 0; i < Mathf.Min(plaques.Length, 3); i++)
    {
      Dictionary<AddonStatusType, Addon[]> dict = new()
      {
        { AddonStatusType.Positive, PickRandomAddons(AddonStatusType.Positive, amount, plaquesTiers[i]) },
        { AddonStatusType.Negative, PickRandomAddons(AddonStatusType.Negative, amount, plaquesTiers[i]) }
      };

      addonsPlaques[i] = dict;

      plaques[i].InsertAddons(dict[AddonStatusType.Positive], dict[AddonStatusType.Negative]);
      plaques[i].SetRefreshCount(TotalRefreshCounts);
    }

    return addonsPlaques;
  }

  // WARNING: will split out error if there are no data for existing tiers
  public Addon[] PickRandomAddons(AddonStatusType addonStatusType, int amount = 2, int totalTiers = 2)
  {
    Addon[] addons = new Addon[2];

    TiersPick tiersPick = Array.Find(tiersPicks, (i) => i.maxTier == totalTiers);
    if (tiersPicks == null) return addons;
  
    int randomTierSumIndex = UnityEngine.Random.Range(0, tiersPick.tierSums.Length);
    TierSum tierSum = tiersPick.tierSums[randomTierSumIndex];
  
    Dictionary<int, List<int>> pickedAddonIndicesByTier = new();

    for (int i = 0; i < amount; i++)
    {
      int tier = tierSum.sum[i];
      if (tier == 0) continue;

      List<int> pickedAddonIndices;
      if (!pickedAddonIndicesByTier.ContainsKey(tier))
      {
        pickedAddonIndices = new();
        pickedAddonIndicesByTier.Add(tier, pickedAddonIndices);
      }
      else
      {
        pickedAddonIndices = pickedAddonIndicesByTier[tier];
      }

      Addon[] sameTierAndStatusAddonsArray = addonsTierStatusDictionary[tier][addonStatusType].
        Where(i => i.IsEnabled()).
        ToArray();

      addons[i] = PickRandomAddon(sameTierAndStatusAddonsArray, pickedAddonIndices);
    }

    return addons;
  }

  
  // Quick pair find. Should expand it bro
  private void PopulateTiersPicks()
  {
    tiersPicks = new TiersPick[maxTiersSum - minTiersSum + 1];

    for (int i = minTiersSum; i <= maxTiersSum; i++)
    {
      int tierSum = i;
      int middle = (int)Mathf.Ceil((tierSum + 1f) / 2f);
      
      tiersPicks[i - minTiersSum].tierSums = new TierSum[middle];
      tiersPicks[i - minTiersSum].maxTier = tierSum;

      for (int j = 0; j < middle; j++)
      {
        int[] sum = new int[2];
        int oppositeValue = tierSum - j;

        sum[0] = j;
        sum[1] = oppositeValue;

        tiersPicks[i - minTiersSum].tierSums[j] = new()
        {
          sum = sum
        };
      }
    }
  }

  private Addon PickRandomAddon(Addon[] addons, List<int> pickedAddonIndices)
  {
    if (pickedAddonIndices.Count == addons.Length) return null;
    
    // List of indices
    List<int> remainingAddonIndices = new();
    for (int i = 0; i < addons.Length; i++)
    {
      if (pickedAddonIndices.Contains(i)) continue;
      remainingAddonIndices.Add(i);
    }

    int randomIndex = UnityEngine.Random.Range(0, remainingAddonIndices.Count);
    int addonIndex = remainingAddonIndices[randomIndex];

    pickedAddonIndices.Add(addonIndex);

    return addons[addonIndex];
  }

  private void LoadAddon(AddonTargetType type, string path)
  {
    Addon[] addOns = Resources.LoadAll<Addon>("Addons/" + path); 
    addonsDictionary.Add(type, addOns);

    for (int i = 0; i < addOns.Length; i++)
    {
      Addon addon = addOns[i];
      
      Dictionary<AddonStatusType, List<Addon>> statusDic;
      if (!addonsTierStatusDictionary.ContainsKey(addon.tier))
      {
        statusDic = new();
        addonsTierStatusDictionary.Add(addon.tier, statusDic);
      }
      else
      {
        statusDic = addonsTierStatusDictionary[addon.tier];
      }

      List<Addon> addonsByStatus;
      if (!statusDic.ContainsKey(addon.StatusType))
      {
        addonsByStatus = new();
        statusDic.Add(addon.StatusType, addonsByStatus);
      }
      else
      {
        addonsByStatus = statusDic[addon.StatusType];
      }

      addonsByStatus.Add(addon);
    }
  }

  private void LoadAddons()
  {
    LoadAddon(AddonTargetType.Enemy, "Enemy");
    LoadAddon(AddonTargetType.EnemyKnight, "Enemy Knight");
    LoadAddon(AddonTargetType.EnemyArcher, "Enemy Archer");
    LoadAddon(AddonTargetType.EnemyBomber, "Enemy Bomber");
    LoadAddon(AddonTargetType.EnemyWizard, "Enemy Wizard");
    LoadAddon(AddonTargetType.Friendly, "Friendly");
    LoadAddon(AddonTargetType.FriendlyKnight, "Friendly Knight");
    LoadAddon(AddonTargetType.FriendlyArcher, "Friendly Archer");
    LoadAddon(AddonTargetType.FriendlyBomber, "Friendly Bomber");
    LoadAddon(AddonTargetType.FriendlyWizard, "Friendly Wizard");
    LoadAddon(AddonTargetType.Spawner, "Spawner");
  }

  public void InitializeItems(Item[] items)
  {
    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];

      if (item.IType == ItemType.Misc)
      {
        MiscItem miscItem = (MiscItem)item;

        switch (miscItem.MItype)
        {
          case MiscItemType.Refresh:
            increasedRefreshCounts += (int)miscItem.value;
            break;
        }
      }
    }
  }

  private void RemoveItemsEffects()
  {
    increasedRefreshCounts = 0;
  }

  private void ChangeAttributesOnPickItem()
  {
    Item[] items = ItemsManager.Instance.GetPickedItemsByTag(ItemType.Misc);

    if (items == null || currentItems.Length == items.Length) return;

    currentItems = items;

    RemoveItemsEffects();
    InitializeItems(items);
  }


  private void DisplayAddons()
  {
    List<ModiferStruct> enemyModiferStructs = new();
    List<ModiferStruct> friendlyModiferStructs = new();

    Dictionary<Addon, int> addonCount = new();

    foreach (AddOnItem addonItem in addonsList)
    {
      List<Addon> addons = addonItem.addons;


      for (int i = 0; i < addons.Count; i++)
      {
        Addon addon = addons[i];

        if (addonCount.ContainsKey(addon))
        {
          addonCount[addon] += 1;
        }
        else
        {
          addonCount.Add(addon, 1);
        }
      }

    }

    foreach (Addon item in addonCount.Keys)
    {
      if (item.StatusType == AddonStatusType.Negative)
      {
        enemyModiferStructs.Add(AddonToModifier(item, addonCount[item]));
      }

      if (item.StatusType == AddonStatusType.Positive)
      {
        friendlyModiferStructs.Add(AddonToModifier(item, addonCount[item]));
      }
    }

    friendlyModifierDisplay.DisplayModifiers(friendlyModiferStructs.ToArray());
    enemyModifierDisplay.DisplayModifiers(enemyModiferStructs.ToArray());
  }

  
  private ModiferStruct AddonToModifier(Addon addon, int count = 1)
  {
    string id = addon.GetTypeString();

    return new ModiferStruct()
    {
      id = id,
      count = count,
      icon = addon.icon,
      subIcon = addon.subIcon,
    };
  }

}
