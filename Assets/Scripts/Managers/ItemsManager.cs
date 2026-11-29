using System;
using System.Collections.Generic;
using System.Globalization;
using System.Threading;
using UnityEngine;

public class ItemsManager : MonoBehaviour
{
  [Header("Attributes")]
  public int selectedItemsCount = 2;

  [Header("UI")]
  public ModifiersBar modifiersBar;
  public Scroll[] scrolls = new Scroll[4];
  public CustomButton confirmButton;
  public GameObject title;

  [Header("Reading")]
  public List<int> selectedItemIndices = new();
  public Item[] pickableItems;
  public Item[] availableItems;
  public List<Item> pickedItems = new();
  private readonly Dictionary<ItemType, List<Item>> pickedItemsDictionary = new();
  private readonly Dictionary<ItemType, Item[]> itemsDictionary = new();

  public Action OnPickItem;
  public Action<List<int>> OnSelectScroll;

  public static ItemsManager Instance;

  private CultureInfo culture;
  private StringComparer comparer;

  private void Awake()
  {
    Instance = this;

    culture = CultureInfo.CreateSpecificCulture("en-US");
    comparer = StringComparer.Create(culture, true);

    LoadItems();
  }

  private void Start()
  {
    HideScrolls();
    HideConfirmButton();

    ExperienceManager.Instance.OnLevelup += GenerateScrolls;
    SettingManager.Instance.OnToggleModifersView += ToggleModifersDisplay;
  }
  
  public void SelectScroll(int index)
  {

    if (selectedItemIndices.Contains(index))
    {
      selectedItemIndices.Remove(index);
    }
    else
    {
      selectedItemIndices.Add(index);
      if (selectedItemIndices.Count >= selectedItemsCount + 1)
      {
        selectedItemIndices.RemoveAt(0); 
      }
    }

    if (selectedItemIndices.Count < selectedItemsCount)
    {
      HideConfirmButton();
    }
    else
    {
      ShowConfirmButton();
    }

    OnSelectScroll?.Invoke(selectedItemIndices);
  }

  public void ConfirmScrolls()
  {
    if (selectedItemIndices.Count < 2) return;

    ChooseScrolls(selectedItemIndices);
  
    selectedItemIndices = new(); 
    HideConfirmButton();
  }

  public Item[] GetPickedItemsByTag(ItemType tag)
  {
    if (!pickedItemsDictionary.ContainsKey(tag)) 
      return null;
    
    return pickedItemsDictionary[tag].ToArray();
  }

  public void GenerateScrolls(int level)
  {
    if (level % 2 != 0) return;

    Item[] items = GetRandomItems();

    SetPickableItems(items);
    SetScrollItems(items);
    ShowScrolls();
    ShowTitle();

    GameManager.Instance.PauseGame();
  }

    public void ToggleModifersDisplay(bool value)
  {
    if (value)
    {
      modifiersBar.Show();
    }
    else
    {
      modifiersBar.Hide();
    }
  }

  public void ChooseScrolls(List<int> indices)
  {
    if (indices == null || indices.Count < selectedItemsCount) return;
    
    HideScrolls();
    HideTitle();

    for (int i = 0; i < indices.Count; i++)
    {
      int index = indices[i];
      if (index < 0 || index > scrolls.Length) continue;
      
      InsertPickedScroll(pickableItems[index]);
    }
    SetPickableItems(null);

    GameManager.Instance.UnPauseGame();

    DisplayItems();
  } 

  public void SetScrollItems(Item[] items)
  {
    if (items.Length != scrolls.Length) return;

    for (int i = 0; i < items.Length; i++)
    {
      scrolls[i].InsertItem(items[i]);
    }
  }

  public void ShowScrolls()
  {
    for (int i = 0; i < scrolls.Length; i++)
    {
      Scroll scroll = scrolls[i];
      scroll.Show();
    }
  }

  public void HideScrolls()
  {
    for (int i = 0; i < scrolls.Length; i++)
    {
      Scroll scroll = scrolls[i];
      scroll.Hide();
    }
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

  private void SetPickableItems(Item[] items)
  {
    pickableItems = items;
  }

  private void InsertPickedScroll(Item item)
  {
    pickedItems.Add(item);

    List<Item> items;
    if (pickedItemsDictionary.ContainsKey(item.IType))
    {
      items = pickedItemsDictionary[item.IType];
    }
    else
    {
      items = new();
      pickedItemsDictionary.Add(item.IType, items);
    }

    items.Add(item);

    OnPickItem?.Invoke();
  }

  private Item[] GetRandomItems(int count = 4)
  {
    List<int> randomIndices = new();
    Item[] pickedItems = new Item[count];

    List<int> indices = new();
    for (int i = 0; i < availableItems.Length; i++)
    {
      indices.Add(i);
    }

    for (int i = 0; i < count; i++)
    {
      int pickedPosition = UnityEngine.Random.Range(0, indices.Count);
      int pickedIndex = indices[pickedPosition];

      indices.RemoveAt(pickedPosition);
      randomIndices.Add(pickedIndex);
    }
    
    for (int i = 0; i < randomIndices.Count; i++)
    {
      int index = randomIndices[i];

      Item item = availableItems[index];
      pickedItems[i] = item;
    }

    return pickedItems;
  }

  private void LoadItems()
  {
    LoadItem(ItemType.Wand, "Wand");
    LoadItem(ItemType.Tower, "Tower");
    LoadItem(ItemType.Misc, "Misc");

    LoadAvailableItems();
  }

  private void LoadAvailableItems()
  {
    List<Item> items = new();
    foreach (var key in itemsDictionary.Keys)
    {
      Item[] keyedItems = itemsDictionary[key];
      items.AddRange(keyedItems);
    }

    availableItems = items.ToArray();
  }

  private void LoadItem(ItemType type, string path)
  {
    Item[] items = Resources.LoadAll<Item>("Items/" + path);
    if (!itemsDictionary.ContainsKey(type))
    {
      itemsDictionary.Add(type, items);
    }
  }

  private void DisplayItems()
  {
    List<ModiferStruct> modiferStructs = new();

    foreach (var itemType in pickedItemsDictionary.Keys)
    {
      Dictionary<Item, int> itemCount = new();

      List<Item> itemsList = pickedItemsDictionary[itemType];

      for (int i = 0; i < itemsList.Count; i++)
      {
        Item item = itemsList[i];

        if (itemCount.ContainsKey(item))
        {
          itemCount[item] += 1;
        }
        else
        {
          itemCount.Add(item, 1);
        }
      }

      foreach (var item in itemCount.Keys)
      {
        modiferStructs.Add(ItemToModifier(item, itemCount[item]));
      }
    }

    modifiersBar.DisplayModifiers(modiferStructs.ToArray());
  }

  private ModiferStruct ItemToModifier(Item item, int count = 1)
  {
    string id = item.GetTypeString();

    return new ModiferStruct()
    {
      id = id,
      count = count,
      icon = item.icon,
      subIcon = null,
    };
  }

  private int CompareString(Item x, Item y)
  {
    return comparer.Compare(x.GetTypeString(), y.GetTypeString());
  }
}
