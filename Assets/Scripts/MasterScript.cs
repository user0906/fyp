using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

public class NoteData
{
    public int id;
    public float time;
    public float timeR;
    public int type;
    public int state = 0;
    // 0 = not hold, 1 = hold, 2 = break

    public NoteData(int id, int type, float time, float timeR)
    {
        this.id = id;
        this.type = type;
        this.time = time;
        this.timeR = timeR;
    }
}

public class FlickData
{
    public int id;
    public int type;
    public float time;
    public float timeR;
    public float pos;
    public float posR;
    public int state = 0;
    // 0 = not hold, 1 = hold, 2 = break

    public FlickData(int id, int type, float pos, float posR, float time, float timeR)
    {
        this.id = id;
        this.type = type;
        this.pos = pos;
        this.posR = posR;
        this.time = time;
        this.timeR = timeR;
    }
}

public class MasterScript : MonoBehaviour
{
    public GameObject notePrefab;
    public GameObject noteTailPrefab;
    public GameObject noteScrollerPrefab;
    public GameObject buttonPrefab;
    public GameObject flickPrefab;
    public GameObject flickTailPrefab;
    public GameObject flickButtonPrefab;
    public float scrollSpeed;
    private float[] colPositions = { -5f, -3f, -1f, 1f, 3f, 5f };
    private float linePosition = -3.7f;

    private List<double> count = new List<double>();
    private int frameCounter = 0;

    private List<Dictionary<string, object>> notesList = new List<Dictionary<string, object>>();
    private List<NoteData>[] cols = new List<NoteData>[6]; // Index 0 unused, 1-6 for columns
    private List<FlickData>[] flickCol = new List<FlickData>[1];
    private float[] timingWindows = { 0.016f, 0.043f, 0.073f, 0.103f, 0.127f };
    private float startTime = 0f;
    private GameObject Notes;
    private int[] releaseFlag = { 0, 0, 0, 0, 0, 0, 0 };
    public static float playerScore = 0;
    public static float maxScore = 0;
    private int combo = 0;
    private int early = 0;
    private int late = 0;
    private SpriteMask[] colMasks = new SpriteMask[6];
    private GameObject[] dummyNotes = new GameObject[6];
    private GameObject flickButtonObj;
    private Color mainColor;
    private Color subColor;
    private Color flickColor;
    private float bufferTime = 0f;
    private AudioSource audioSource;
    private AudioClip audioClip;
    private float loadingDelay = 2f;
    private float audioOffset = 0.15f;
    private bool audioPlayed = false;
    private bool loaded = false;
    private float latency = 0f;
    private List<float> latencyMeasurements = new List<float>();
    private ScoreController scoreController;
    public static Dictionary<int, int> Scores = new Dictionary<int, int> { { 350, 0 }, { 300, 0 }, { 200, 0 }, { 100, 0 }, { 50, 0 }, { 0, 0 } };
    private List<Animator> effectAnimators = new List<Animator>();

    void Start()
    {
        Scores = new Dictionary<int, int> { { 350, 0 }, { 300, 0 }, { 200, 0 }, { 100, 0 }, { 50, 0 }, { 0, 0 } };
        playerScore = 0;
        maxScore = 0;
        
        Application.targetFrameRate = 288;
        Time.fixedDeltaTime = 0.001f;

        ColorUtility.TryParseHtmlString("#FFFFFF", out mainColor);
        ColorUtility.TryParseHtmlString("#c58af9", out subColor);
        ColorUtility.TryParseHtmlString("#FFD700", out flickColor);

        scoreController = FindObjectOfType<ScoreController>();
        // here
        for (int i = 0; i <= 5; i++)
        {
            GameObject effect = GameObject.Find("Effect_" + i);
            if (effect != null)
                effectAnimators.Add(effect.GetComponent<Animator>());
        }

        Notes = Instantiate(noteScrollerPrefab);
        Notes.GetComponent<NotesScroller>().scrollSpeed = scrollSpeed;

        // Initialize column lists
        for (int i = 0; i < 6; i++)
        {
            cols[i] = new List<NoteData>();
        }
        for (int i = 0; i < 1; i++)
        {
            flickCol[i] = new List<FlickData>();
        }

        int songId = MainMenu.songId;
        LoadNotesFromFile(songId);

        // Spawn objects based on notesList
        int uniqueId = 0;
        foreach (var note in notesList)
        {
            int col = (int)note["col"];
            int type = (int)note["type"];
            float time = (float)note["time"];
            float timeR = (float)note["timeR"];

            float spawnY = time * scrollSpeed * 0.69f + linePosition;

            if (col == 6)
            {
                float pos  = (float)note["pos"];
                float posR = (float)note["posR"];
                if (type == 0)
                {
                    GameObject flickObj = Instantiate(flickPrefab, new Vector3(pos, spawnY, -4), Quaternion.Euler(0, 0, 0));
                    flickObj.name = "Flick_" + uniqueId;
                    flickObj.transform.SetParent(Notes.transform);
                    flickObj.GetComponent<SpriteRenderer>().color = flickColor;
                } else if (type == 1)
                {
                    float spawnY2 = timeR * scrollSpeed * 0.69f + linePosition;

                    GameObject flickTailObj = Instantiate(flickTailPrefab, new Vector3(pos, spawnY, -3), Quaternion.Euler(0, 0, 0));
                    flickTailObj.name = "FlickTail_" + uniqueId;
                    flickTailObj.transform.SetParent(Notes.transform);
                    flickTailObj.GetComponent<FlickTailScript>().setTail(spawnY2 - spawnY, posR - pos);
                }

                flickCol[0].Add(new FlickData(uniqueId, type, pos, posR, time, timeR));
            }
            else if (col < 6)
            {
                GameObject noteObj = Instantiate(notePrefab, new Vector3(colPositions[col], spawnY, -2), Quaternion.Euler(0, 0, 0));
                noteObj.name = "Note_" + uniqueId;
                noteObj.transform.SetParent(Notes.transform);
                noteObj.GetComponent<SpriteRenderer>().color = (col == 1 || col == 4) ? subColor : mainColor;

                if (type == 1)
                {
                    float spawnY2 = timeR * scrollSpeed * 0.69f + linePosition;

                    GameObject noteTailObj = Instantiate(noteTailPrefab, new Vector3(colPositions[col], spawnY2, -1), Quaternion.Euler(0, 0, 0));
                    noteTailObj.name = "NoteTail_" + uniqueId;
                    noteTailObj.transform.SetParent(Notes.transform);
                    noteTailObj.GetComponent<SpriteRenderer>().color = (col == 1 || col == 4) ? subColor * 0.83f : mainColor * 0.83f;
                    noteTailObj.GetComponent<NoteTailScript>().setLength(spawnY2 - spawnY);
                }

                cols[col].Add(new NoteData(uniqueId, type, time, timeR));
            }
            
            uniqueId++;
        }

        Key[] buttonKeys = { Key.A, Key.S, Key.D, Key.L, Key.Semicolon, Key.Quote };
        Key flickKey = Key.Space;
        Texture2D maskTexture = new Texture2D(256, 256);
        for (int x = 0; x < 256; x++)
            for (int y = 0; y < 256; y++)
                maskTexture.SetPixel(x, y, Color.white);
        maskTexture.Apply();

        for (int i = 0; i < 6; i++)
        {
            GameObject buttonObj = Instantiate(buttonPrefab, new Vector3(colPositions[i], linePosition, 0), Quaternion.Euler(0, 0, 90));
            buttonObj.name = "Button_" + i;

            buttonObj.GetComponent<ButtonController>().id = i;
            buttonObj.GetComponent<ButtonController>().key = buttonKeys[i];
            buttonObj.GetComponent<ButtonController>().color = mainColor * 0.83f;
            buttonObj.GetComponent<ButtonController>().colorPressed = mainColor;

            // Create sprite mask for this column
            GameObject maskObj = new GameObject("ColumnMask_" + i);
            maskObj.transform.position = new Vector3(colPositions[i], linePosition, 0);
            colMasks[i] = maskObj.AddComponent<SpriteMask>();

            // Create rectangle sprite for mask
            Sprite maskSprite = Sprite.Create(maskTexture, new Rect(0, 0, 256, 256), new Vector2(0.5f, 1f));
            colMasks[i].sprite = maskSprite;
            colMasks[i].enabled = false;

            // Create note object on top of button
            dummyNotes[i] = Instantiate(notePrefab, new Vector3(colPositions[i], linePosition, -2), Quaternion.Euler(0, 0, 0));
            dummyNotes[i].name = "DummyNote_" + i;
            dummyNotes[i].GetComponent<SpriteRenderer>().color = (i == 1 || i == 4) ? subColor : mainColor;
            dummyNotes[i].SetActive(false);
        }
        flickButtonObj = Instantiate(flickButtonPrefab, new Vector3(0, linePosition, -3), Quaternion.Euler(0, 0, 0));
        flickButtonObj.name = "FlickButton_0";
        flickButtonObj.GetComponent<FlickButtonController>().key = flickKey;
        GameObject flickEffectObj = Instantiate(noteTailPrefab, new Vector3(0, linePosition + 5, -2), Quaternion.Euler(0, 0, 0));
        flickEffectObj.transform.localScale = new Vector3(2f, 1f, 1f);
        flickEffectObj.name = "flickEffect_0";
        flickEffectObj.transform.SetParent(flickButtonObj.transform);
        flickEffectObj.GetComponent<SpriteRenderer>().color = flickColor * 0.5f;
        flickEffectObj.GetComponent<NoteTailScript>().setLength(5);

        StartCoroutine(LoadAudio(songId));
    }

    private float endTime = 0f;

    // Update is called once per frame
    void Update()
    {
        if (startTime > 0 && cols.All(c => c.Count == 0) && flickCol.All(c => c.Count == 0))
        {
            if (endTime == 0f)
            {
                endTime = Time.unscaledTime;
            }
            else if (Time.unscaledTime - endTime >= 4f)
            {
                UnityEngine.SceneManagement.SceneManager.LoadScene("Scoreboard");
            }
        }

        if (Keyboard.current.escapeKey.isPressed)
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene("Scoreboard");
        }
    }

    private void TriggerHitEffect(int index)
    {
        Debug.Log(index);
        if (index >= 0 && index < effectAnimators.Count && effectAnimators[index] != null)
            effectAnimators[index].Play("Hit", 0, 0f);
    }

    void FixedUpdate()
    {
        if (loaded && startTime == 0)
        {
            InitializeGame();
        }
        if (!audioPlayed && startTime > 0 && audioSource != null && audioClip != null && startTime + loadingDelay <= Time.unscaledTime)
        {
            PlayAudio();
            audioPlayed = true;
        }

        count.Add(Math.Round(Time.unscaledTime, 3));
        frameCounter++;
        if (frameCounter >= 1000)
        {
            // Debug.Log(string.Join(", ", count));
            frameCounter = 0;
        }
        for (int i = 0; i < flickCol.Length; i++)
        {
            var col = flickCol[i];
            if (col.Count == 0 || startTime == 0) continue;
            if (col[0].type == 0 && col[0].time + timingWindows[4] + startTime <= Time.unscaledTime)
            {
                OnFlickHit(0, 0, col[0].id);
                continue;
            }
            else if (col[0].type == 0 && col[0].time - timingWindows[4] + startTime <= Time.unscaledTime && Mathf.Abs(flickButtonObj.GetComponent<FlickButtonController>().pos - flickCol[0][0].pos) < 1) {
                OnFlickHit(350, col[0].time + startTime - Time.unscaledTime, col[0].id);
                continue;
            }
            if (col[0].type == 1 && col[0].timeR + timingWindows[4] + startTime <= Time.unscaledTime)
            {
                if (col[0].state == 0)
                {
                    AddScore(0);
                } else if (col[0].state == 1)
                {
                    AddScore(350);
                } else if (col[0].state == 2)
                {
                    AddScore(50);
                }
                Destroy(GameObject.Find("FlickTail_" + col[0].id));
                col.RemoveAt(0);
                continue;
            }

            var tail = GameObject.Find("FlickTail_" + col[0].id);

            if (col[0].type == 1 && col[0].time - timingWindows[4] + startTime <= Time.unscaledTime && col[0].timeR + startTime >= Time.unscaledTime)
            {
                if (releaseFlag[6] == 0 || Mathf.Abs(flickButtonObj.GetComponent<FlickButtonController>().pos - flickCol[0][0].pos) > 1)
                {
                    tail.GetComponent<FlickTailScript>().setColor(false);
                    bufferTime += Time.deltaTime;
                } else
                {
                    if (col[0].state == 0)
                    {
                        Debug.Log("holding");
                        col[0].state = 1;
                    }
                    tail.GetComponent<FlickTailScript>().setColor(true);
                    bufferTime = 0f;
                }
            }
            
            if (col[0].state == 1 && bufferTime >= 0.3f && col[0].time + timingWindows[4] + startTime <= Time.unscaledTime && col[0].timeR - timingWindows[4] + startTime >= Time.unscaledTime)
            {
                Debug.Log("u suck");
                col[0].state = 2;
            }
        }

        for (int i = 0; i < cols.Length; i++)
        {
            var col = cols[i];
            if (col.Count == 0 || startTime == 0) continue;

            //clean up obsolete notes
            if (col[0].type == 0 && col[0].time + timingWindows[4] + startTime <= Time.unscaledTime)
            {
                OnNoteHit(0, i, -timingWindows[4]);
                continue;
            }
            else if (col[0].type == 1 && col[0].time + timingWindows[4] + startTime <= Time.unscaledTime && col[0].state == 0)
            {
                col[0].state = 2;
                GameObject noteTail = GameObject.Find("NoteTail_" + col[0].id);
                if (noteTail != null)
                {
                    noteTail.GetComponent<SpriteRenderer>().color *= 0.69f;
                }
                OnLNoteHit(0, i, -timingWindows[4]);
                continue;
            }
            else if (col[0].type == 1 && col[0].timeR + timingWindows[4] + startTime <= Time.unscaledTime)
            {
                OnLNoteRelease(0, i);
                continue;
            }

            if (col[0].type == 1 && col[0].state == 1 && releaseFlag[i] == 0)
            {
                col[0].state = 2;
                GameObject noteTail = GameObject.Find("NoteTail_" + col[0].id);
                if (noteTail != null)
                {
                    noteTail.GetComponent<SpriteRenderer>().color *= 0.69f;
                }
                colMasks[i].enabled = false;
                dummyNotes[i].SetActive(false);
            }
        }

    }

    public void OnButtonPressed(int col, float time)
    {
        if (startTime == 0) return;

        if (cols[col].Count == 0) return;
        TriggerHitEffect(col);

        if (cols[col][0].type == 0)
        {
            float diff = Mathf.Abs(cols[col][0].time + startTime - time);
            if (diff <= timingWindows[0])
            {
                OnNoteHit(350, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[1])
            {
                OnNoteHit(300, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[2])
            {
                OnNoteHit(200, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[3])
            {
                OnNoteHit(100, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[4])
            {
                OnNoteHit(50, col, cols[col][0].time + startTime - time);
            }
        }
        else
        {
            float diff = Mathf.Abs(cols[col][0].time + startTime - time);
            if (diff <= timingWindows[0])
            {
                OnLNoteHit(350, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[1])
            {
                OnLNoteHit(300, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[2])
            {
                OnLNoteHit(200, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[3])
            {
                OnLNoteHit(100, col, cols[col][0].time + startTime - time);
            }
            else if (diff <= timingWindows[4])
            {
                OnLNoteHit(50, col, cols[col][0].time + startTime - time);
            }
        }

        releaseFlag[col] = 1;
    }

    public void OnButtonReleased(int col, float time)
    {
        if (startTime == 0) return;

        if (cols[col].Count == 0) return;

        if (cols[col][0].type == 1)
        {
            if (cols[col][0].timeR - timingWindows[4] + startTime <= time && cols[col][0].timeR + timingWindows[4] + startTime >= time && cols[col][0].state == 2)
            {
                OnLNoteRelease(50, col);
            }
            else if (cols[col][0].timeR - timingWindows[1] + startTime <= time && cols[col][0].timeR + timingWindows[1] + startTime >= time)
            {
                OnLNoteRelease(350, col);
            }
            else if (cols[col][0].timeR - timingWindows[2] + startTime <= time && cols[col][0].timeR + timingWindows[2] + startTime >= time)
            {
                OnLNoteRelease(300, col);
            }
            else if (cols[col][0].timeR - timingWindows[3] + startTime <= time && cols[col][0].timeR + timingWindows[3] + startTime >= time)
            {
                OnLNoteRelease(200, col);
            }
            else if (cols[col][0].timeR - timingWindows[4] + startTime <= time && cols[col][0].timeR + timingWindows[4] + startTime >= time)
            {
                OnLNoteRelease(100, col);
            }
        }

        releaseFlag[col] = 0;
    }
    public void OnFlick(float time)
    {
        if (startTime == 0) return;
        if (flickCol[0].Count == 0) return;

        if (flickCol[0][0].type == 0)
        {
            if (flickCol[0][0].time - timingWindows[4] + startTime <= time && flickCol[0][0].time + timingWindows[4] + startTime >= time && Mathf.Abs(flickButtonObj.GetComponent<FlickButtonController>().pos - flickCol[0][0].pos) < 1)
            {
                AddScore(350);
                Destroy(GameObject.Find("Flick_" + flickCol[0][0].id));
                flickCol[0].RemoveAt(0);
            }
        }
        // else
        // {
        //     if (flickCol[0][0].time - timingWindows[4] + startTime <= time && flickCol[0][0].time + timingWindows[4] + startTime >= time && Mathf.Abs(flickButtonObj.GetComponent<FlickButtonController>().pos - flickCol[0][0].pos) < 1)
        //     {
        //         if (flickCol[0][0].state == 0)
        //         {
        //             flickCol[0][0].state = 1;
        //             Destroy(GameObject.Find("Flick_" + flickCol[0][0].id));
        //         }
        //     } else if (flickCol[0][0].time - timingWindows[4] + startTime <= time && flickCol[0][0].timeR + timingWindows[4] + startTime >= time && Mathf.Abs(flickButtonObj.GetComponent<FlickButtonController>().pos - flickCol[0][0].pos) < 1)
        //     {
        //         // flicking visual
        //     }
        // }
        releaseFlag[6] = 1;
    }

    public void OnFlickRelease(float time)
    {
        if (startTime == 0) return;
        if (flickCol[0].Count == 0) return;

        // if (flickCol[0][0].type == 1)
        // {
        //     if (flickCol[0][0].timeR - timingWindows[4] + startTime <= time && flickCol[0][0].timeR + timingWindows[4] + startTime >= time && Mathf.Abs(flickButtonObj.GetComponent<FlickButtonController>().pos - flickCol[0][0].posR) < 1 && flickCol[0][0].state == 1)
        //     {
        //         // flick release
        //     }
        // }
        releaseFlag[6] = 0;
    }

    private void DestroyNote(int id, int col)
    {
        Destroy(GameObject.Find("Note_" + id));
        Destroy(GameObject.Find("NoteTail_" + id));
        cols[col].RemoveAt(0);
    }

    private void LoadNotesFromFile(int songId)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, $"song {songId}.txt");
        if (File.Exists(filePath))
        {
            string[] lines = File.ReadAllLines(filePath);
            foreach (string line in lines)
            {
                string[] parts = line.Split(',');
                if (parts.Length >= 4)
                {
                    var noteData = new Dictionary<string, object> {
                        { "col", int.Parse(parts[0]) },
                        { "type", int.Parse(parts[1]) },
                        { "time", float.Parse(parts[2]) + loadingDelay + audioOffset },
                        { "timeR", float.Parse(parts[3]) + loadingDelay + audioOffset }
                    };

                    if (parts.Length >= 6)
                    {
                        noteData.Add("pos", float.Parse(parts[4]));
                        noteData.Add("posR", float.Parse(parts[5]));
                    }
                    if (int.Parse(parts[1]) == 1) maxScore += 640;
                    else maxScore += 350;

                    notesList.Add(noteData);
                }
            }
            Debug.Log("maxscore " + maxScore);
        }
    }
    private void OnNoteHit(int score, int col, float diff)
    {
        if (score < 350)
        {
            if (diff > 0) early++;
            else late ++;
        }
        latencyMeasurements.Add(diff);
        if (latencyMeasurements.Count > 10)
            latencyMeasurements.RemoveAt(0);
        
        var sortedMeasurements = latencyMeasurements.OrderBy(x => x).ToList();
        int count = sortedMeasurements.Count;
        latency = count % 2 == 0 ? 
            (sortedMeasurements[count / 2 - 1] + sortedMeasurements[count / 2]) / 2 : 
            sortedMeasurements[count / 2];
        Debug.Log("Median latency: " + latency);

        if (score != 0 && col < 6)
        {
            TriggerHitEffect(col);
        }
        AddScore(score);
        DestroyNote(cols[col][0].id, col);
    }

    private void OnLNoteHit(int score, int col, float diff)
    {
        if (score < 350)
        {
            if (diff > 0) early++;
            else late ++;
        }
        latencyMeasurements.Add(diff);
        if (latencyMeasurements.Count > 10)
            latencyMeasurements.RemoveAt(0);
        
        var sortedMeasurements = latencyMeasurements.OrderBy(x => x).ToList();
        int count = sortedMeasurements.Count;
        latency = count % 2 == 0 ? 
            (sortedMeasurements[count / 2 - 1] + sortedMeasurements[count / 2]) / 2 : 
            sortedMeasurements[count / 2];
        Debug.Log("Median latency: " + latency);

        AddScore(score);
        if (cols[col][0].state == 0 && score != 0)
        {
            cols[col][0].state = 1;
            colMasks[col].enabled = true;
            dummyNotes[col].SetActive(true);

        }
    }
    private void OnLNoteRelease(int score, int col)
    {
        AddScore(score);
        DestroyNote(cols[col][0].id, col);
        colMasks[col].enabled = false;
        dummyNotes[col].SetActive(false);
    }
    private void OnFlickHit(int score, float time, int id)
    {
        AddScore(score);
        flickCol[0].RemoveAt(0);
        StartCoroutine(RemoveFlick(time, id));
    }
    
    private IEnumerator RemoveFlick(float delay, int id)
    {
        yield return new WaitForSeconds(delay);
        Destroy(GameObject.Find("Flick_" + id));
        // Perform action here
    }
    private void AddScore(int score)
    {
        if (score == 0)
        {
            //combo break
            combo = 0;
        }
        else
        {
            combo++;
        }
        scoreController.PopScore(score);
        Scores[score] += 1;
        playerScore += score;
        Debug.Log("ttlscore " + GetTotalScore());
    }
    public float GetAcc()
    {
        int totalNotes = Scores.Values.Sum();
        if (totalNotes == 0) return 100.0f;
        float weightedScore = Scores.Sum(kvp => (kvp.Key == 350 ? 300 : kvp.Key) * kvp.Value);
        return weightedScore / (totalNotes * 300) * 100.0f;
    }

    public int GetTotalScore()
    {
        if (maxScore == 0) return 0;
        return (int)(playerScore / maxScore * 1000000);
    }

    public int GetCombo()
    {
        return combo;
    }

    public int GetEarly()
    {
        return early;
    }

    public int GetLate()
    {
        return late;
    }

    private IEnumerator LoadAudio(int songId)
    {
        string filePath = Path.Combine(Application.streamingAssetsPath, $"song {songId}.mp3");
        using (UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip("file://" + filePath, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                audioClip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(www);
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.clip = audioClip;
                loaded = true;
            }
            else
            {
                Debug.LogError("Failed to load audio: " + www.error);
            }
        }
    }
    
    private void PlayAudio()
    {
        Debug.Log("music start:" + Time.unscaledTime);
        audioSource.Play();
    }
    
    private void InitializeGame()
    {
        startTime = Time.unscaledTime;
        Debug.Log("Start time set: " + startTime);
        Notes.GetComponent<MonoBehaviour>().SendMessage("setStart");
    }
}