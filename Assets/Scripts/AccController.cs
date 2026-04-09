using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class AccController : MonoBehaviour
{
    // Start is called before the first frame update
    private MasterScript masterScript;

    private TextMeshProUGUI textMesh;
    private float acc = 0.0f;
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        masterScript = FindObjectOfType<MasterScript>();
    }

    // Update is called once per frame
    void Update()
    {
        acc = masterScript.GetAcc();
        textMesh.text = acc.ToString("F2") + " %";
    }
}
