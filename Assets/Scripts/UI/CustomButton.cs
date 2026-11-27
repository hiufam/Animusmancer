using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CustomButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
  [Header("SFX")]
  public AudioClip enterAudio;
  public AudioClip clickAudio;

  [Header("Objects")]
  public Button button;
  public RectTransform buttonRect;
  public RectTransform outlineRect;

  private void OnEnable()
  {
    outlineRect.gameObject.SetActive(false);
  }

  private void Start()
  {
    outlineRect.SetWidth(buttonRect.rect.width);
    outlineRect.SetHeight(buttonRect.rect.height);

  
    button.onClick.AddListener(Click);
  }

  public void OnPointerEnter(PointerEventData eventData)
  {
    transform.localScale = new Vector3(1.1f, 1.1f, 1.1f);
    outlineRect.gameObject.SetActive(true);

    SoundFXManager.Instance.PlaySoundFXClip(enterAudio, transform, 0.1f);
  }

  public void OnPointerExit(PointerEventData eventData)
  {
    transform.localScale = new Vector3(1f, 1f, 1f); 
    outlineRect.gameObject.SetActive(false);
  }

  public void Click()
  {
    SoundFXManager.Instance.PlaySoundFXClip(clickAudio, transform, 1f);
  }
}
