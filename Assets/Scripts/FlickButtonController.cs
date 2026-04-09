using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class FlickButtonController : MonoBehaviour
{
    public Key key;
    private SpriteRenderer sr;
    private MasterScript master;
    private bool wasPressed = false;
    public float pos;

    void Start()
    {
        Time.fixedDeltaTime = 0.001f;
        sr = GetComponent<SpriteRenderer>();
        master = FindObjectOfType<MasterScript>();
    }



    void Update()
    {

    }

    void FixedUpdate()
    {
        float mouseDelta = Input.GetAxis("Mouse X") * 0.05f;
        pos = Mathf.Clamp(transform.position.x + mouseDelta, -5f, 5f);
        transform.position = new Vector3(pos, transform.position.y, transform.position.z);

        if (Keyboard.current[key].isPressed && !wasPressed)
        {
            wasPressed = true;
            master.OnFlick(Time.unscaledTime);
        }
        else if (!Keyboard.current[key].isPressed && wasPressed)
        {
            wasPressed = false;
            master.OnFlickRelease(Time.unscaledTime);
        }
    }
}
