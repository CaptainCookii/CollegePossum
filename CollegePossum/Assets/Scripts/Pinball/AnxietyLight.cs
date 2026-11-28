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
        
    }
}
