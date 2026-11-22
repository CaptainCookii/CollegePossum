using System;
using System.Collections;
using System.Runtime.CompilerServices;
using UnityEditor.Tilemaps;
using UnityEngine;
using FMODUnity;
using TMPro;

public class Bubble : MonoBehaviour
{

    [SerializeField] private float floatSpeed = 1f;
    [SerializeField] private GameObject ball;
    [SerializeField] private Transform bubbleSprite;
    [SerializeField] private float launchForce = 8f;
    [SerializeField] private EventReference bubbleSound;
    [SerializeField] private TMP_Text bubbleText;

    private Vector2 spawnVector;
    private bool popped = false;
    private float horizontal;
    private Rigidbody2D rb;

    private string[] bubbleTextMessages = {"Cool!", "Fire.", "Omg?", "Nice.", "Great!"};

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0;

        spawnVector = new Vector2(UnityEngine.Random.Range(0.7f, 1f), UnityEngine.Random.Range(0f, 1f));

        if (gameObject.name.Contains("Left"))
        {
            horizontal = 1f;
        }
        else
        {
            horizontal = -1f;
        }

        int msg = UnityEngine.Random.Range(0, bubbleTextMessages.Length);
        bubbleText.text = bubbleTextMessages[msg];
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        spawnVector.x = Mathf.Clamp01(spawnVector.x - 0.25f * Time.deltaTime);
        spawnVector.y = Mathf.Clamp01(spawnVector.y + 0.5f * Time.deltaTime);

        Vector2 direction = new Vector2(spawnVector.x * horizontal * 5f, spawnVector.y);
        rb.MovePosition(rb.position + direction.normalized * floatSpeed * Time.fixedDeltaTime);
    }

    private void OnTriggerEnter2D(Collider2D c)
    {
        if (c.CompareTag("PopZone") && !popped)
        {
            Destroy(gameObject);
            Pop();
        }
    }

    private void Pop()
    { 
        popped = true;

        GameObject nb = Instantiate(ball, bubbleSprite.position, Quaternion.identity);
        Rigidbody2D ballrb = nb.GetComponent<Rigidbody2D>();
        ballrb.AddForce(Vector2.right * horizontal * launchForce, ForceMode2D.Impulse);
        RuntimeManager.PlayOneShot(bubbleSound, bubbleSprite.position);
    }
}
