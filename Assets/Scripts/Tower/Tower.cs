using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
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

  [Header("SFX")]
  public AudioClip debrisSound;

  [Header("Particles")]
  public ParticleSystem dustExplosionParticles;

  [Header("Objects")]
  public Player player;
  public Sprite originSprite;
  public Sprite wreckedSprite;
  public SpriteRenderer spriteRenderer;
  public TowerDebris[] towerDebrises;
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
    healthComponent.OnNoHealth += Explode;

    ItemsManager.Instance.OnPickItem += ChangeAttributesOnPickItem;

    InitializeAttributes();

    spriteRenderer.sprite = originSprite;
  }

  public void Explode()
  {
    InstantiateDustExplosionParticles();
    InstantiateDebris();

    player.EnableRagdoll();
    spriteRenderer.sprite = wreckedSprite;
    gameObject.layer = 0;

    GameManager.Instance.StopGame();

    SoundFXManager.Instance.PlaySoundFXClip(debrisSound, transform, 0.5f);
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
    InitializeAttributes();
  }

  private void InitializeAttributes()
  {
    healthComponent.SetMaxHealth(baseHealth + inccreasdHealth);
  }

  private void InstantiateDustExplosionParticles()
  {
    Instantiate(dustExplosionParticles, transform.position, Quaternion.identity);
  }

  private void InstantiateDebris()
  {
    for (int i = 0; i < towerDebrises.Length; i++)
    {
      TowerDebris towerDebris = towerDebrises[i];
      
      float x = UnityEngine.Random.Range(-1f, 1f);
      float y = UnityEngine.Random.Range(-1f, 1f);

      Vector2 direction = new Vector2(x, y).normalized;
      float force = UnityEngine.Random.Range(5f, 8f);
      float radius = UnityEngine.Random.Range(30f, 60f) * Mathf.Deg2Rad;

      towerDebris.Intitialize(direction, force, radius);
    }
  }
}
