
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameDirector : MonoBehaviour
{
    GameObject timerNext;
    GameObject pointNext;

    float time = 60.0f;
    int point = 0;

    // 關卡控制
    int level = 1;
    bool isPlaying = false;

    // 每關通過所需分數
    int[] targetScores = { 1000, 1500, 2000 };

    // UI
    public GameObject startPanel;
    public GameObject resultPanel;
    public TextMeshProUGUI resultText;

    public Button startButton;
    public Button retryButton;
    public Button nextButton;

    // 生成器
    public itemGenerator generator;

    public void getApple()
    {
        if (!isPlaying) return;

        this.point += 100;
    }

    public void getBomb()
    {
        if (!isPlaying) return;

        this.point /= 2;
    }

    void Start()
    {
        this.timerNext = GameObject.Find("Time");
        this.pointNext = GameObject.Find("Point");

        startPanel.SetActive(true);
        resultPanel.SetActive(false);

        generator.SetGenerating(false);

        startButton.onClick.AddListener(StartGame);
        retryButton.onClick.AddListener(RetryLevel);
        nextButton.onClick.AddListener(NextLevel);
    }

    void Update()
    {
        if (isPlaying)
        {
            this.time -= Time.deltaTime;

            if (this.time <= 0)
            {
                this.time = 0;
                EndLevel();
            }
        }

        this.timerNext.GetComponent<TextMeshProUGUI>().text =
            "Time : " + this.time.ToString("F1");

        this.pointNext.GetComponent<TextMeshProUGUI>().text =
            this.point.ToString() + " point";
    }

    // 按下開始遊戲
    void StartGame()
    {
        level = 1;
        startPanel.SetActive(false);
        BeginLevel();
    }

    // 重新挑戰目前關卡
    void RetryLevel()
    {
        resultPanel.SetActive(false);
        BeginLevel();
    }

    // 進入下一關
    void NextLevel()
    {
        if (level >= 3) return;

        level++;
        resultPanel.SetActive(false);
        BeginLevel();
    }

    // 開始關卡
    void BeginLevel()
    {
        point = 0;
        time = 60.0f;
        isPlaying = true;

        if (level == 1)
            generator.setParameter(5.0f, -0.1f, 2, 1);

        else if (level == 2)
            generator.setParameter(4.0f, -0.15f, 2, 2);

        else if (level == 3)
            generator.setParameter(3.0f, -0.2f, 3, 3);

        generator.ResetTimer();
        generator.SetGenerating(true);
    }

    // 時間結束，進行結算
    void EndLevel()
    {
        isPlaying = false;
        generator.SetGenerating(false);

        resultPanel.SetActive(true);

        if (point >= targetScores[level - 1])
        {
            if (level < 3)
            {
                resultText.text =
                    "Level " + level + " Pass! \nPoint: " + point;

                retryButton.gameObject.SetActive(false);
                nextButton.gameObject.SetActive(true);
            }
            else
            {
                resultText.text =
                    "Complete! \nFinal Point: " + point;

                retryButton.gameObject.SetActive(false);
                nextButton.gameObject.SetActive(false);
            }
        }
        else
        {
            resultText.text =
                "Lose! \nPoint: " + point +
                "\nIdeal Point: " + targetScores[level - 1];

            retryButton.gameObject.SetActive(true);
            nextButton.gameObject.SetActive(false);
        }
    }
}
