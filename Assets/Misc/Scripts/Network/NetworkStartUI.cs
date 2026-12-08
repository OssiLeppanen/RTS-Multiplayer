using Unity.Netcode;
using UnityEngine;

public class NetworkStartUI : MonoBehaviour
{
	private GUIStyle winnerStyle;
	private RelayManager relayManager;
	private string joinCode = "";

	private void Awake()
	{
		relayManager = GetComponent<RelayManager>();
		if(relayManager == null)
		{
			relayManager = gameObject.AddComponent<RelayManager>();
		}
	}

	private void OnGUI()
	{
		float w = 200f, h = 40f;
		float x = 10, y = 10;
		Color purple = new Color(0.8f, 0.6f, 1f);
		Color red = new Color(1f, 0.4f, 0.4f);

		if (NetworkManager.Singleton == null)
		{
			return;
		}

		Vector2 connectedPlayersPosition = new Vector2(x, y);
		GoldCollect match = GoldCollect.Match;
		if(match != null)
		{
			float leaderboardX = Screen.width - w - x;
			float leaderboardHeight = 54f;
			GUI.Box(new Rect(leaderboardX, y, w, leaderboardHeight), "");

			Color previousColor = GUI.contentColor;
			GUI.contentColor = purple;
			GUI.Label(new Rect(leaderboardX + 8, y + 5, w - 16, 22), $"Purple Base: {match.GetBaseGold(1)}");
			GUI.contentColor = red;
			GUI.Label(new Rect(leaderboardX + 8, y + 27, w - 16, 22), $"Red Base: {match.GetBaseGold(2)}");
			GUI.contentColor = previousColor;

			connectedPlayersPosition = new Vector2(leaderboardX, y + leaderboardHeight + 4);
		}

		if (NetworkManager.Singleton.IsHost)
		{
			GUI.Label(new Rect(connectedPlayersPosition.x, connectedPlayersPosition.y, w, h), $"Connected players: {NetworkManager.Singleton.ConnectedClientsIds.Count}");
		}

		if(match != null && match.GetWinningBase() != 0)
		{
			if(winnerStyle == null)
			{
				winnerStyle = new GUIStyle(GUI.skin.box);
				winnerStyle.fontSize = 32;
				winnerStyle.fontStyle = FontStyle.Bold;
				winnerStyle.alignment = TextAnchor.MiddleCenter;
			}

			int winningBase = match.GetWinningBase();
			winnerStyle.normal.textColor = purple;
			if(winningBase == 2)
			{
				winnerStyle.normal.textColor = red;
			}

			float winnerWidth = 300f, winnerHeight = 80f;
			Rect winnerBox = new Rect((Screen.width - winnerWidth) / 2f, (Screen.height - winnerHeight) / 2f, winnerWidth, winnerHeight);
			GUI.Box(winnerBox, $"Base {winningBase} wins", winnerStyle);
		}

		DrawRelayMenu(NetworkManager.Singleton, x, y, w, h);
	}

	private void DrawRelayMenu(NetworkManager manager, float x, float y, float w, float h)
	{
		if(manager.IsHost && relayManager.HostCode != "")
		{
			GUI.Label(new Rect(x, y, w, 22), "Share this join code");
			GUI.TextField(new Rect(x, y + 24, w - 76, 26), relayManager.HostCode);
			if(GUI.Button(new Rect(x + w - 70, y + 24, 70, 26), "Copy"))
			{
				GUIUtility.systemCopyBuffer = relayManager.HostCode;
			}
			return;
		}

		if(manager.IsListening)
		{
			if(!manager.IsConnectedClient)
			{
				GUI.Label(new Rect(x, y, w, h), "Connecting to host...");
			}
			return;
		}

		bool previousEnabled = GUI.enabled;
		GUI.enabled = previousEnabled && !relayManager.IsBusy;
		if(GUI.Button(new Rect(x, y, w, h), "Host"))
		{
			relayManager.StartRelay();
		}

		GUI.Label(new Rect(x, y + h + 8, w, 22), "Enter join code");
		joinCode = GUI.TextField(new Rect(x, y + h + 32, w, 28), joinCode);
		if(GUI.Button(new Rect(x, y + h + 66, w, h), "Join"))
		{
			relayManager.JoinRelay(joinCode);
		}
		GUI.enabled = previousEnabled;

		string status = relayManager.Status;
		if(string.IsNullOrEmpty(status))
		{
			status = manager.DisconnectReason;
		}

		if(!string.IsNullOrEmpty(status))
		{
			GUI.Label(new Rect(x, y + h + 70 + h, w + 160, 30), status);
		}
	}

}
