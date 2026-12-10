using System.Linq;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn;
using Yarn.Unity;

public class CharacterDialogue : MonoBehaviour
{

    /*
     the purpose of this script is to manage dialogue processes, such as what is interactible and when to start which dialogue when
     */

    //setup variables like the different dialogues and the interactible boolean to see if an object can be clicked
    public Character character;
    
    public DialogueRunner dialogueRunner;
    public LineAdvancer lineAdvancer;

    public bool interactable = true;
    private int dialogue = 0;

    private void Awake()
    {
        dialogueRunner = FindFirstObjectByType<DialogueRunner>();
        lineAdvancer = FindFirstObjectByType<LineAdvancer>();
    }

    private void Start()
    {
        // Make sure the outline starts invisible
        character.outline.SetActive(false);

        dialogue = Random.Range(0, 2);
    }

    private void Update()
    {
        CheckMouseHover();

        //checks if an object can be clicked on then starts appropriate dialogue accordingly

        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePosition = Mouse.current.position.ReadValue();

            Vector2 worldPosition =
                Camera.main.ScreenToWorldPoint(mousePosition);

            Collider2D hit = Physics2D.OverlapPoint(worldPosition);

            if (hit != null && hit.gameObject == gameObject && !dialogueRunner.IsDialogueRunning && interactable && !PanelBlocker.AnyOpen)
            {
                //MusicManager.Instance.SetMusicLayer("FCE", true);
                dialogueRunner.StartDialogue(character.dialogueI[Random.Range(0, character.dialogueI.Length)]);
            }
            else if (dialogueRunner.IsDialogueRunning && !DialoguePause.Active)
            {
                lineAdvancer.RequestLineHurryUp();
            }
        }
    }

    // a function in charge of the outline which will highlight a gameobject if it is interactible and the mouse is on it

    private void CheckMouseHover()
    {
        if (Mouse.current == null)
            return;

        Vector2 mousePosition = Mouse.current.position.ReadValue();

        Vector2 worldPosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        Collider2D hit = Physics2D.OverlapPoint(worldPosition);

        bool mouseOver = hit != null && hit.gameObject == gameObject;

        character.outline.SetActive(false);
        if (interactable && !dialogueRunner.IsDialogueRunning && !PanelBlocker.AnyOpen)
        {
            character.outline.SetActive(mouseOver);
        }
    }

    // a simple function which orders how dialogue flows

    public void StartDialogue()
    {
        //MusicManager.Instance.SetMusicLayer(character.characterMusicRef, true);
        //MusicManager.Instance.SetMusicLayer("FCE", false);
        if (character.dialogueP.Length != 0)
        {
            dialogueRunner.StartDialogue(character.dialogueP[0]);
        }
        else
        {
            dialogueRunner.StartDialogue(character.dialogueV[Random.Range(0, character.dialogueV.Length)]);
        }
        interactable = false;
    }
}