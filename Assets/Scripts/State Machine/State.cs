public abstract class State
{
  protected StateContext stateContext;
  
  public void SetContext(StateContext stateContext)
  {
    this.stateContext = stateContext;
  }

  public virtual void OnEnter() {}
  public virtual void OnExist() {}
  public virtual void OnFixedUpdate() {}
  public virtual void OnUpdate() {}
}
