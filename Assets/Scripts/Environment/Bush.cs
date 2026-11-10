using UnityEngine;

[ExecuteInEditMode]
public class Bush : MonoBehaviour
{
  [Header("Attributes")]
  public Sprite[] sprites;

  private SpriteRenderer spriteRenderer;

  private void Awake()
  {
    spriteRenderer = GetComponent<SpriteRenderer>();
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
}
