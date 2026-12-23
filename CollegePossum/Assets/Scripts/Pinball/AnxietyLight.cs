using System.Drawing;
using System.Reflection;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AnxietyLight : MonoBehaviour
{

    [SerializeField] private TMP_Text[] letters;
    [SerializeField] private UnityEngine.UI.Image anxietyBar;

    private UnityEngine.Color[] anxietyBarColors =
    {
        new Color32(236, 190, 183, 255), // ecbeb7
        new Color32(210, 145, 133, 255), // d29185
        new Color32(191, 120, 107, 255), // bf786b
        new Color32(173, 95, 81, 255), // ad5f51
        new Color32(159, 61, 43, 255), // 9f3d2b
        new Color32(143, 39, 21, 255), // 8f2715
        new Color32(119, 24, 6, 255) // 771806
    };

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
        int numberVisibleLetters = Mathf.FloorToInt(percentage * letters.Length);

        for (int i = 0; i < letters.Length; i++)
        {
            letters[i].gameObject.SetActive(i < numberVisibleLetters);
        }

        anxietyBar.color = anxietyBarColors[numberVisibleLetters];
    }
}
