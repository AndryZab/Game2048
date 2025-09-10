using UnityEngine;
using TMPro;

public abstract class FigureVisualBase : MonoBehaviour
{
    [SerializeField] protected GameObject parentOfTextsNumber;

    protected TextMeshProUGUI[] texts;
    protected Renderer cubeRenderer;
    [SerializeField] protected int variationsPerColor = 7;
    protected FigureBase figureBase;
    protected Color[] baseColors = new Color[]
    {
        Color.red,
        Color.blue,
        Color.green,
        Color.yellow,
        Color.magenta
    };


    private void Awake()
    {
        texts = parentOfTextsNumber.GetComponentsInChildren<TextMeshProUGUI>();
        cubeRenderer = GetComponent<Renderer>();
    }
    private void Start()
    {
        Initialize();
    }
    protected virtual void Initialize()
    {
        figureBase = GetComponent<FigureBase>();
        UpdateVisualInit(figureBase._value);
        figureBase.OnMergedFigure += args =>
        {
            UpdateMergedVisual(args._value);
        };
    }
    public virtual void UpdateVisualInit(int value)
    {
        UpdateText(value);
        UpdateColor(value);
    }
    public virtual void UpdateMergedVisual(int value)
    {
        UpdateText(value);
        UpdateColor(value);
    }
    public virtual void UpdateText(int value)
    {
        foreach (var text in texts)
            text.text = value.ToString();
    }

    public virtual void UpdateColor(int value)
    {
        if (cubeRenderer == null) return;

        int power = Mathf.RoundToInt(Mathf.Log(value, 2));
        int baseIndex = (power - 1) % baseColors.Length;
        Color baseColor = baseColors[baseIndex];

        int stepInColor = (power - 1) / baseColors.Length;
        float t = Mathf.Clamp01((float)stepInColor / (variationsPerColor - 1));

        Color lightColor = Color.Lerp(Color.white, baseColor, 0.25f);
        Color darkColor = baseColor;

        Color finalColor = Color.Lerp(lightColor, darkColor, t);

        cubeRenderer.material.color = finalColor;
    }

}
