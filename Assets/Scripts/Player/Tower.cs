using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tower : MonoBehaviour
{
  [Header("Attributes")]
  public float baseHealth = 100f;
  public float noDamageTakenBeforeHealTime = 2f;
  public float healInterval = 0.5f;
  public float passiveHeal = 1f;
  public float increasedPassiveHeal = 0f;
  public float inccreasdHealth = 0f;

  [Header("Objects")]
  public TowerDetection towerDetection;
  public Item[] currentItems = new Item[0];

  private HealthComponent healthComponent;
  
  private Coroutine passiveHealRoutine;

  private void Awake()
  {
    healthComponent = GetComponent<HealthComponent>();

    GameManager.Instance.RegisterTower(this);
  }

  private void Start()
  {
    healthComponent.OnHealthLose += OnHealthLose;

    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
  }

  public List<Entity> GetDectectedEntities()
  {
    return towerDetection.entities;
  }

  public void Heal(float value)
  {
    healthComponent.AffectHealth(value);
  }

  private void OnHealthLose(GameObject _)
  {
    PassiveHeal();
  }

  private void PassiveHeal()
  {
    if (passiveHealRoutine != null)
    {
      StopCoroutine(passiveHealRoutine);
    }

    passiveHealRoutine = StartCoroutine(CallPassiveHeal(noDamageTakenBeforeHealTime, healInterval));
  }

  private IEnumerator CallPassiveHeal(float delay = 1f, float healInterval = 0.5f)
  {
    yield return new WaitForSeconds(delay);
    
    float elapsedTime = 0f;

    while(!healthComponent.IsFullHealth)
    {
      elapsedTime += Time.deltaTime;

      if (elapsedTime >= healInterval)
      {
        Heal(passiveHeal + increasedPassiveHeal);
        elapsedTime = 0f;
      }

      yield return null;
    }
  }


  public void InitializeItems(Item[] items)
  {
    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];

      if (item.IType == ItemType.Tower)
      {
        TowerItem towerItem = (TowerItem)item;

        switch (towerItem.TItype)
        {
          case TowerItemType.Health:
            inccreasdHealth += towerItem.value;
            break;

          case TowerItemType.Heal:
            increasedPassiveHeal += towerItem.value;
            break;
        }
      }
    }
  }

  private void RemoveItemsEffects()
  {
    inccreasdHealth = 0f;
    increasedPassiveHeal = 0f;
  }

  private void ChangeAttributesOnPickItem()
  {
    Item[] items = ItemsManager.Instance.GetPickedItemsByTag(ItemType.Tower);

    if (items == null || currentItems.Length == items.Length) return;

    currentItems = items;

    RemoveItemsEffects();
    InitializeItems(items);
    InitializeComponentsAttributes();
  }

  private void InitializeComponentsAttributes()
  {
    healthComponent.SetMaxHealth(baseHealth + inccreasdHealth);
  }
}
