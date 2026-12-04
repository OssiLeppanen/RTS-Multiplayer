using Unity.Netcode;
using UnityEngine;

public class NetworkStartUI : MonoBehaviour
{
	private void OnGUI()
	{
		float w = 200f, h = 40f;
		float x = 10, y = 10;

		if (NetworkManager.Singleton == null)
		{
			return;
		}

		if (NetworkManager.Singleton.IsHost)
		{
			GUI.Label(new Rect(x, y, w, h), $"Connected players: {NetworkManager.Singleton.ConnectedClientsIds.Count}");
		}

		if (!NetworkManager.Singleton.IsClient && !NetworkManager.Singleton.IsServer)
		{
			if (GUI.Button(new Rect(x, y, w, h), "Host")) NetworkManager.Singleton.StartHost();
			if (GUI.Button(new Rect(x, y + h + 10, w, h), "Client")) NetworkManager.Singleton.StartClient();
			if (GUI.Button(new Rect(x, y + 2 *(h + 10), w, h), "Server")) NetworkManager.Singleton.StartServer();


		}
	}

}
