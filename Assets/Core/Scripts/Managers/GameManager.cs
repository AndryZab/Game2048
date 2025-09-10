using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private GameObject FigurePrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private PlayerInputManager inputManager;

    [SerializeField] private TextMeshProUGUI scoreText;
    public int currentScore { get; private set; } = 0;
    private void Awake()
    {
        if (Instance != null) Destroy(gameObject);
        else Instance = this;
    }

    private void Start()
    {
        SpawnFigure();
    }

    public void SpawnFigure()
    {
        if (inputManager.activeCube != null) return;
        GameObject cubeObj = Instantiate(FigurePrefab, spawnPoint.position, Quaternion.identity);
        FigureBase figure = cubeObj.GetComponent<FigureBase>();
        figure.OnMergedFigure += args =>
        {
            AddScore(args._score);
        };
        inputManager.SetActiveFigure(figure);
    }
    public void AddScore(int value)
    {
        currentScore += value;
        scoreText.text = "Score: " + currentScore.ToString();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            Time.timeScale = 0.1f;
        }
        else if (Input.GetKeyDown(KeyCode.G))
        {
            Time.timeScale = 1f;
        }
    }
}
