using UnityEngine;

public class EntityManager : MonoBehaviour
{
  [Header("Attributes")]
  public float healOnFriendlyConversion = 0f;

  [Header("Items Effects")]
  public float increasedHealOnFriendlyConversion = 0f;

  [Header("SFX")]
  public AudioClip transformAudio;
  public AudioClip grassStepAudio;
  public AudioClip hurtAudio;

  [Header("Entity Particles")]
  public ParticleSystem transformParticles;

  [Header("Reading")]
  public Item[] currentItems;

  public static EntityManager Instance;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {  
    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;
  }

  private void InitializeItems(Item[] items)
  {
    for (int i = 0; i < items.Length; i++)
    {
      Item item = items[i];

      if (item.IType == ItemType.Misc)
      {
        MiscItem miscItem = (MiscItem)item;

        switch (miscItem.MItype)
        {
          case MiscItemType.FriendlyHealthGain:
            increasedHealOnFriendlyConversion += miscItem.value;
            break;
        }
      }
    }
  }

  private void RemoveItemsEffects()
  {
    increasedHealOnFriendlyConversion = 0;
  }

  private void ChangeAttributesOnPickItem()
  {
    Item[] items = ItemsManager.Instance.GetPickedItemsByTag(ItemType.Misc);

    if (items == null || currentItems.Length == items.Length) return;

    currentItems = items;

    RemoveItemsEffects();
    InitializeItems(items);
  }

  public void HealFriendlyEntity(Entity entity)
  {
    float healAmount = Mathf.Ceil(entity.healthComponent.maxHealth * (healOnFriendlyConversion + increasedHealOnFriendlyConversion));
    entity.healthComponent.AffectHealth(healAmount);
  }

  public void InstantiateTransformAudio(Entity entity)
  {
    SoundFXManager.Instance.PlaySoundFXClip(transformAudio, entity.transform, 1f, pitch: new(1f, 1.25f));
  }

  public void InstantiateStepAudio(Entity entity)
  {
    SoundFXManager.Instance.PlaySoundFXClip(grassStepAudio, entity.transform, 0.25f, pitch: new(1f, 1.25f));
  }

  public void InstantiateHurtAudio(Entity entity)
  {
    SoundFXManager.Instance.PlaySoundFXClip(hurtAudio, entity.transform, 1f, pitch: new(1f, 1.25f));
  }

  public void InstantiateTransformParticles(Entity entity)
  {
    Instantiate(transformParticles, entity.transform.position, Quaternion.identity);
  }
}
