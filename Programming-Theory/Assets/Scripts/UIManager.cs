using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour {
	public float timer = 3f;

	private bool _canCount = false;
	private int _lastBeepNumber = -1;
	private TMP_Text _startCounter;
	private GameObject _controls;

	public static void SetCursorVisibility(bool visibility) { // ABSTRACTION
		if (visibility)
			Cursor.lockState = CursorLockMode.None;
		else
			Cursor.lockState = CursorLockMode.Locked;

		Cursor.visible = visibility;
	}

	// Awake runs before every Start in the scene, so the cars always see a fresh race state,
	// however the Game Scene was loaded.
	private void Awake() {
		GameManager.IsGameOver = false;
		GameManager.IsGameStarted = false;
	}

	private void Start() {
		SetCursorVisibility(false);

		_startCounter = GameObject.Find("Start Counter").GetComponent<TMP_Text>();
		_startCounter.enabled = true;
		_startCounter.gameObject.SetActive(false);

		StartCoroutine(WaitForControlsToCount());
	}

	private IEnumerator WaitForControlsToCount() { // ABSTRACTION
		if (GameManager.Instance.choosenCarType == GameManager.Cars.Convertible ||
			GameManager.Instance.choosenCarType == GameManager.Cars.Pickup) {
			_controls = GameObject.Find("Formation 1");
			GameObject.Find("Formation 2").SetActive(false);
		}
		else if (GameManager.Instance.choosenCarType == GameManager.Cars.Jumpy ||
			GameManager.Instance.choosenCarType == GameManager.Cars.SharkTruck) {
			_controls = GameObject.Find("Formation 2");
			GameObject.Find("Formation 1").SetActive(false);
		}

		_controls.SetActive(true);
		yield return new WaitForSeconds(7f);
		_startCounter.gameObject.SetActive(true);
		_canCount = true;
	}

	private void Update() {
		if (_canCount) {
			if (timer >= 0f)
				timer -= Time.smoothDeltaTime;

			int secondsLeft = Mathf.RoundToInt(timer % 60);
			if (timer > .5f) {
				_startCounter.text = secondsLeft.ToString();

				// Beep once each time the number changes (3, 2, 1).
				if (secondsLeft != _lastBeepNumber) {
					_lastBeepNumber = secondsLeft;
					PlaySound(AudioManager.Sound.CountdownBeep);
				}
			} else if (!GameManager.IsGameStarted) {
				// BUG FIX: this block used to run every frame after "GO!", starting a new
				// HideTimer coroutine each frame. Now it runs exactly once.
				GameManager.IsGameStarted = true;
				_startCounter.text = "GO!";
				PlaySound(AudioManager.Sound.Go);

				StartCoroutine(HideTimer());
			}
		}
	}

	private static void PlaySound(AudioManager.Sound sound) { // ABSTRACTION
		if (AudioManager.Instance != null)
			AudioManager.Instance.Play(sound);
	}

	private IEnumerator HideTimer() { // ABSTRACTION
		yield return new WaitForSeconds(2f);
		_startCounter.gameObject.SetActive(false);
		_canCount = false;
	}
}
