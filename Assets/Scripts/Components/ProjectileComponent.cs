using UnityEngine;
using UnityEngine.Events;

// https://www.youtube.com/watch?v=6iS0qbSbKuw&t=752s
// https://phys.libretexts.org/Bookshelves/University_Physics/Physics_(Boundless)/3%3A_Two-Dimensional_Kinematics/3.3%3A_Projectile_Motion
public class ProjectileComponent : MonoBehaviour
{
  [Header("Attributes")]
  public bool rotateObject = true;
  public float downForce = 10f;
  public float nearGroundThreshold = 0.1f;

  [Header("Bounce Attributes")]
  public float bounceForce = 1f;
  public float bounceForceReductionStep = 0.1f;

  [Header("Events")]
  public UnityEvent OnGroundHit;
  public UnityEvent OnNearGround;
  public UnityEvent OnAboveGround;
  public UnityEvent OnBounceEnd;

  [Header("Objects")]
  public Transform actualObject;
  public Transform projectedObject;

  [Header("Reading")]
  public Vector2 direction;
  public float bouncedTimes = 0f;
  public float strength;
  public bool isGrounded = false;
  public float timeTraveled = 0f;
  public float horizontalVelocityMagnitude;
  public float verticalVelocityMagnitude;
  public float initAngle;
  public Vector2 initPosition;

  public void Initialize(Vector2 direction, float strength, float angle)
  {
    timeTraveled = 0f;
    bouncedTimes = 0;
    isGrounded = false;
    initAngle = angle;
    initPosition = transform.position;

    this.direction = direction;
    this.strength = strength;

    horizontalVelocityMagnitude = strength * Mathf.Cos(angle);
    verticalVelocityMagnitude = strength * Mathf.Sin(angle);
  }

  private void Update()
  {
    CheckGroundHit();
    CheckNearGround();
  }

  private void FixedUpdate()
  {
    Move();
  }
  private void Move()
  {
    timeTraveled += Time.deltaTime;

    float prevX = actualObject.position.x;

    if (horizontalVelocityMagnitude != 0)
    {
      float groundDisplacement = horizontalVelocityMagnitude * Time.deltaTime;
      actualObject.position = (Vector2)actualObject.position + direction * groundDisplacement;
    }

    float dx = actualObject.position.x - prevX;

    if (!isGrounded)
    {
      float prevY = projectedObject.position.y;

      float heightDisplacement = verticalVelocityMagnitude * timeTraveled - 0.5f * downForce * Mathf.Pow(timeTraveled, 2);

      float newY = actualObject.position.y + heightDisplacement;

      float dy = newY - prevY;

      // Handle some edge case
      if (dx == 0 || dy == 0)
      {
        Rotate(direction);
      }
      else
      {
        Rotate(new Vector2(dx, dy).normalized + direction);        
      }

      projectedObject.position = new Vector2(actualObject.position.x, newY);
    }
  }

  private void Rotate(Vector2 dir)
  {
    if (!rotateObject) return;

    float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
    Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));
    projectedObject.rotation = rotation;
    actualObject.rotation = rotation;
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

  private void CheckNearGround()
  {
    if (isGrounded) return;
    if (projectedObject.position.y - actualObject.position.y < nearGroundThreshold)
    {
      NearGround();
    }
    else
    {
      AboveGround();   
    }
  }

  private void NearGround()
  {
    OnNearGround?.Invoke();
  }

  private void AboveGround()
  {
    OnAboveGround?.Invoke();
  }

  private void GroundHit()
  {
    OnGroundHit?.Invoke();
  }

  public void Stick()
  {
    horizontalVelocityMagnitude = 0f;
    verticalVelocityMagnitude = 0f;
  }

  public void Bounce()
  {
    if (horizontalVelocityMagnitude == 0) return;

    isGrounded = false;
    timeTraveled = 0f;

    if (verticalVelocityMagnitude == 0)
    {
      horizontalVelocityMagnitude = 0;
      OnBounceEnd?.Invoke();
    }

    verticalVelocityMagnitude = Mathf.Max(0, bounceForce - bounceForceReductionStep * bouncedTimes);

    bouncedTimes += 1;
  }
}
