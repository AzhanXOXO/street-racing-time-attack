using UnityEngine;

public class LapRing : MonoBehaviour {
	public bool shouldSkip = false;
	private LapsManager lapsManager;

	private void Start() {
		lapsManager = transform.parent.parent.GetComponent<LapsManager>();
	}

	private void OnTriggerExit(Collider other) { // ABSTRACTION
		// BUG FIX: only the player's car may pass a checkpoint
		// (before, any collider, e.g. a pushed traffic cone, could trigger it).
		if (lapsManager != null && Utils.IsPlayer(other))
			lapsManager.RemoveLastCheckpoint(gameObject);
	}
}
