using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    public Scorer scorer;
    public TextMeshProUGUI showScore;
    void Update()
    {
        UpdateScore(scorer);
    }
    void UpdateScore(Scorer scorer)
    {
        showScore.text = "Score: " + scorer.score.ToString();
    }
}
