using UnityEngine;

public class KnightArm : MonoBehaviour
{
  private static readonly int SwingHash = Animator.StringToHash("Swing");
  private static readonly int DefaultHash = Animator.StringToHash("Default");

  [Header("Objects")]
  public Knight knight;  

  private Animator animator;

  private void Awake()
  {
    animator = GetComponent<Animator>();
  }

  public void EndUse()
  {
    if (knight.weapon)
    {
      knight.weapon.EndUse();
    }
  }

  public void Swing()
  {
    animator.SetTrigger(SwingHash);
  }

  public void Reset()
  {
    if (!gameObject.activeSelf) return;

    animator.ResetTrigger(SwingHash);
    animator.Play(DefaultHash);
  }
}
