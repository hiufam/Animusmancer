using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class Plaque : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
  private static readonly int ShakeHash = Animator.StringToHash("Shake");
  private static readonly int HideHash = Animator.StringToHash("Hide");
  private static readonly int ShowHash = Animator.StringToHash("Show");

  [Header("Attributes")]
  public int maxPositionAddons = 2;
  public int maxNegativeAddons = 2;

  [Header("UI")]
  public GameObject outline;
  public RefreshButton refreshButton;
  public TextMeshProUGUI[] positiveAddonsDisplay;
  public TextMeshProUGUI[] negativeAddonsDisplay;

  [Header("SFX")]
  public AudioClip outlineSound;
  public AudioClip selectSound;

  [Header("Obejcts")]
  public Animator objectAnimator;
  public Animator wrapperAnimator;

  private int index;
  private Plaque[] plaques;

  private void Awake()
  {
    RemoveAddons();
  }

  private void Start()
  {
    plaques = AddonsManager.Instance.plaques;
    index = Array.IndexOf(plaques, this);

    AddonsManager.Instance.OnSelectPlaque += ShowOutlineOnSelect;
  }

  private void HideOutline()
  {
    outline.SetActive(false);

    transform.localScale = new Vector3(1f, 1f, 1f); 
  }

  private void ShowOutline()
  {
    outline.SetActive(true);
    wrapperAnimator.Play(ShakeHash);

    SoundFXManager.Instance.PlaySoundFXClip(outlineSound, transform, 0.1f, pitch: new(1f, 1.2f));
  }

  private void ShowOutlineOnSelect(int selectedIndex)
  {
    if (selectedIndex == index)
    {
      ShowOutline();
    }
    else
    {
      HideOutline();
    }
  }

  public void Hide()
  {
    // gameObject.SetActive(false);
    objectAnimator.ResetTrigger(ShowHash);
    objectAnimator.SetTrigger(HideHash);
    HideOutline();
  }

  public void Show()
  {
    // gameObject.SetActive(true);
    objectAnimator.ResetTrigger(HideHash);
    objectAnimator.SetTrigger(ShowHash);
    HideOutline();
  }

  public void Choose()
  {
    ShowOutline();
    AddonsManager.Instance.SelectPlaque(Array.IndexOf(plaques, this));

    if (AddonsManager.Instance.selectedItemIndex != index)
    {
      transform.localScale = new Vector3(1f, 1f, 1f); 
    }
    else
    {
      transform.localScale = new Vector3(1.1f, 1.1f, 1.1f); 

      SoundFXManager.Instance.PlaySoundFXClip(selectSound, transform, 1f, pitch: new(1f, 1.2f));
    }
  }

  public void Reroll()
  {
    AddonsManager.Instance.RerollAddons(
      index: index,
      totalTiers: AddonsManager.Instance.plaquesTiers[index]
    );
  }

  public void SetRefreshCount(int count)
  {
    if (count <= 0)
    {
      refreshButton.gameObject.SetActive(false);
    }
    else
    {
      refreshButton.gameObject.SetActive(true);
      refreshButton.SetRefreshCount(count);
    }
  }

  public void InsertAddons(Addon[] positiveAddons, Addon[] negativeAddons)
  {
    RemoveAddons();

    for (int i = 0; i < Mathf.Min(maxPositionAddons, positiveAddons.Length); i++)
    {
      if (positiveAddons[i] == null) continue;

      positiveAddonsDisplay[i].SetText(ParseAddon(positiveAddons[i]));
      positiveAddonsDisplay[i].gameObject.SetActive(true);
    }

    for (int i = 0; i < Mathf.Min(maxNegativeAddons, negativeAddons.Length); i++)
    {
      if (negativeAddons[i] == null) continue;

      negativeAddonsDisplay[i].SetText(ParseAddon(negativeAddons[i]));
      negativeAddonsDisplay[i].gameObject.SetActive(true);
    }
  }

  private void RemoveAddons()
  {
    for (int i = 0; i < positiveAddonsDisplay.Length; i++)
    {
      positiveAddonsDisplay[i].gameObject.SetActive(false);
    }

    for (int i = 0; i < negativeAddonsDisplay.Length; i++)
    {
      negativeAddonsDisplay[i].gameObject.SetActive(false);
    }
  }

  private string ParseAddon(Addon addon)
  {
    string description = "";

    // Too lazy to refactor this shit. God prays it does not break
    switch (addon.AddonType)
    {
      case AddonType.EntityFloat:
        EntityFloatAddon entityFloatAddon = (EntityFloatAddon)addon;
        entityFloatAddon.entityFloatModifers.ForEach((modifer) =>
        {
          description += ParseEntityFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
        });

        switch (addon.AddonTargetType)
        {
          case AddonTargetType.EnemyKnight:
            EnemyKnightAddon enemyKnightAddon = (EnemyKnightAddon)addon;
            enemyKnightAddon.knightFloatModifers.ForEach((modifer) =>
            {
              description += ParseKnightFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
            });
            break;

          case AddonTargetType.FriendlyKnight:
            FriendlyKnightAddon friendlyKnightAddon = (FriendlyKnightAddon)addon;
            friendlyKnightAddon.knightFloatModifers.ForEach((modifer) =>
            {
              description += ParseKnightFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
            });
            break;

          case AddonTargetType.EnemyBomber:
            EnemyBomberAddon enemyBomberAddon = (EnemyBomberAddon)addon;
            enemyBomberAddon.bomberFloatModifers.ForEach((modifer) =>
            {
              description += ParseBomberFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
            });
            break;

          case AddonTargetType.FriendlyBomber:
            FriendlyBomberAddon friendlyBomberAddon = (FriendlyBomberAddon)addon;
            friendlyBomberAddon.bomberFloatModifers.ForEach((modifer) =>
            {
              description += ParseBomberFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
            });
            break;

          case AddonTargetType.EnemyWizard:
            EnemyWizardAddon enemyWizardAddon = (EnemyWizardAddon)addon;
            enemyWizardAddon.wizardFloatModifers.ForEach((modifer) =>
            {
              description += ParseWizardFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
            });
            break;

          case AddonTargetType.FriendlyWizard:
            FriendlyWizardAddon friendlyWizardAddon = (FriendlyWizardAddon)addon;
            friendlyWizardAddon.wizardFloatModifers.ForEach((modifer) =>
            {
              description += ParseWizardFloatAddon(entityFloatAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
            });
            break;
        }
        break;

      case AddonType.SpawnerFloat:
        SpawnerAddon spawnerAddon = (SpawnerAddon)addon;
        spawnerAddon.spawnerFloatModifers.ForEach((modifer) =>
        {
          description += ParseSpawnerFloatAddon(spawnerAddon.AddonTargetType, modifer.type, modifer.value) + "\n";
        });
        break;
    }

    return description;
  }

  // There is gotta be a better to this. Fml
  private string ParseWizardFloatAddon(AddonTargetType targetType, WizardFloatAddonModifyType modifyType, float value)
  {
    string operationString = value >= 0 ? "Gain" : "Lose";
    string opeartionIcon = value >= 0 ? "+" : "-";
    string target = "";
    string modify = "";
    string formattedValue = value.ToString();

    switch (targetType)
    {
      case AddonTargetType.EnemyWizard:
        target = "Enemy Wizards";
        break;

      case AddonTargetType.FriendlyWizard:
        target = "Friendly Wizard";
        break;
    }

    switch (modifyType)
    {
      case WizardFloatAddonModifyType.leaderChance:
        modify = "Leader Chance";
        formattedValue = (value * 100).ToString() + "%";
        break;
    }

    return string.Format("{0} {1} {2}{3} {4}", target, operationString, opeartionIcon, formattedValue, modify);
  }

  private string ParseKnightFloatAddon(AddonTargetType targetType, KnightFloatAddonModifyType modifyType, float value)
  {
    string operationString = value >= 0 ? "Gain" : "Lose";
    string opeartionIcon = value >= 0 ? "+" : "-";
    string target = "";
    string modify = "";
    string formattedValue = value.ToString();

    switch (targetType)
    {
      case AddonTargetType.EnemyKnight:
        target = "Enemy Knights";
        break;

      case AddonTargetType.FriendlyKnight:
        target = "Friendly Knights";
        break;
    }

    switch (modifyType)
    {
      case KnightFloatAddonModifyType.leaderChance:
        modify = "Leader Chance";
        formattedValue = (value * 100).ToString() + "%";
        break;
    }

    return string.Format("{0} {1} {2}{3} {4}", target, operationString, opeartionIcon, formattedValue, modify);
  }


  private string ParseBomberFloatAddon(AddonTargetType targetType, BomberFloatAddonModifyType modifyType, float value)
  {
    string operationString = value >= 0 ? "Gain" : "Lose";
    string opeartionIcon = value >= 0 ? "+" : "-";
    string target = "";
    string modify = "";
    string formattedValue = value.ToString();

    switch (targetType)
    {
      case AddonTargetType.EnemyBomber:
        target = "Enemy Bombers";
        break;

      case AddonTargetType.FriendlyBomber:
        target = "Friendly Bombers";
        break;
    }

    switch (modifyType)
    {
      case BomberFloatAddonModifyType.leaderChance:
        modify = "Leader Chance";
        formattedValue = (value * 100).ToString() + "%";
        break;
    }

    return string.Format("{0} {1} {2}{3} {4}", target, operationString, opeartionIcon, formattedValue, modify);
  }

  private string ParseEntityFloatAddon(AddonTargetType targetType, EntityFloatAddonModifyType modifyType, float value)
  {
    string operationString = value >= 0 ? "Gain" : "Lose";
    string opeartionIcon = value >= 0 ? "+" : "-";
    string target = "";
    string modify = "";

    switch (targetType)
    {
      case AddonTargetType.Player:
        target = "Player";
        break;

      case AddonTargetType.Enemy:
        target = "All Enemies";
        break;

      case AddonTargetType.EnemyKnight:
        target = "Enemy Knights";
        break;

      case AddonTargetType.EnemyArcher:
        target = "Enemy Archers";
        break;

      case AddonTargetType.EnemyBomber:
        target = "Enemy Bombers";
        break;

      case AddonTargetType.EnemyWizard:
        target = "Enemy Wizard";
        break;

      case AddonTargetType.Friendly:
        target = "All Friendlies";
        break;

      case AddonTargetType.FriendlyArcher:
        target = "Friendly Archers";
        break;

      case AddonTargetType.FriendlyKnight:
        target = "Friendly Knights";
        break;

      case AddonTargetType.FriendlyBomber:
        target = "Friendly Bombers";
        break;

      case AddonTargetType.FriendlyWizard:
        target = "Friendly Wizard";
        break;
    }

    switch (modifyType)
    {
      case EntityFloatAddonModifyType.HealthIncrease:
        modify = "Health";
        break;

      case EntityFloatAddonModifyType.SanityIncrease:
        modify = "Sanity";
        break;

      case EntityFloatAddonModifyType.AttackSpeedIncrease:
        modify = "Attack Speed";
        break;

      case EntityFloatAddonModifyType.SpeedIncrease:
        modify = "Speed";
        break;

      case EntityFloatAddonModifyType.DamageIncrease:
        modify = "Damage";
        break;

      case EntityFloatAddonModifyType.SanityDamageIncrease:
        modify = "Sanity Damage";
        break;
    }

    return string.Format("{0} {1} {2}{3} {4}", target, operationString, opeartionIcon, value, modify);
  }

  private string ParseSpawnerFloatAddon(AddonTargetType targetType, SpawnerFloatAddonModifyType modifyType, float value)
  {
    string operationString = value >= 0 ? "Gains" : "Loses";
    string opeartionIcon = value >= 0 ? "+" : "-";
    string target = "Enemy";
    string modify = "";
    string formattedValue = value.ToString();

    switch (modifyType)
    {
      case SpawnerFloatAddonModifyType.KnightsSpawnCount:
        modify = "Knight Spawn Count";
        break;

      case SpawnerFloatAddonModifyType.KnightSpawnrate:
        modify = "Knight Spawn Rate";
        opeartionIcon = "";
        formattedValue = "Increased";
        break;

      case SpawnerFloatAddonModifyType.ArchersSpawnCount:
        modify = "Archer Spawn Count";
        break;

      case SpawnerFloatAddonModifyType.ArcherSpawnrate:
        modify = "Archer Spawn Rate";
        opeartionIcon = "";
        formattedValue = "Increased";
        break;

      case SpawnerFloatAddonModifyType.BomberSpawnCount:
        modify = "Bomber Spawn Count";
        break;

      case SpawnerFloatAddonModifyType.BomberSpawnRate:
        modify = "Bomber Spawn Rate";
        opeartionIcon = "";
        formattedValue = "Increased";
        break;
      
      case SpawnerFloatAddonModifyType.WizardSpawnCount:
        modify = "Wizard Spawn Count";
        break;

      case SpawnerFloatAddonModifyType.WizardSpawnRate:
        modify = "Wizard Spawn Rate";
        opeartionIcon = "";
        formattedValue = "Increased";
        break;
    }

    return string.Format("{0} {1} {2}{3} {4}", target, operationString, opeartionIcon, formattedValue, modify);
  }


  public void OnPointerClick(PointerEventData eventData)
  {
    Choose();
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    ShowOutline();
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    if (AddonsManager.Instance.selectedItemIndex != index)
    {
      HideOutline();
    }
  }
}
