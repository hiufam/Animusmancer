using UnityEngine;

public class TowerHealth : MonoBehaviour
{
  private static readonly int HideHash = Animator.StringToHash("Hide");
  private static readonly int ShowHash = Animator.StringToHash("Show");
  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void Show()
  {
    animator.ResetTrigger(HideHash);
    animator.SetTrigger(ShowHash);
  }

  public void Hide()
  {
    animator.ResetTrigger(ShowHash);
    animator.SetTrigger(HideHash);
  }
}
