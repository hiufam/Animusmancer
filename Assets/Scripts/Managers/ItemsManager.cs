using System;
using System.Collections.Generic;
using UnityEngine;

public class ItemsManager : MonoBehaviour
{
  public static ItemsManager Instance;

  [Header("UI")]
  public Scroll[] scrolls = new Scroll[3];

  [Header("Reading")]
  public Item[] pickableItems;
  public Item[] availableItems;
  public List<Item> pickedItems = new();
  private readonly Dictionary<ItemType, List<Item>> pickedItemsDictionary = new();
  private readonly Dictionary<ItemType, Item[]> itemsDictionary = new();

  public Action OnPickItem;

  private void Awake()
  {
    Instance = this;

    LoadItems();
  }

  private void Start()
  {
    HideScrolls();

    ExperienceManager.Instance.OnLevelup += GenerateScrolls;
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
  }

  public Scroll ChooseScroll(int index)
  {
    if (index < 0 || index > scrolls.Length) return null;
    
    HideScrolls();
    InsertPickedScroll(pickableItems[index]);
    SetPickableItems(null);

    return scrolls[index];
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

  private Item[] GetRandomItems(int count = 3)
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
}
