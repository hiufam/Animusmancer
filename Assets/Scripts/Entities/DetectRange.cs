using UnityEngine;

public class DetectRange : MonoBehaviour
{
  public CircleCollider2D cl;

  private void Awake()
  {
    cl = GetComponent<CircleCollider2D>();
  }  
}
