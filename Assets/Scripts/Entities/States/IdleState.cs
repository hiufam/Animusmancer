public class IdleState : State
{
  public Entity entity;

  public IdleState(Entity entity)
  {
    this.entity = entity;
  }

  public override void OnEnter()
  {
  }

  public override void OnExist()
  {
  }

  public override void OnUpdate()
  {
    entity.FindMoveTarget();
  }
}
