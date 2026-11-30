using System.Collections;
using UnityEngine;
using Yarn.Unity;

public class RoomManager : MonoBehaviour
{
    public static RoomManager Instance { get; private set; }

    [SerializeField] private GameObject currentRoom;

    private static GameObject savedRoomPrefab;
    private bool isSwapping;
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;

        if (GameState.pinballScene != null && savedRoomPrefab != null)
        {
            if (currentRoom != null)
            {
                RemoveAllCharacters();

                CharacterSpawner oldSpawner = currentRoom.GetComponentInChildren<CharacterSpawner>();
                if (oldSpawner != null)
                    DestroyImmediate(oldSpawner);

                currentRoom.SetActive(false);
                Destroy(currentRoom);
            }

            currentRoom = Instantiate(savedRoomPrefab);
            restoredThisLoad = true;
        }
        else
        {
            savedRoomPrefab = null;
        }
    }

    public void LoadRoom(GameObject roomPrefab)
    {
        if (roomPrefab == null)
        {
            return;
        }

        if (isSwapping)
            return;

        StartCoroutine(SwapRoom(roomPrefab));
    }

    private bool restoredThisLoad;

    private IEnumerator SwapRoom(GameObject roomPrefab)
    {
        isSwapping = true;

        RemoveAllCharacters();

        if (currentRoom != null)
        {
            currentRoom.SetActive(false);
            Destroy(currentRoom);
        }



        GameState.ResetCharacterInteractable();
        GameState.pinballScene = null;

        currentRoom = Instantiate(roomPrefab);
        savedRoomPrefab = roomPrefab;

        yield return null;

        CharacterManager characterManager = FindFirstObjectByType<CharacterManager>();
        if (characterManager != null)
        {
            characterManager.RefreshCharacters();
        }

        isSwapping = false;
    }

    private void RemoveAllCharacters()
    {
        foreach (Character character in FindObjectsByType<Character>(FindObjectsSortMode.None))
        {
            character.gameObject.SetActive(false);
            Destroy(character.gameObject);
        }
    }
}
