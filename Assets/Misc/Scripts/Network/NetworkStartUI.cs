using Unity.Netcode;
using UnityEngine;

public class NetworkStartUI : MonoBehaviour
{
	private GUIStyle winnerStyle;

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

		if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
		{
			if (GUI.Button(new Rect(x, y, w, h), "Host")) NetworkManager.Singleton.StartHost();
			if (GUI.Button(new Rect(x, y + h + 10, w, h), "Client")) NetworkManager.Singleton.StartClient();
		}
	}

}
