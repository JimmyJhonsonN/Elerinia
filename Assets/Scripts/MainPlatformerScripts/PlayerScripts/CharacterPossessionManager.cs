using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;
using UnityEngine.InputSystem.Users;

public class CharacterPossessionManager : MonoBehaviour
{
	public GameObject GetCurrentCharacter()
	{
		return characters[currentIndex];
	}

	[SerializeField] private GameObject[] characters; 
	[SerializeField] private Transform player;
	[SerializeField][System.Obsolete] private CinemachineVirtualCamera virtualCamera;

	private int currentIndex = 0;
	private int lastNonCatIndex = 0;
	private Vector3 lastCatPosition;

	[System.Obsolete]
	void Start()
	{
		for (int i = 0; i < characters.Length; i++)
			characters[i].SetActive(false);

		characters[currentIndex].SetActive(true);
		EnableCharacterInput(characters[currentIndex], true);
		SetCameraFollow(characters[currentIndex].transform);
	}

	[System.Obsolete]
	public void SelectCharacter1(InputAction.CallbackContext context)
	{
		if (context.performed) PossessCharacter(0);
	}

	[System.Obsolete]
	public void SelectCharacter2(InputAction.CallbackContext context)
	{
		if (context.performed) PossessCharacter(1);
	}

	[System.Obsolete]
	public void SelectCharacter3(InputAction.CallbackContext context)
	{
		if (context.performed) PossessCharacter(2);
	}

	[System.Obsolete]
	public void SelectCharacter4(InputAction.CallbackContext context)
	{
		if (context.performed) PossessCharacter(3); // Cat
	}

	[System.Obsolete]
	public void NextCharacter(InputAction.CallbackContext context)
	{
		if (context.performed)
		{
			int nextIndex = (currentIndex + 1) % characters.Length;
			PossessCharacter(nextIndex);
		}
	}

	[System.Obsolete]
	private void PossessCharacter(int newIndex)
	{
		if (newIndex == currentIndex) return;

		GameObject currentChar = characters[currentIndex];
		GameObject nextChar = characters[newIndex];

		bool switchingToCat = nextChar.name.ToLower().Contains("cat");
		bool switchingFromCat = currentChar.name.ToLower().Contains("cat");
		bool targetIsCat = newIndex == 3;

		Vector3 playerPos = player.position;

		if (switchingToCat)
		{
			lastNonCatIndex = currentIndex;
			lastCatPosition = playerPos;

			Vector3 offset = new Vector3(2f, 0f, 0f);
			nextChar.transform.position = playerPos + offset;

			EnableCharacterInput(currentChar, false);
		}
		else if (switchingFromCat && !targetIsCat)
		{
			currentChar.SetActive(false);
			EnableCharacterInput(currentChar, false);

			currentChar.transform.position = lastCatPosition;

			if (lastNonCatIndex != newIndex)
			{
				GameObject oldNonCatChar = characters[lastNonCatIndex];
				oldNonCatChar.SetActive(false);
				EnableCharacterInput(oldNonCatChar, false);
			}
		}
		else
		{
			currentChar.SetActive(false);
			EnableCharacterInput(currentChar, false);
		}

		nextChar.SetActive(true);
		EnableCharacterInput(nextChar, true);
		SetCameraFollow(nextChar.transform);
		currentIndex = newIndex;
	}


private void EnableCharacterInput(GameObject character, bool enable)
{
	var input = character.GetComponent<PlayerInput>();
	if (input != null)
	{
		input.enabled = enable;

		if (enable)
		{
			input.SwitchCurrentActionMap(input.defaultActionMap);

			if (!string.IsNullOrEmpty(input.defaultControlScheme))
			{
				input.ActivateInput();
			}
		}
	}
}

	[System.Obsolete]
	private void SetCameraFollow(Transform target)
	{
		if (virtualCamera != null)
		{
			virtualCamera.Follow = target;
		}
	}

}
