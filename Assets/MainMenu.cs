using System.Collections;
using System.Collections.Generic;
using System.Data.Common;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    public static int songId;
    public int selectedId = 0;

    private AudioSource audioSource;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
    public void PlayGame(int id)
    {
        if (selectedId != id)
        {
            selectedId = id;
            string filePath = Path.Combine(Application.streamingAssetsPath, $"songmeta {id}.txt");
            if (File.Exists(filePath))
            {
                GameObject.Find("SongMeta").GetComponent<TMPro.TextMeshProUGUI>().text = File.ReadAllText(filePath);
            }
            else
            {
                GameObject.Find("SongMeta").GetComponent<TMPro.TextMeshProUGUI>().text = "";
            }

            StartCoroutine(LoadAudio());
            return;
        }
        songId = id;
        SceneManager.LoadScene("Main");
    }

    private IEnumerator LoadAudio()
    {
        if (audioSource != null)
        {
            Destroy(audioSource);
        }
        
        string filePath = Path.Combine(Application.streamingAssetsPath, $"song {selectedId}.mp3");
        AudioClip audioClip;
        
        using (UnityEngine.Networking.UnityWebRequest www = UnityEngine.Networking.UnityWebRequestMultimedia.GetAudioClip("file://" + filePath, AudioType.MPEG))
        {
            yield return www.SendWebRequest();

            if (www.result == UnityEngine.Networking.UnityWebRequest.Result.Success)
            {
                audioClip = UnityEngine.Networking.DownloadHandlerAudioClip.GetContent(www);
                audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.clip = audioClip;
                audioSource.time = 40f;
                audioSource.Play();
            }
            else
            {
                Debug.LogError("Failed to load audio: " + www.error);
            }
        }
    }
}
