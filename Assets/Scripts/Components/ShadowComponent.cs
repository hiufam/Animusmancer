using UnityEngine;

public class ShadowComponent : MonoBehaviour
{
  [Header("Attibutes")]
  public Vector2 offset;

  public void ResetShadow(Transform origin)
  {
    transform.position = (Vector2)origin.position + offset;
  }
}
