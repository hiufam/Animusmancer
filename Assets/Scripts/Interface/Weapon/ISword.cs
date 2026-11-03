using System;
using UnityEngine;

public interface ISword
{
  public event Func<Collider2D, bool> OnContact;
}
