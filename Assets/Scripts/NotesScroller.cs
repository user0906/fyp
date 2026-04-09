using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using UnityEngine;

public class NotesScroller : MonoBehaviour
{

    public float scrollSpeed;
    private float startTime;
    private UnityEngine.Vector3 startPosition;
    private bool isScrolling = false;

    void Start()
    {
        startPosition = transform.position;
    }

    void Update()
    {
        if (isScrolling)
        {
            float elapsed = Time.unscaledTime - startTime;
            transform.position = startPosition + new UnityEngine.Vector3(0f, -scrollSpeed * 0.69f * elapsed, 0f);
        }
    }

    public void setStart()
    {
        startTime = Time.unscaledTime;
        startPosition = transform.position;
        isScrolling = true;
    }
    public void setStop()
    {
        isScrolling = false;
    }
}
