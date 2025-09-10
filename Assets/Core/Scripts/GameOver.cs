using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design;
using UnityEngine;

public class GameOver : MonoBehaviour
{
    public static GameOver Instance { get; private set; }
    private void Awake()
    {
        Instance = this;
    }

    public Action <bool> OnGameEnded;
    [SerializeField] private GameObject panelGameOver;

    private void OnTriggerStay(Collider collider)
    {
        if (collider.gameObject.TryGetComponent<FigureBase>(out FigureBase other))
        {
            if (other.hasCollided)
            {
                panelGameOver.SetActive(true);
                OnGameEnded?.Invoke(true);
               

            }
        }
    }

}
