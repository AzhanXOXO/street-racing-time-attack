using UnityEngine;
using TMPro;

// FAILURE CONDITION: the race has a time limit. Passing checkpoints and collecting
// Time Pickups add time; hitting cones removes time. Reaching 0 (or falling off the
// track) ends the race as a loss.
public class RaceTimeLimit : MonoBehaviour {
	public static RaceTimeLimit Instance { get; private set; } // ENCAPSULATION

	[SerializeField] private LapsManager _lapsManager;
	[SerializeField] private TMP_Text _timeLeftText;
	[SerializeField] private TMP_Text _messageText;

	[Header("Balancing")]
	[SerializeField] private float _startingTime = 15f;
	// Checkpoints are 35 m to 210 m apart, so a fixed bonus would be unfair.
	// Instead each checkpoint gives: distance to the next checkpoint / target speed.
	// Lower target speed = easier game. 16 m/s is about 58 km/h.
	[SerializeField] private float _targetSpeed = 16f;
	[SerializeField] private float _minCheckpointBonus = 2f;
	[SerializeField] private float _warningTime = 5f;
	[SerializeField] private float _fallOffMapHeight = -30f;

	[Header("Colours")]
	[SerializeField] private Color _normalColor = Color.white;
	[SerializeField] private Color _warningColor = new Color(1f, 0.25f, 0.2f);

	private float _timeLeft;
	private int _lastWarningSecond = -1;
	private float _messageHideTime;

	public float TimeLeft => _timeLeft; // ENCAPSULATION

	private void Awake() {
		Instance = this;
		_timeLeft = _startingTime;
	}

	private void OnEnable() {
		LapsManager.OnCheckpointPassed += OnCheckpointPassed;
	}

	private void OnDisable() {
		LapsManager.OnCheckpointPassed -= OnCheckpointPassed;
	}

	private void Start() {
		// A dark panel keeps the white timer readable over the bright sky and white buildings.
		AddBackdrop(_timeLeftText, "TIME LEFT 00.0");

		if (_messageText != null) _messageText.text = "";
		UpdateTimeText();
	}

	private static void AddBackdrop(TMP_Text text, string widestText) { // ABSTRACTION
		if (text == null) return;

		// The holder copies the text's layout exactly, so it always sits where the text is.
		RectTransform textRect = text.rectTransform;
		var holder = new GameObject(text.name + " Backdrop", typeof(RectTransform)).GetComponent<RectTransform>();
		holder.SetParent(textRect.parent, false);
		holder.SetSiblingIndex(textRect.GetSiblingIndex()); // drawn just before (behind) the text
		holder.anchorMin = textRect.anchorMin;
		holder.anchorMax = textRect.anchorMax;
		holder.pivot = textRect.pivot;
		holder.anchoredPosition = textRect.anchoredPosition;
		holder.sizeDelta = textRect.sizeDelta;

		// The dark panel itself is centred in the holder and sized to the text.
		var panel = new GameObject("Panel", typeof(RectTransform), typeof(UnityEngine.UI.Image));
		var panelRect = panel.GetComponent<RectTransform>();
		panelRect.SetParent(holder, false);
		panelRect.anchorMin = panelRect.anchorMax = panelRect.pivot = new Vector2(0.5f, 0.5f);
		panelRect.anchoredPosition = Vector2.zero;
		panelRect.sizeDelta = text.GetPreferredValues(widestText) + new Vector2(48f, 16f);

		var image = panel.GetComponent<UnityEngine.UI.Image>();
		image.color = new Color(0f, 0f, 0f, 0.45f);
		image.raycastTarget = false;
	}

	private void Update() {
		if (_messageText != null && Time.time > _messageHideTime)
			_messageText.text = "";

		if (!GameManager.IsGameStarted || GameManager.IsGameOver)
			return;

		_timeLeft -= Time.deltaTime;
		PlayWarningBeeps();
		UpdateTimeText();

		if (_timeLeft <= 0f) {
			_timeLeft = 0f;
			UpdateTimeText();
			Lose("TIME UP!", "You ran out of time.");
		} else if (GameManager.Instance.player != null &&
			GameManager.Instance.player.transform.position.y < _fallOffMapHeight) {
			Lose("OFF THE TRACK!", "Your car fell off the track.");
		}
	}

	// Positive seconds add time, negative seconds remove time.
	public void AddTime(float seconds) { // ABSTRACTION
		if (GameManager.IsGameOver) return;

		_timeLeft = Mathf.Max(0f, _timeLeft + seconds);
		ShowMessage((seconds >= 0 ? "+" : "") + seconds.ToString("0.0") + "s",
			seconds >= 0 ? Color.green : _warningColor, 1.2f);
		UpdateTimeText();
	}

	private void OnCheckpointPassed(Vector3 passedRingPosition) {
		if (AudioManager.Instance != null)
			AudioManager.Instance.Play(AudioManager.Sound.Checkpoint);

		AddTime(CalculateCheckpointBonus(passedRingPosition));
	}

	// Time needed to reach the next checkpoint at the target speed.
	private float CalculateCheckpointBonus(Vector3 passedRingPosition) { // ABSTRACTION
		if (_lapsManager == null || _lapsManager.NextCheckpoint == null)
			return _minCheckpointBonus;

		float distance = Vector3.Distance(passedRingPosition, _lapsManager.NextCheckpoint.transform.position);
		return Mathf.Max(_minCheckpointBonus, distance / _targetSpeed);
	}

	private void Lose(string title, string reason) { // ABSTRACTION
		ShowMessage(title, _warningColor, 10f);
		System.TimeSpan raceTime = _lapsManager != null ? _lapsManager.ElapsedTime : System.TimeSpan.Zero;
		GameManager.Instance.EndRace(false, raceTime, reason);
	}

	private void ShowMessage(string message, Color color, float duration) { // ABSTRACTION
		if (_messageText == null) return;

		_messageText.text = message;
		_messageText.color = color;
		_messageHideTime = Time.time + duration;
	}

	// One beep per second during the last few seconds.
	private void PlayWarningBeeps() { // ABSTRACTION
		int second = Mathf.CeilToInt(_timeLeft);
		if (_timeLeft <= _warningTime && second != _lastWarningSecond) {
			_lastWarningSecond = second;
			if (AudioManager.Instance != null)
				AudioManager.Instance.Play(AudioManager.Sound.CountdownBeep, 0.6f);
		}
	}

	private void UpdateTimeText() { // ABSTRACTION
		if (_timeLeftText == null) return;

		_timeLeftText.text = "TIME LEFT " + _timeLeft.ToString("0.0");
		_timeLeftText.color = _timeLeft <= _warningTime ? _warningColor : _normalColor;
	}
}
