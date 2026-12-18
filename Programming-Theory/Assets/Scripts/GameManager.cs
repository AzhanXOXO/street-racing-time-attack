using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour {
	public enum Cars { Convertible, Pickup, Jumpy, SharkTruck }

	// Scenes are loaded by name, so adding or reordering scenes in Build Settings can't break loading.
	public const string MenuScene = "Menu Scene";
	public const string GameScene = "Game Scene";
	public const string ResultsScene = "Results Scene";

	public static GameManager Instance { get; private set; } // ENCAPSULATION
	public static bool IsGameOver { get; set; } // ENCAPSULATION
	public static bool IsGameStarted { get; set; } // ENCAPSULATION

	// Result of the last race, read by ResultsController in the Results Scene.
	public static bool LastRaceWon { get; private set; }
	public static TimeSpan LastRaceTime { get; private set; }
	public static string LastRaceReason { get; private set; }
	public static bool LastRaceNewRecord { get; private set; }

	public Cars choosenCarType;
	public GameObject player;

	[SerializeField] private float _delayBeforeResults = 2.5f;

	private void Awake() {
		if (Instance != null) {
			Destroy(gameObject);
			return;
		}

		Instance = this;
		DontDestroyOnLoad(gameObject);
	}

	public bool IsSelectedVehicle(Cars cRef) { // ABSTRACTION
		return cRef == choosenCarType;
	}

	// ---------- Best times (saved with PlayerPrefs so they survive closing the game) ----------

	private static string BestTimeKey(Cars car) => "BestTime_" + car;

	// Returns TimeSpan.Zero when the car has no record yet.
	public TimeSpan GetBestTime(Cars car) { // ABSTRACTION
		return TimeSpan.FromSeconds(PlayerPrefs.GetFloat(BestTimeKey(car), 0f));
	}

	// Saves the time if it beats the current record. Returns true for a new record.
	private bool SaveHighscore(TimeSpan score, Cars car) { // ABSTRACTION
		TimeSpan best = GetBestTime(car);
		if (best != TimeSpan.Zero && score >= best)
			return false;

		PlayerPrefs.SetFloat(BestTimeKey(car), (float)score.TotalSeconds);
		PlayerPrefs.Save();
		return true;
	}

	// ---------- Game state ----------

	// Called once when the race is won (all laps done) or lost (time ran out / fell off the track).
	public void EndRace(bool won, TimeSpan raceTime, string reason) { // ABSTRACTION
		if (IsGameOver) return;

		IsGameOver = true;
		LastRaceWon = won;
		LastRaceTime = raceTime;
		LastRaceReason = reason;
		LastRaceNewRecord = won && SaveHighscore(raceTime, choosenCarType);

		if (AudioManager.Instance != null)
			AudioManager.Instance.Play(won ? AudioManager.Sound.Win : AudioManager.Sound.Lose);

		StartCoroutine(LoadSceneAfterDelay(ResultsScene, _delayBeforeResults));
	}

	public void RestartRace() { // ABSTRACTION
		LoadScene(GameScene);
	}

	public void LoadMenu() { // ABSTRACTION
		LoadScene(MenuScene);
	}

	private void LoadScene(string sceneName) { // ABSTRACTION
		StopAllCoroutines();
		Time.timeScale = 1f;
		AudioListener.pause = false;
		IsGameOver = false;
		IsGameStarted = false;
		SceneManager.LoadScene(sceneName);
	}

	private IEnumerator LoadSceneAfterDelay(string sceneName, float delay) { // ABSTRACTION
		// Realtime, so it still works if the game is paused while waiting.
		yield return new WaitForSecondsRealtime(delay);
		Time.timeScale = 1f;
		AudioListener.pause = false;
		SceneManager.LoadScene(sceneName);
	}

	// Formats a time as 00:00.0 (minutes, seconds, tenths).
	public static string FormatTime(TimeSpan time) { // ABSTRACTION
		return ((int)time.TotalMinutes).ToString("00") + ":" +
			time.Seconds.ToString("00") + "." +
			time.Milliseconds / 100;
	}
}
