using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LateController : MonoBehaviour
{
    // Start is called before the first frame update

    private MasterScript masterScript;

    private TextMeshProUGUI textMesh;
    private int late = 0;
    void Start()
    {
        textMesh = GetComponent<TextMeshProUGUI>();
        masterScript = FindObjectOfType<MasterScript>();
    }

    // Update is called once per frame
    void Update()
    {
        late = masterScript.GetLate();
        textMesh.text = late.ToString();
    }
}