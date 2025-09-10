using UnityEngine;
using System;
using UnityEngine.SocialPlatforms.Impl;
public abstract class FigureBase : MonoBehaviour, IMovable
{
    public int _value { get; protected set; }
    [SerializeField] protected float mergeImpulseThreshold = 2f;
    [SerializeField] protected float mergeForce = 7;
    [SerializeField] protected float xLimit = 2.3f;
    protected Rigidbody figureRb;
    protected bool isLaunched = false;
    public event Action<FigureBase> OnDestroyedFigure;
    public event Action<MergedEventArgs> OnMergedFigure;

    public bool isCollided { get; private set; } = false;
    public bool hasCollided  = false;

    protected bool isMerging = false;
    protected abstract void MergeSound();

    private void Awake()
    {
        figureRb = GetComponent<Rigidbody>();
    }
    private void Start()
    {
        Initialize();

    }
    private void OnDestroyFigure(FigureBase figure)
    {
        OnDestroyedFigure?.Invoke(figure);
    }
    private void OnMergeFigure(int value, int score)
    {
        OnMergedFigure?.Invoke(new MergedEventArgs(value, score));
    }
    public void SetCollided(bool value)
    {
        isCollided = value;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (!isLaunched || isMerging) return;

        if (collision.gameObject.TryGetComponent<FigureBase>(out FigureBase other))
        {
            Merge(other, collision);
        }
    }

    protected virtual void Merge(FigureBase other, Collision collision)
    {
        if (other.isMerging) return;

        if (other._value == _value && collision.relativeVelocity.magnitude >= mergeImpulseThreshold &&
            GetInstanceID() > other.GetInstanceID())
        {
            figureRb.freezeRotation = false;
            isMerging = true;
            other.isMerging = true;

            _value *= 2;
            figureRb.AddForce(Vector3.up * mergeForce, ForceMode.Impulse);
            int score = _value / 2;

            HandleMergeFigure(_value, score);

            HandleDestroyFigure(other);
            MergeSound();
            isMerging = false;
        }
    }

    protected virtual void HandleMergeFigure(int value, int score)
    {
        OnMergeFigure(value, score);
    }
    protected virtual void HandleDestroyFigure(FigureBase obj)
    {
        OnDestroyFigure(obj);
        Destroy(obj.gameObject);
    }
    public virtual void Move(float deltaX)
    {
        if (isLaunched) return;

        Vector3 newPos = transform.position + Vector3.right * deltaX;
        newPos.x = Mathf.Clamp(newPos.x, -xLimit, xLimit);

        transform.position = newPos;
    }


    public virtual void Launch(Vector3 force)
    {
        if (isLaunched) return;
        isLaunched = true;
        figureRb.AddForce(force, ForceMode.Impulse);
    }

    protected virtual void Initialize()
    {
        _value = UnityEngine.Random.value <= 0.75f ? 2 : 4;
    }
}
