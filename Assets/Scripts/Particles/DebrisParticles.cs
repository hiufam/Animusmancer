using Unity.Mathematics;
using UnityEngine;

public class DebrisParticles : MonoBehaviour
{
  [Header("Attributes")]
  public ExplosionDebris explosionDebrisPrefab;
  public float radius = 1f;
  public int amount = 5;
  public float2 force = new float2(3f, 5f);
  public float2 angle = new float2(15f, 30f);

  public void SpawnDebrisParcticles(Vector2 position)
  {
    for (int i = 0; i < amount; i++)
    {
      InitializeDebris(position, GetRandomDirection());
    }
  }
  private Vector2 GetRandomDirection()
  {
    float x = UnityEngine.Random.Range(-radius, radius);
    float y = UnityEngine.Random.Range(-radius, radius);

    return new Vector2(x, y).normalized;
  }

  private void InitializeDebris(Vector2 position, Vector2 direction)
  {
    ExplosionDebris explosionDebris = Instantiate(explosionDebrisPrefab, position, Quaternion.identity);
    explosionDebris.Initialize(direction, UnityEngine.Random.Range(force.x, force.y), UnityEngine.Random.Range(angle.x, angle.y) * Mathf.Deg2Rad);
  }
}
