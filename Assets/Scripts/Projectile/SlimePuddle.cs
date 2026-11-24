using System;
using System.Collections;
using UnityEngine;

public class SlimePuddle : MonoBehaviour, IDestructable
{
  [Header("Objects")]
  public SpriteRenderer spriteRenderer;

  public Action OnEnd;
  public Action<Entity> OnEntityEnter;

  private void OnEnable()
  {
    FlipSprite();
  }

  public void Fade(float lifeTime)
  {
    StartCoroutine(Decay(
      decayTime: lifeTime,
      OnDecayStep: SetAlpha,
      OnEnd: Destruct
    ));
  }

  public void Destruct()
  {
    OnEnd?.Invoke();
  }

  private void SetAlpha(float alpha)
  {
    Color color = spriteRenderer.color;
    color.a = alpha;
    spriteRenderer.color = color;
  }

  private IEnumerator Decay(float decayTime = 2f, Action<float> OnDecayStep = null, Action OnEnd = null)
  {
    float elapsedTime = 0f;

    while (elapsedTime < decayTime)
    {
      elapsedTime = Mathf.Min(elapsedTime + Time.deltaTime, decayTime);

      OnDecayStep?.Invoke((decayTime - elapsedTime) / decayTime);
      yield return null;
    }

    OnEnd?.Invoke();
  }
  

  private void FlipSprite()
  {
    float value = UnityEngine.Random.value;
    spriteRenderer.flipX = value > 0.5f;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    if (collision.TryGetComponent(out Entity entity))
    {
      OnEntityEnter?.Invoke(entity);
    }
  }
}
