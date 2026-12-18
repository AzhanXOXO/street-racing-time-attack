using UnityEngine;
using UnityEngine.UI;
using TMPro;

// Controls the Results Scene: shows WIN or GAME OVER, the race time, the best time,
// and the Restart / Main Menu / Quit buttons.
public class ResultsController : MonoBehaviour {
	[SerializeField] private TMP_Text _titleText;
	[SerializeField] private TMP_Text _reasonText;
	[SerializeField] private TMP_Text _timeText;
	[SerializeField] private TMP_Text _bestTimeText;
	[SerializeField] private GameObject _newRecordBadge;
	[SerializeField] private Button _restartButton;
	[SerializeField] private Button _menuButton;
	[SerializeField] private Button _quitButton;

	[SerializeField] private Color _winColor = new Color(1f, 0.85f, 0.2f);
	[SerializeField] private Color _loseColor = new Color(1f, 0.3f, 0.25f);

	private void Start() {
		UIManager.SetCursorVisibility(true);

		bool won = GameManager.LastRaceWon;
		_titleText.text = won ? "YOU WIN!" : "GAME OVER";
		_titleText.color = won ? _winColor : _loseColor;
		_reasonText.text = GameManager.LastRaceReason;
		_timeText.text = "Race time: " + GameManager.FormatTime(GameManager.LastRaceTime);
		_newRecordBadge.SetActive(GameManager.LastRaceNewRecord);

		if (GameManager.Instance != null) {
			GameManager.Cars car = GameManager.Instance.choosenCarType;
			System.TimeSpan best = GameManager.Instance.GetBestTime(car);
			_bestTimeText.text = "Best time (" + car + "): " +
				(best == System.TimeSpan.Zero ? "--:--.-" : GameManager.FormatTime(best));
		}

		_restartButton.onClick.AddListener(Restart);
		_menuButton.onClick.AddListener(BackToMenu);
		_quitButton.onClick.AddListener(Quit);
	}

	// Also lets the player restart with the keyboard.
	private void Update() {
		if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Return))
			Restart();
		else if (Input.GetKeyDown(KeyCode.Escape))
			BackToMenu();
	}

	private void Restart() { // ABSTRACTION
		if (GameManager.Instance != null) GameManager.Instance.RestartRace();
	}

	private void BackToMenu() { // ABSTRACTION
		if (GameManager.Instance != null) GameManager.Instance.LoadMenu();
	}

	private void Quit() { // ABSTRACTION
		Application.Quit();
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#endif
	}
}
