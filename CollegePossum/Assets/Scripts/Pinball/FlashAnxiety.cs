using UnityEngine;
using TMPro;
using System.Collections;

public class FlashAnxiety : MonoBehaviour
{

    [SerializeField] private TMP_Text flashText; 
    [SerializeField] private float duration = 0.5f;
    [SerializeField] private float interval = 0.1f;

    private Coroutine flashing;

    public void BeginFlash()
    {
        if (flashing != null)
        {
            StopCoroutine(flashing);
        }

        flashing = StartCoroutine(Flash());
    }

    private IEnumerator Flash()
    {
        float timer = 0f;
        while (timer < duration)
        {
            flashText.enabled = !flashText.enabled;
            yield return new WaitForSeconds(interval);
            timer += interval;
        }

        flashText.enabled = false;
        flashing = null;
    }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
