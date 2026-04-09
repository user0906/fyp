using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ComboController : MonoBehaviour
{
    private int combo = 0;
    private TextMeshProUGUI textMesh;
    private Animator animator;
    private MasterScript masterScript;
    
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        animator = GetComponent<Animator>();
        masterScript = FindObjectOfType<MasterScript>();
    }

    void Update()
    {
        int newCombo = masterScript.GetCombo();
        if (newCombo != combo)
        {
            combo = newCombo;
            textMesh.text = combo.ToString();
        }
    }
}
