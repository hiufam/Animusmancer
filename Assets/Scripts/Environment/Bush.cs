using System.Collections;
using Unity.Mathematics;
using UnityEngine;

public class Bush : MonoBehaviour
{
  [Header("Attributes")]
  public Sprite[] sprites;
  public float2 contactIntensity = new float2(0.2f, 1f);
  public float2 contactMagnitude = new float2(1f, 2f);
  public float recovery = 1f;

  private SpriteRenderer spriteRenderer;
  private Material material;
  private Coroutine flutterRoutine;

  private void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
    Renderer renderer = GetComponent<Renderer>();
      
    material = renderer.material; 
  }

  private void Start()
  {
    PickRandomSprite();
    FlipRandomSprite();
  }  

  private Sprite PickRandomSprite()
  {
    int randomIndex = UnityEngine.Random.Range(0, sprites.Length);
    return sprites[randomIndex];
  }

  private void FlipRandomSprite()
  {
    float value = UnityEngine.Random.value;
    spriteRenderer.flipX = value > 0.5f;
  }

  private void OnTriggerEnter2D(Collider2D collision)
  {
    Contact();
  }

  private void Contact()
  {
    if (flutterRoutine != null)
    {
      StopCoroutine(flutterRoutine);
    }

    flutterRoutine = StartCoroutine(Flutter());
  }

  private IEnumerator Flutter()
  {
    float elapsedTime = 0f;

    while (elapsedTime < recovery)
    {
      float t = elapsedTime / recovery;
      float currContactIntensity = Mathf.Lerp(contactIntensity.y, contactIntensity.x, t);
      float currContactMagnitude = Mathf.Lerp(contactMagnitude.y, contactMagnitude.x, t);

      material.SetFloat("_Flutter_Intensity", currContactIntensity);
      material.SetFloat("_Flutter_Magnitude", currContactMagnitude);

      elapsedTime += Time.deltaTime;

      yield return null;
    }

    material.SetFloat("_Flutter_Intensity", contactIntensity.x);
    material.SetFloat("_Flutter_Magnitude", contactMagnitude.x);
  }
}
