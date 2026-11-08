using System;
using System.Collections;
using UnityEngine;

// Source: https://www.youtube.com/watch?v=6gAmI5fOELY
public class HealthBar : MonoBehaviour
{
  [Header("Attributes")]
  public float animationSpeed = 10f;
  public float visibleTime = 3f;

  [Header("Objects")]
  public HealthComponent healthComponent;
  public RectTransform fillBar;
  public RectTransform deltaBar;

  [Header("Reading")]
  public float fullWidth;
  public float TargetWidth => healthComponent.health * fullWidth / healthComponent.maxHealth;

  private CanvasGroup canvasGroup;

  private Coroutine barAdjustRountine;
  private Coroutine decayRoutine;

  private void Awake()
  {
    canvasGroup = GetComponent<CanvasGroup>();
  }

  private void Start()
  {
    SetAlpha(0);
    fullWidth = fillBar.rect.width;

    healthComponent.OnHealthReset += ResetBar;
    healthComponent.OnHealthChange += ChangeBar;
  }

  public void Change(float amount)
  {
    SetAlpha(1);

    if (!gameObject.activeInHierarchy) return;

    if (barAdjustRountine != null)
    {
      StopCoroutine(barAdjustRountine);
    }

    if (decayRoutine != null)
    {
      StopCoroutine(decayRoutine);
    }

    decayRoutine = StartCoroutine(Decay(
      OnDecayStep: SetAlpha, 
      OnEnd: () => SetAlpha(0)
    ));

    barAdjustRountine = StartCoroutine(AdjustBarWidth(amount));
  }

  private void ChangeBar(GameObject _, float value)
  {
    Change(value);
  }

  private void ResetBar()
  {
    SetAlpha(0);
    fillBar.SetWidth(fullWidth);
    deltaBar.SetWidth(fullWidth);
  }

  private IEnumerator AdjustBarWidth(float value)
  {
    RectTransform suddenChangeBar = value >= 0 ? fillBar : deltaBar;
    RectTransform slowChangeBar = value >= 0 ? deltaBar : fillBar;

    suddenChangeBar.SetWidth(TargetWidth);

    while (Mathf.Abs(suddenChangeBar.rect.width - slowChangeBar.rect.width) > 1f)
    {
      slowChangeBar.SetWidth(Mathf.Lerp(slowChangeBar.rect.width, TargetWidth, Time.deltaTime * animationSpeed));
      yield return null;
    }

    slowChangeBar.SetWidth(TargetWidth);
  }

  private IEnumerator Decay(float wait = 1f, float decayTime = 1f, Action<float> OnDecayStep = null, Action OnEnd = null)
  {
    yield return new WaitForSeconds(wait);

    float elapsedTime = 0f;

    while (elapsedTime < decayTime)
    {
      elapsedTime = Mathf.Min(elapsedTime + Time.deltaTime, decayTime);

      OnDecayStep?.Invoke((decayTime - elapsedTime) / decayTime);
      yield return null;
    }

    OnEnd?.Invoke();
  }
  
  private void SetAlpha(float alpha)
  {
    canvasGroup.alpha = alpha;
  }
}
