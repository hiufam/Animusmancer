
public class Knight : Entity
{
  public override RoleType RType => RoleType.Knight;

  public override void Destruct()
  {
    KnightsPool.Instance.pool.Release(this);
  }
}
