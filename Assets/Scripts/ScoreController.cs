using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ScoreController : MonoBehaviour
{
    // Start is called before the first frame update
    private TextMeshProUGUI textMesh;
    private Animator animator;
    private Dictionary<int, Color> scoreColors = new Dictionary<int, Color>
    {
        { 350, new Color(0.77f, 0.54f, 0.98f) },
        { 300, Color.yellow },
        { 200, Color.green },
        { 100, new Color(1f, 0.75f, 0.8f) },
        { 50, Color.grey },
        { 0, Color.red }
    };
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {

    }
    
    public void PopScore(int score)
    {
        textMesh.text = score == 0 ? "MISS" : score.ToString();
        textMesh.color = scoreColors[score];
        animator.Play("Score", 0, 0f);
    }
}
