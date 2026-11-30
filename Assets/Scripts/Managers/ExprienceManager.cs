using System;
using TMPro;
using UnityEngine;


// Sources:
// https://blog.jakelee.co.uk/converting-levels-into-xp-vice-versa/
public class ExperienceManager : MonoBehaviour
{
  public static ExperienceManager Instance { get; private set; }

  [Header("Attribute")]
  public float expDenominator = 0.3f;
  public float expExponent = 2f;
  public int expCap = 20;

  [Header("SFX")]
  public AudioClip levelupSound;

  [Header("UI")]
  public RectTransform bar;
  public TextMeshProUGUI levelDisplay;

  [Header("Reading")]
  public int currentLevel = 1;
  public float exp = 0;
  public float expRequired = 0;
  public float fullWidth;
  public float TargetWidth => fullWidth * exp / GetExpRequirement();

  public Action<int> OnLevelup;

  private void Awake()
  {
    Instance = this;
  }

  private void Start()
  {
    fullWidth = bar.rect.width;

    bar.SetWidth(TargetWidth);
    levelDisplay.SetText(string.Format("Level 1"));
  }

  public float GetExpRequirement()
  {
    expRequired = Mathf.Pow(Mathf.Min(currentLevel, expCap) / expDenominator, expExponent);
    return expRequired;
  }

  public void GainExp(float value)
  {
    if (!GameManager.Instance.isGameStarted) return;

    exp += value;

    if (exp >= expRequired)
    {
      exp = 0f;
      LevelUp();
    }

    bar.SetWidth(TargetWidth);
    levelDisplay.SetText(string.Format("Level {0}", currentLevel));
  }

  public void LevelUp()
  {
    currentLevel += 1;

    SoundFXManager.Instance.PlaySoundFXClip(levelupSound, transform, 1f);

    OnLevelup?.Invoke(currentLevel);
  }
}
