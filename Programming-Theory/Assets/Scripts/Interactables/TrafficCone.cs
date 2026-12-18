using UnityEngine;

// A physics obstacle. The car can knock it over (Rigidbody), but the first hit costs time.
[RequireComponent(typeof(Rigidbody))]
public class TrafficCone : MonoBehaviour {
	[SerializeField] private float _timePenalty = 2f;
	[SerializeField] private float _minImpactSpeed = 2f;

	private bool _hasBeenHit;

	private void OnCollisionEnter(Collision collision) {
		if (_hasBeenHit || !Utils.IsPlayer(collision.collider)) return;
		if (collision.relativeVelocity.magnitude < _minImpactSpeed) return;

		_hasBeenHit = true;

		if (RaceTimeLimit.Instance != null)
			RaceTimeLimit.Instance.AddTime(-_timePenalty);

		if (AudioManager.Instance != null)
			AudioManager.Instance.Play(AudioManager.Sound.ConeHit);
	}
}
