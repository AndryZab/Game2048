using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public interface IMovable
{
    void Move(float deltaX);
    void Launch(Vector3 force);
}
