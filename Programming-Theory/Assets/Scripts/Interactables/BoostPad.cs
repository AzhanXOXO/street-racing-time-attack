using UnityEngine;

// A pad on the road. Driving over it gives the car a burst of speed for a few seconds.
[RequireComponent(typeof(Collider))]
public class BoostPad : MonoBehaviour {
	[SerializeField] private float _extraSpeed = 12f;   // metres per second added instantly
	[SerializeField] private float _boostDuration = 2.5f;
	[SerializeField] private float _cooldown = 1f;     // stops one pass triggering it several times

	private float _readyTime;

	private void Awake() {
		GetComponent<Collider>().isTrigger = true;
	}

	private void OnTriggerEnter(Collider other) {
		if (Time.time < _readyTime || !GameManager.IsGameStarted || GameManager.IsGameOver) return;

		CarController car = Utils.GetPlayerCar(other);
		if (car == null) return;

		_readyTime = Time.time + _cooldown;
		car.ApplyBoost(_extraSpeed, _boostDuration);

		if (AudioManager.Instance != null)
			AudioManager.Instance.Play(AudioManager.Sound.Boost);
	}
}
