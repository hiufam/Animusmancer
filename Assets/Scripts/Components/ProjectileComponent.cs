using UnityEngine;
using UnityEngine.Events;

// https://www.youtube.com/watch?v=6iS0qbSbKuw&t=752s
// https://phys.libretexts.org/Bookshelves/University_Physics/Physics_(Boundless)/3%3A_Two-Dimensional_Kinematics/3.3%3A_Projectile_Motion
public class ProjectileComponent : MonoBehaviour
{
  [Header("Attributes")]
  public bool rotateActualObject = true;
  public bool rotateProjectedObject = true;
  public float downForce = 10f;
  public float nearGroundThreshold = 0.1f;
  public Vector2 projectedObjectOffset = Vector2.zero;

  [Header("Bounce Attributes")]
  public float bounceForce = 1f;
  public float bounceForceReductionStep = 0.1f;

  [Header("Bound Particles")]
  public ParticleSystem boundPartciles;

  [Header("Events")]
  public UnityEvent OnGroundHit;
  public UnityEvent OnNearGround;
  public UnityEvent OnAboveGround;
  public UnityEvent OnBounceEnd;
  public UnityEvent OnBounceStart;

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
    initPosition = (Vector2)transform.position;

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

      float newY = actualObject.position.y + heightDisplacement + projectedObjectOffset.y;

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
    float angle = Mathf.Atan2(dir.y, dir.x * projectedObject.localScale.x) * Mathf.Rad2Deg;
    Quaternion rotation = Quaternion.Euler(new Vector3(0, 0, angle));
   
    if (rotateActualObject)
    {
      actualObject.rotation = rotation;
    }

    if (rotateProjectedObject)
    {
      projectedObject.rotation = rotation;
    }
  }

  private void CheckGroundHit()
  {
    if (projectedObject.position.y - projectedObjectOffset.y - actualObject.position.y < 0 && !isGrounded)
    {
      projectedObject.position = (Vector2)actualObject.position + projectedObjectOffset;
      isGrounded = true;

      GroundHit();
    }
  }

  private void CheckNearGround()
  {
    if (isGrounded) return;
    if (projectedObject.position.y - projectedObjectOffset.y - actualObject.position.y < nearGroundThreshold)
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

    verticalVelocityMagnitude = Mathf.Max(0, bounceForce - bounceForceReductionStep * bouncedTimes);

    if (verticalVelocityMagnitude <= 0)
    {
      isGrounded = true;

      horizontalVelocityMagnitude = 0;
      OnBounceEnd?.Invoke();
    }
    else
    {
      isGrounded = false;
      timeTraveled = 0f;

      // Note to self: Move this up a bit so it does not count as grounded
      projectedObject.position += 0.01f * Vector3.up;
      OnBounceStart?.Invoke();
      
      bouncedTimes += 1;
    }

  }

  public void InstantiateBoundParticle()
  {
    if (boundPartciles == null) return;
    Instantiate(boundPartciles, projectedObject.transform.position, Quaternion.identity);
  }
}
