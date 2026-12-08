using TMPro;
using Unity.Services.Authentication;
using Unity.Services.Core;
using UnityEngine;
using System;
using System.Threading.Tasks;
using Unity.Services.Relay.Models;
using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using Unity.Services.Relay;

public class RelayManager : MonoBehaviour
{
	[SerializeField] private TextMeshProUGUI joinCodeText;
	[SerializeField] private TMP_InputField joinCodeInputField;

	public string HostCode { get; private set; } = "";
	public string Status { get; private set; } = "";
	public bool IsBusy { get; private set; }

	public async void StartRelay()
	{
		if(IsBusy)
		{
			return;
		}

		IsBusy = true;
		HostCode = "";
		Status = "Creating join code...";
		try
		{
			await SignIn();
			HostCode = await StartHostWithRelay();
			Status = "";

			if(joinCodeText != null)
			{
				joinCodeText.text = HostCode;
			}
		}
		catch(Exception error)
		{
			Status = "Could not host through Relay. See the Unity Console.";
			Debug.LogException(error);
		}
		finally
		{
			IsBusy = false;
		}
	}

	public void JoinRelay()
	{
		if(joinCodeInputField != null)
		{
			JoinRelay(joinCodeInputField.text);
		}
	}

	public async void JoinRelay(string joinCode)
	{
		if(IsBusy)
		{
			return;
		}

		joinCode = joinCode.Trim().ToUpperInvariant();
		if(joinCode == "")
		{
			Status = "Enter the host's join code.";
			return;
		}

		IsBusy = true;
		Status = "Joining through Relay...";
		try
		{
			await SignIn();
			bool started = await StartClientWithRelay(joinCode);
			Status = "";
			if(!started)
			{
				Status = "Could not start the client.";
			}
		}
		catch(Exception error)
		{
			Status = "Could not join. Check the code and make sure the host is still running.";
			Debug.LogException(error);
		}
		finally
		{
			IsBusy = false;
		}
	}

	private async Task SignIn()
	{
		await UnityServices.InitializeAsync();
		if(!AuthenticationService.Instance.IsSignedIn)
		{
			await AuthenticationService.Instance.SignInAnonymouslyAsync();
		}
	}

	private async Task<string> StartHostWithRelay(int maxConnections = 1)
	{
		Allocation allocation = await RelayService.Instance.CreateAllocationAsync(maxConnections);
		string joinCode = await RelayService.Instance.GetJoinCodeAsync(allocation.AllocationId);

		NetworkManager manager = NetworkManager.Singleton;
		if(this == null || manager == null)
		{
			return "";
		}

		UnityTransport transport = manager.GetComponent<UnityTransport>();
		transport.SetRelayServerData(AllocationUtils.ToRelayServerData(allocation, "dtls"));
		if(!manager.StartHost())
		{
			throw new InvalidOperationException("Could not start the host.");
		}

		return joinCode;
	}

	private async Task<bool> StartClientWithRelay(string joinCode)
	{
		JoinAllocation joinAllocation = await RelayService.Instance.JoinAllocationAsync(joinCode);

		NetworkManager manager = NetworkManager.Singleton;
		if(this == null || manager == null)
		{
			return false;
		}

		UnityTransport transport = manager.GetComponent<UnityTransport>();
		transport.SetRelayServerData(AllocationUtils.ToRelayServerData(joinAllocation, "dtls"));
		return manager.StartClient();
	}
}
