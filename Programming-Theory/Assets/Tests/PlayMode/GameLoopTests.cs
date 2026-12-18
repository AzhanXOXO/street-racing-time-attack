using System;
using System.Collections;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

// Play-mode smoke tests for the full game loop. Game scripts live in Assembly-CSharp,
// which test assemblies can't reference directly, so they are reached through reflection.
public class GameLoopTests {
	const BindingFlags All = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;

	static Type T(string name) => Type.GetType(name + ", Assembly-CSharp");
	static object Static(string type, string prop) => T(type).GetProperty(prop, All).GetValue(null);
	static object Instance(string type) => Static(type, "Instance");
	static object Get(object o, string member) {
		var t = o.GetType();
		var p = t.GetProperty(member, All);
		return p != null ? p.GetValue(o) : t.GetField(member, All).GetValue(o);
	}
	static void SetField(object o, string field, object v) => o.GetType().GetField(field, All).SetValue(o, v);
	static object Call(object o, string method, params object[] args) => o.GetType().GetMethod(method, All).Invoke(o, args);

	static bool Started => (bool)Static("GameManager", "IsGameStarted");
	static float TimeLeft => (float)Get(Instance("RaceTimeLimit"), "TimeLeft");
	static GameObject Player => (GameObject)Get(Instance("GameManager"), "player");

	static IEnumerator WaitUntil(Func<bool> condition, float timeout, string what) {
		float end = Time.realtimeSinceStartup + timeout;
		while (!condition()) {
			if (Time.realtimeSinceStartup > end) Assert.Fail("Timed out waiting for " + what);
			yield return null;
		}
	}

	static IEnumerator StartRace() {
		SceneManager.LoadScene("Game Scene");
		yield return WaitUntil(() => SceneManager.GetActiveScene().name == "Game Scene", 20, "Game Scene");
		yield return WaitUntil(() => Started, 20, "countdown to finish");
		yield return new WaitForSeconds(0.5f);
	}

	static void Teleport(Vector3 position, Vector3 velocity) {
		var rb = Player.GetComponent<Rigidbody>();
		rb.position = position;
		Player.transform.position = position;
		rb.velocity = velocity;
		rb.angularVelocity = Vector3.zero;
	}

	// Tests must not overwrite the player's real best times: save them before, restore after.
	readonly System.Collections.Generic.Dictionary<string, float> _savedBestTimes = new System.Collections.Generic.Dictionary<string, float>();

	[UnitySetUp]
	public IEnumerator SaveBestTimes() {
		_savedBestTimes.Clear();
		foreach (var car in Enum.GetNames(T("GameManager+Cars"))) {
			string key = "BestTime_" + car;
			if (PlayerPrefs.HasKey(key)) _savedBestTimes[key] = PlayerPrefs.GetFloat(key);
			PlayerPrefs.DeleteKey(key);
		}
		yield return null;
	}

	[UnityTearDown]
	public IEnumerator RestoreBestTimes() {
		foreach (var car in Enum.GetNames(T("GameManager+Cars"))) {
			string key = "BestTime_" + car;
			if (_savedBestTimes.TryGetValue(key, out float value)) PlayerPrefs.SetFloat(key, value);
			else PlayerPrefs.DeleteKey(key);
		}
		PlayerPrefs.Save();
		yield return null;
	}

	[UnityTest]
	public IEnumerator Lose_WhenTimeRunsOut_ShowsGameOver() {
		yield return StartRace();
		float before = TimeLeft;
		yield return new WaitForSeconds(1f);
		Assert.Less(TimeLeft, before, "time limit should count down");

		SetField(Instance("RaceTimeLimit"), "_timeLeft", 0.2f);
		yield return WaitUntil(() => SceneManager.GetActiveScene().name == "Results Scene", 10, "Results Scene");
		Assert.IsFalse((bool)Static("GameManager", "LastRaceWon"));
		Assert.AreEqual("You ran out of time.", Static("GameManager", "LastRaceReason"));
		yield return new WaitForSeconds(0.5f);
	}

	[UnityTest]
	public IEnumerator Win_AfterAllCheckpoints_ShowsWinAndSavesBestTime_ThenRestartWorks() {
		yield return StartRace();
		var laps = UnityEngine.Object.FindObjectOfType(T("LapsManager"));

		float before = TimeLeft;
		var first = (GameObject)Get(laps, "NextCheckpoint");
		Call(laps, "RemoveLastCheckpoint", first);
		Assert.Greater(TimeLeft, before, "passing a checkpoint should add time");

		int passed = 1;
		while (!(bool)Static("GameManager", "IsGameOver") && passed < 500) {
			Call(laps, "RemoveLastCheckpoint", (GameObject)Get(laps, "NextCheckpoint"));
			passed++;
			if (passed % 10 == 0) yield return null; // let the race clock run a little
		}
		Debug.Log("Checkpoints passed: " + passed);
		Assert.Greater(passed, 60, "3 laps should have many checkpoints");

		yield return WaitUntil(() => SceneManager.GetActiveScene().name == "Results Scene", 10, "Results Scene");
		Assert.IsTrue((bool)Static("GameManager", "LastRaceWon"));
		Assert.IsTrue((bool)Static("GameManager", "LastRaceNewRecord"));
		var raceTime = (TimeSpan)Static("GameManager", "LastRaceTime");
		Assert.Greater(raceTime.TotalSeconds, 0.0);
		var best = (TimeSpan)Call(Instance("GameManager"), "GetBestTime", Get(Instance("GameManager"), "choosenCarType"));
		Assert.AreEqual(raceTime.TotalSeconds, best.TotalSeconds, 0.01, "best time should be saved");

		// Restart button
		var restart = GameObject.Find("Restart Button").GetComponent<UnityEngine.UI.Button>();
		restart.onClick.Invoke();
		yield return WaitUntil(() => SceneManager.GetActiveScene().name == "Game Scene", 20, "restart");
		yield return WaitUntil(() => Started, 20, "countdown after restart");
		Assert.IsFalse((bool)Static("GameManager", "IsGameOver"));
	}

	[UnityTest]
	public IEnumerator Pickup_Boost_And_Cone_Work() {
		yield return StartRace();
		SetField(Instance("RaceTimeLimit"), "_timeLeft", 100f);

		// Time Pickup adds time
		var pickup = GameObject.Find("Time Pickups").transform.GetChild(0);
		float before = TimeLeft;
		Teleport(pickup.position, Vector3.zero);
		yield return new WaitForSeconds(0.3f);
		Assert.Greater(TimeLeft, before + 3f, "pickup should add about 5 seconds");
		Assert.IsFalse(pickup.Find("Visual").gameObject.activeSelf, "pickup should hide after collecting");

		// Boost Pad boosts the car
		var pad = GameObject.Find("Boost Pads").transform.GetChild(0);
		Teleport(pad.position + Vector3.up * 0.8f, Vector3.zero);
		yield return new WaitForSeconds(0.3f);
		Assert.IsTrue((bool)Get(Player.GetComponent(T("CarController")), "IsBoosting"), "car should be boosting");

		// Traffic Cone removes time when hit
		var cone = GameObject.Find("Traffic Cones").transform.GetChild(0);
		yield return new WaitForSeconds(3f); // let the boost wear off
		Vector3 dir = cone.forward;
		Teleport(cone.position - dir * 6f + Vector3.up * 0.8f, dir * 15f);
		before = TimeLeft;
		yield return new WaitForSeconds(1f);
		Assert.Less(TimeLeft, before - 1.5f, "hitting a cone should cost 2 seconds");
	}
}
