using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.InputSystem;

public class ButtonController : MonoBehaviour
{
    public int id;
    public Key key;
    public Color color;
    public Color colorPressed;
    private SpriteRenderer sr;
    private MasterScript master;
    private bool wasPressed = false;

    void Start()
    {
        Time.fixedDeltaTime = 0.001f;
        sr = GetComponent<SpriteRenderer>();
        master = FindObjectOfType<MasterScript>();
    }

    void Update()
    {
        if (Keyboard.current[key].isPressed)
        {
            sr.color = colorPressed;
        }
        else
        {
            sr.color = color;
        }
    }

    void FixedUpdate()
    {
        if (Keyboard.current[key].isPressed && !wasPressed)
        {
            wasPressed = true;
            master.OnButtonPressed(id, Time.unscaledTime);
        }
        else if (!Keyboard.current[key].isPressed && wasPressed)
        {
            wasPressed = false;
            master.OnButtonReleased(id, Time.unscaledTime);
        }
    }
}
