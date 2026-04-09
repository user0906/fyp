using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EarlyController : MonoBehaviour
{
    // Start is called before the first frame update

    private MasterScript masterScript;

    private TextMeshProUGUI textMesh;
    private int early = 0;
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        masterScript = FindObjectOfType<MasterScript>();
    }

    // Update is called once per frame
    void Update()
    {
        early = masterScript.GetEarly();
        textMesh.text = early.ToString();
    }
}
