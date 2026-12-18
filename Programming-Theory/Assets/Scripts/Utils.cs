using UnityEngine;

public static class Utils {
	public static float Remap(this float value, float from1, float from2, float to1, float to2) { // ABSTRACTION
		return (value - from1) / (from2 - from1) * (to2 - to1) + to1;
	}

	// True when the collider belongs to the car the player is driving.
	public static bool IsPlayer(Collider other) { // ABSTRACTION
		return GameManager.Instance != null &&
			other.attachedRigidbody != null &&
			other.attachedRigidbody.gameObject == GameManager.Instance.player;
	}

	// Returns the player's CarController, or null if the collider isn't the player's car.
	public static CarController GetPlayerCar(Collider other) { // ABSTRACTION
		return IsPlayer(other) ? other.attachedRigidbody.GetComponent<CarController>() : null;
	}
}
