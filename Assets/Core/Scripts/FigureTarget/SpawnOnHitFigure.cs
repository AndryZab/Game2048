using System.Collections.Generic;
using UnityEngine;

public class SpawnOnHitFigure : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent<FigureBase>(out FigureBase other))
        {
            if (!other.hasCollided)
            {
                GameManager.Instance.SpawnFigure();
                other.hasCollided = true;
            }
        }
    }
}
