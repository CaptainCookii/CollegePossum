using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.WindowsRuntime;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using FMODUnity;
using TMPro;
using UnityEngine.Animations;
using System.Collections;
using System.Data;
using System;


public class PaddleController : MonoBehaviour
{
    [SerializeField] private EventReference bumperSound;

    [SerializeField] private FlashAnxiety fa;

    // Enum to distinguish which side is which.
    public enum Side
    {
        Left,
        Right 
    }

    // Paddle Variables.
    [SerializeField] private Side side;
    [SerializeField] private Transform pivot;

    [SerializeField] private float pressAddAngle = 65f;
    [SerializeField] private float flippedUpSpeed = 1200f;
    [SerializeField] private float returnDownSpeed = 1800f;

    private Rigidbody2D rb;
    private float restAngle;
    private float movementAngle;
    private float currentAngle;
    private bool wasKeyPressed;

    private Vector3 os;


    // Set the paddle angles.
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        restAngle = transform.eulerAngles.z;

        if (restAngle > 180f)
        {
            restAngle -= 360f;
        }

        if (side == Side.Left)
        {
            movementAngle = restAngle + pressAddAngle;
        }
        else
        {
            movementAngle = restAngle - pressAddAngle;
        }

        currentAngle = restAngle;
        os = transform.position - pivot.position;
    }

    // Moves the paddles their respective directions with their respective forces.
    // Angles are edited in Unity engine.
    void Update()
    {
        bool keyPressed = false;
        bool keyPressedThisFrame = false;

        if (side == Side.Left)
        {
            keyPressed = Keyboard.current.leftArrowKey.isPressed || Keyboard.current.aKey.isPressed || Mouse.current.leftButton.isPressed;
        }
        else if (side == Side.Right)
        {
            keyPressed = Keyboard.current.rightArrowKey.isPressed || Keyboard.current.dKey.isPressed || Mouse.current.rightButton.isPressed;
        }

        keyPressedThisFrame = keyPressed && !wasKeyPressed;
        wasKeyPressed = keyPressed;

        // Adds to anxiety per lever hit.
        if (keyPressedThisFrame)
        {
            RuntimeManager.PlayOneShot(bumperSound, transform.position);
            PinballManager.Instance.PaddleHit();

            fa.BeginFlash();

           
            
        }

        // Changing the angle based on key pressed.
        float goalAngle;
        if (keyPressed)
        {
            goalAngle = movementAngle;
        } 
        else
        {
            goalAngle = restAngle;
        }

        float speed;
        if (keyPressed)
        {
            speed = flippedUpSpeed;
        } 
        else
        {
            speed = returnDownSpeed;
        }

        currentAngle = Mathf.MoveTowardsAngle(currentAngle, goalAngle, speed * Time.deltaTime);

    }

    // Handles rotation.
    private void FixedUpdate()
    {
        float angleChange = currentAngle - restAngle;
        Vector3 ros = Quaternion.Euler(0, 0, angleChange) * os;
        rb.MovePosition(pivot.position + ros);
        rb.MoveRotation(currentAngle);
    }

}
