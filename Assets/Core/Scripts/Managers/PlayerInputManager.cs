using System.Collections;
using UnityEngine;

public class PlayerInputManager : MonoBehaviour
{
    [SerializeField] private float dragSpeed = 10f;
    [SerializeField] private float launchForce = 15f;
    [SerializeField] private GameOver gameOver;
    public IMovable activeCube { get; private set; }
    private Vector2 lastInputPos;
    private bool isDragging = false;
    private bool coroutineIsStarted = false;
    private bool isGameEnded = false;
    private void Start()
    {
        gameOver.OnGameEnded += GameEnded;
    }
    private void GameEnded(bool value)
    {
       isGameEnded = value;
    }
    void Update()
    {
        if (activeCube == null || isGameEnded) return;
        if (Input.touchCount > 0)
        {
            HandleTouchInput();
        }
        else
        {
            HandleMouseInput();
        }

    }
   
    private void HandleTouchInput()
    {
        Touch touch = Input.GetTouch(0);

        switch (touch.phase)
        {
            case TouchPhase.Began:
                isDragging = true;
                lastInputPos = touch.position;
                break;

            case TouchPhase.Moved:
                if (isDragging)
                {
                    Vector2 delta = touch.position - lastInputPos;
                    float deltaX = delta.x / Screen.width * dragSpeed;
                    activeCube.Move(deltaX);
                    lastInputPos = touch.position;
                }
                break;

            case TouchPhase.Ended:
            case TouchPhase.Canceled:
                if (isDragging)
                {
                    activeCube.Launch(Vector3.forward * launchForce);
                    activeCube = null;
                    isDragging = false;
                }
                break;
        }
    }

    private void HandleMouseInput()
    {
        if (Input.GetMouseButtonDown(0))
        {
            isDragging = true;
            lastInputPos = Input.mousePosition;
        }
        else if (Input.GetMouseButtonUp(0))
        {
            if (isDragging)
            {
                activeCube.Launch(Vector3.forward * launchForce);
                activeCube = null;
                isDragging = false;
            }
        }
        else if (Input.GetMouseButton(0) && isDragging)
        {
            Vector2 currentPos = Input.mousePosition;
            Vector2 delta = currentPos - lastInputPos;
            float deltaX = delta.x / Screen.width * dragSpeed;
            activeCube.Move(deltaX);
            lastInputPos = currentPos;
        }
    }
    public void SetActiveFigure(IMovable figure)
    {
        activeCube = figure;

        if (figure is FigureBase c)
            c.OnDestroyedFigure += OnActiveFigureDestroyed;
    }

    private void OnActiveFigureDestroyed(FigureBase figure)
    {
        if ((UnityEngine.Object)activeCube == (UnityEngine.Object)figure)
            activeCube = null;
    }


}
