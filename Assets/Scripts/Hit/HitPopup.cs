using TMPro;
using UnityEngine;

public class HitPopup : MonoBehaviour
{
  public static Color naturalDamageColor = Color.red;
  public static Color sanityDamageColor = new(0, 255, 247, 1);

  [Header("Objects")]
  public TextMeshPro textDisplay;
  public Animation anim;
  
  public void Intitialize(float value, Color color)
  {
    textDisplay.color = color;
    textDisplay.SetText("{0}", value);

    anim.Play();
  }

  public void Intitialize(int value, Color color)
  {
    textDisplay.color = color;
    textDisplay.SetText("{0}", value);
  
    anim.Play();
  }

  public void Destruct()
  {
    HitPopupsPool.Instance.pool.Release(this);
  }  

  public static void InstantiateHitPopup(Transform target, Color color, float value)
  {
    HitPopup hitPopup = HitPopupsPool.Instance.pool.Get();

    float randomDeg = UnityEngine.Random.Range(-45f, 45f);
    
    hitPopup.Intitialize(value, color);
    hitPopup.transform.SetPositionAndRotation(target.position, Quaternion.Euler(Vector3.forward * randomDeg));
  }
}
