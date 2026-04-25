using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;

    public GameObject ScoreUi;

    [Header("Class")]
    public Image image;
    public Sprite A;
    public Sprite B;
    public Sprite C;

    [Header("Time")]
    public TextMeshProUGUI timeScoreText;
    public float timeScore;
    private bool isBossAlive = true;

    [Header("Kill")]
    public TextMeshProUGUI killScoreText;
    public int killScore;

    [Header("Miss")]
    public TextMeshProUGUI missScoreText;
    public int missScore;

    [Header("Hit")]
    public TextMeshProUGUI hitScoreText;
    public int hitScore;

    [Header("total")]
    public TextMeshProUGUI totalScoreText;
    public int totalScore;

    void Awake()
    {
        if(instance == null) ScoreManager.instance = this;
    }

    private void Update()
    {
        if(isBossAlive)
            timeScore += Time.deltaTime;
    }

    public void AddKillScore(int pensions)
    {
        killScore += pensions;
    }

    public void AddMissScore(int pensions)
    {
        missScore += pensions;
    }

    public void AddHitScore(int pensions)
    {
        hitScore += pensions;
    }

    public void Evaluation()
    {
        ScoreUi.SetActive(true);
        StartCoroutine(EvaluationCoroutine());
    }

    public IEnumerator EvaluationCoroutine()
    {
        isBossAlive = false;

        timeScore = 3000 - timeScore*10;

        yield return new WaitForSecondsRealtime(1);
        timeScoreText.text = Mathf.RoundToInt(timeScore).ToString() + "$";

        yield return new WaitForSecondsRealtime(1);
        killScoreText.text = Mathf.RoundToInt(killScore).ToString() + "$";

        yield return new WaitForSecondsRealtime(1);
        missScoreText.text = Mathf.RoundToInt(missScore).ToString() + "$";

        yield return new WaitForSecondsRealtime(1);
        hitScoreText.text = Mathf.RoundToInt(hitScore).ToString() + "$";

        yield return new WaitForSecondsRealtime(1.5f);
        totalScore =  Mathf.RoundToInt(timeScore) + killScore - missScore - hitScore;
        totalScoreText.text = Mathf.RoundToInt(totalScore).ToString() + "$";

        yield return new WaitForSecondsRealtime(3f);
        if (totalScore < 1000) image.sprite = C;
        else if (totalScore < 2000) image.sprite = B;
        else image.sprite = A;
    }
}
