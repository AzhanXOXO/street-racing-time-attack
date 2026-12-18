using System.Collections;
using UnityEngine;

// A collectible clock. Driving through it adds time to the race clock.
// It hides after being collected and comes back later, so it can be collected again on the next lap.
[RequireComponent(typeof(Collider))]
public class TimePickup : MonoBehaviour {
	[SerializeField] private float _bonusSeconds = 5f;
	[SerializeField] private float _respawnDelay = 20f;
	[SerializeField] private GameObject _visual;

	private Collider _trigger;

	private void Awake() {
		_trigger = GetComponent<Collider>();
		_trigger.isTrigger = true;
	}

	private void OnTriggerEnter(Collider other) {
		if (!Utils.IsPlayer(other) || GameManager.IsGameOver) return;

		if (RaceTimeLimit.Instance != null)
			RaceTimeLimit.Instance.AddTime(_bonusSeconds);

		if (AudioManager.Instance != null)
			AudioManager.Instance.Play(AudioManager.Sound.Pickup);

		StartCoroutine(HideAndRespawn());
	}

	private IEnumerator HideAndRespawn() { // ABSTRACTION
		SetVisible(false);
		yield return new WaitForSeconds(_respawnDelay);
		SetVisible(true);
	}

	private void SetVisible(bool visible) { // ABSTRACTION
		_trigger.enabled = visible;
		if (_visual != null) _visual.SetActive(visible);
	}
}
