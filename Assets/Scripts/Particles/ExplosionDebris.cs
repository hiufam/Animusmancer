using System;
using System.Collections;
using UnityEngine;

public class ExplosionDebris : MonoBehaviour
{
  [Header("Attributes")]
  public Sprite[] sprites;

  [Header("Particles")]
  public ParticleSystem smokeTrailParticles;

  [Header("Objects")]
  public SpriteRenderer projectedSpriteRenderer;
  public SpriteRenderer actualSpriteRenderer;
  public Transform projectedObjectTransform;

  private ProjectileComponent projectileComponent;

  private void Awake()
  {
    projectileComponent = GetComponent<ProjectileComponent>();
  }

  public void Initialize(Vector2 direction, float strength, float angle)
  {
    int randomIndex = UnityEngine.Random.Range(0, sprites.Length);
    Sprite sprite = sprites[randomIndex];

    projectedSpriteRenderer.sprite = sprite;
    actualSpriteRenderer.sprite = sprite;

    projectileComponent.Initialize(direction, strength, angle);

    SpawnSmokeTrailsParticles();
  }

  public void Fade()
  {
    StartCoroutine(Decay(
      OnDecayStep: SetAlpha,
      OnEnd: Destruct
    ));
  }

  public void Destruct()
  {
    Destroy(gameObject);
  }

  private void SpawnSmokeTrailsParticles()
  {
    Instantiate(smokeTrailParticles, projectedObjectTransform);    
  }

  private void SetAlpha(float alpha)
  {
    Color color = projectedSpriteRenderer.color;
    color.a = alpha;
    projectedSpriteRenderer.color = color;
  }

  private IEnumerator Decay(float decayTime = 1f, Action<float> OnDecayStep = null, Action OnEnd = null)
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
}
