using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

public class ScoreScript : MonoBehaviour
{

    private int[] rankMargin = { 950000, 900000, 800000, 700000, 500000 };
    // Start is called before the first frame update
    void Start()
    {
        int id = MainMenu.songId;
        string filePath = Path.Combine(Application.streamingAssetsPath, $"songmeta {id}.txt");
        if (!File.Exists(filePath)) return;

        string[] lines = File.ReadAllLines(filePath);
        int currentScore = GetTotalScore();

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("Name"))
            {
                string name = lines[i].Split(':')[1].Trim();
                GameObject.Find("SongDescr").GetComponent<TMPro.TextMeshProUGUI>().text = name;
            }
        }

        Debug.Log(string.Join(", ", MasterScript.Scores));
        GameObject.Find("320s").GetComponent<TMPro.TextMeshProUGUI>().text = MasterScript.Scores[350].ToString();
        GameObject.Find("300s").GetComponent<TMPro.TextMeshProUGUI>().text = MasterScript.Scores[300].ToString();
        GameObject.Find("200s").GetComponent<TMPro.TextMeshProUGUI>().text = MasterScript.Scores[200].ToString();
        GameObject.Find("100s").GetComponent<TMPro.TextMeshProUGUI>().text = MasterScript.Scores[100].ToString();
        GameObject.Find("50s").GetComponent<TMPro.TextMeshProUGUI>().text = MasterScript.Scores[50].ToString();
        GameObject.Find("misses").GetComponent<TMPro.TextMeshProUGUI>().text = MasterScript.Scores[0].ToString();
        // GameObject.Find("ACC").GetComponent<TMPro.TextMeshProUGUI>().text = GetAcc().ToString() + "%";
        GameObject.Find("TTL").GetComponent<TMPro.TextMeshProUGUI>().text = GetTotalScore().ToString();
        GameObject.Find("Rank").GetComponent<TMPro.TextMeshProUGUI>().text = GetRank();

        UpdateBestScore();
    }

    void UpdateBestScore()
    {
        int id = MainMenu.songId;
        string filePath = Path.Combine(Application.streamingAssetsPath, $"songmeta {id}.txt");
        if (!File.Exists(filePath)) return;

        string[] lines = File.ReadAllLines(filePath);
        int currentScore = GetTotalScore();

        for (int i = 0; i < lines.Length; i++)
        {
            if (lines[i].StartsWith("Best"))
            {
                int best = int.Parse(lines[i].Split(':')[1].Trim());
                if (currentScore > best)
                {
                    lines[i] = lines[i].Split(':')[0] + ": " + currentScore.ToString();
                    File.WriteAllLines(filePath, lines);
                }
                return;
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Retry() {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Main");
    }

    public void Back()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }

    public float GetAcc()
    {
        int totalNotes = MasterScript.Scores.Values.Sum();
        if (totalNotes == 0) return 100.0f;
        float weightedScore = MasterScript.Scores.Sum(kvp => (kvp.Key == 350 ? 300 : kvp.Key) * kvp.Value);
        return weightedScore / (totalNotes * 300) * 100.0f;
    }

    public int GetTotalScore()
    {
        if (MasterScript.maxScore == 0) return 0;
        return (int)(MasterScript.playerScore / MasterScript.maxScore * 1000000);
    }

    public string GetRank()
    {
        int score = GetTotalScore();
        if (score >= rankMargin[0]) return "EX";
        if (score >= rankMargin[1]) return "A";
        if (score >= rankMargin[2]) return "B";
        if (score >= rankMargin[3]) return "C";
        if (score >= rankMargin[4]) return "D";
        return "F";
    }
}
