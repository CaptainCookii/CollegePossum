using TMPro;
using UnityEngine;

public class AnxietyLight : MonoBehaviour
{

    [SerializeField] private TMP_Text[] letters;

    void Start()
    {
        UpdateLetters();
    }

    // Update is called once per frame
    void Update()
    {
        UpdateLetters();
    }

    private void UpdateLetters()
    {
        float current = GameManager.Instance.currAnxiety;
        float maximum = GameManager.Instance.maxAnxiety;

        float percentage = Mathf.Clamp01(current/maximum);
        Debug.Log("Current: " + current +
          " Maximum: " + maximum +
          " Percentage: " + percentage);

        int numberVisibleLetters = Mathf.FloorToInt(percentage * letters.Length);

        for (int i = 0; i < letters.Length; i++)
        {
            letters[i].gameObject.SetActive(i < numberVisibleLetters);
        }
    }
}
