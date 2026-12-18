using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Plays every one-shot sound effect in the game and adds a click sound to every UI button.
// Lives in the Menu Scene and survives scene changes (same pattern as GameManager).
public class AudioManager : MonoBehaviour {
	public enum Sound { Checkpoint, CountdownBeep, Go, Pickup, Boost, Crash, ConeHit, Win, Lose, Click }

	[Serializable]
	private struct SoundClip {
		public Sound sound;
		public AudioClip clip;
		[Range(0f, 1f)] public float volume;
	}

	public static AudioManager Instance { get; private set; } // ENCAPSULATION

	[Header("One-shot sound effects")]
	[SerializeField] private SoundClip[] _sounds;

	[Header("Looping car sounds (used by CarController)")]
	public AudioClip engineLoop;
	public AudioClip skidLoop;

	private AudioSource _sfxSource;
	private readonly HashSet<Button> _buttonsWithClickSound = new HashSet<Button>();

	private void Awake() {
		if (Instance != null) {
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);

		_sfxSource = gameObject.AddComponent<AudioSource>();
		_sfxSource.playOnAwake = false;
		// Keeps menu clicks audible while the game is paused (PauseMenu pauses all other audio).
		_sfxSource.ignoreListenerPause = true;

		SceneManager.sceneLoaded += OnSceneLoaded;
		AddClickSoundToButtons();
	}

	private void OnDestroy() {
		if (Instance == this)
			SceneManager.sceneLoaded -= OnSceneLoaded;
	}

	public void Play(Sound sound, float volumeScale = 1f) { // ABSTRACTION
		foreach (SoundClip entry in _sounds) {
			if (entry.sound == sound && entry.clip != null) {
				_sfxSource.PlayOneShot(entry.clip, entry.volume * volumeScale);
				return;
			}
		}
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode) {
		_buttonsWithClickSound.RemoveWhere(button => button == null); // forget buttons from the old scene
		AddClickSoundToButtons();
	}

	private void AddClickSoundToButtons() { // ABSTRACTION
		foreach (Button button in FindObjectsOfType<Button>(true)) {
			// Remember which buttons already have the click sound, so none gets it twice.
			if (_buttonsWithClickSound.Add(button))
				button.onClick.AddListener(() => Play(Sound.Click));
		}
	}
}
