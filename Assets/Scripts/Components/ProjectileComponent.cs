using UnityEngine;
using UnityEngine.Events;

public class ProjectileComponent : MonoBehaviour
{
  [Header("Attributes")]
  public float downForce = 10f;
  public float groundThreshold = 0.1f;
  public UnityEvent OnGroundHit;

  [Header("Objects")]
  public Transform actualObject;
  public Transform projectedObject;

  [Header("Reading")]
  public Vector2 direction;
  public float strength;
  public bool isGrounded = false;
  public float timeTraveled = 0f;
  public float horizontalVelocityMagnitude;
  public float verticalVelocityMagnitude;
  public Vector2 initPosition;

  public void Initialize(Vector2 direction, float strength, float angle)
  {
    initPosition = transform.position;
    timeTraveled = 0f;
    isGrounded = false;

    this.direction = direction;
    this.strength = strength;

    horizontalVelocityMagnitude = strength * Mathf.Cos(angle);
    verticalVelocityMagnitude = strength * Mathf.Sin(angle);
  }

  private void Update()
  {
    Move();
    CheckGroundHit();
  }

  private void Move()
  {
    timeTraveled += Time.deltaTime;

    if (horizontalVelocityMagnitude != 0)
    {
      float groundDisplacement = horizontalVelocityMagnitude * Time.deltaTime;
      actualObject.position = (Vector2)actualObject.position + direction * groundDisplacement;
    }

    if (!isGrounded)
    {
      float heightDisplacement = verticalVelocityMagnitude * timeTraveled - 0.5f * downForce * Mathf.Pow(timeTraveled, 2);
      projectedObject.position = new Vector2(actualObject.position.x, actualObject.position.y + heightDisplacement);
    }
  }
  
  private void CheckGroundHit()
  {
    if (projectedObject.position.y < actualObject.position.y && !isGrounded)
    {
      projectedObject.position = actualObject.position;
      isGrounded = true;

      GroundHit();
    }
  }

  private void GroundHit()
  {
    OnGroundHit?.Invoke();
  }

  public void Stick()
  {
    horizontalVelocityMagnitude = 0f;
  }
}
