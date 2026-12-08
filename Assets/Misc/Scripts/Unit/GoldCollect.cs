using System;
using Unity.Netcode;
using UnityEngine;

public class GoldCollect : NetworkBehaviour
{
	public const int StartingGold = 19;

	public static GoldCollect Match { get; private set; }
	public static event Action GoldChanged;

	public Material GoldMat;
	public Material NoGoldMat;

	private NetworkVariable<bool> haveGold = new NetworkVariable<bool>();
	private NetworkVariable<int> pileGold = new NetworkVariable<int>(StartingGold);
	private NetworkVariable<int> base1Gold = new NetworkVariable<int>();
	private NetworkVariable<int> base2Gold = new NetworkVariable<int>();
	private NetworkVariable<int> winningBase = new NetworkVariable<int>();

	public int GetPileGold()
	{
		return pileGold.Value;
	}

	public int GetWinningBase()
	{
		return winningBase.Value;
	}

	public override void OnNetworkSpawn()
	{
		haveGold.OnValueChanged += UpdateGoldMaterial;
		UpdateGoldMaterial(false, haveGold.Value);

		if(NetworkObject.IsPlayerObject && OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId)
		{
			Match = this;
			pileGold.OnValueChanged += UpdateGoldLabels;
			base1Gold.OnValueChanged += UpdateGoldLabels;
			base2Gold.OnValueChanged += UpdateGoldLabels;
			UpdateGoldLabels(0, 0);
		}
	}

	public override void OnNetworkDespawn()
	{
		haveGold.OnValueChanged -= UpdateGoldMaterial;

		if(Match == this)
		{
			pileGold.OnValueChanged -= UpdateGoldLabels;
			base1Gold.OnValueChanged -= UpdateGoldLabels;
			base2Gold.OnValueChanged -= UpdateGoldLabels;
			Match = null;
			UpdateGoldLabels(0, 0);
		}
	}

	public int GetBaseGold(int baseNumber)
	{
		if(baseNumber == 1)
		{
			return base1Gold.Value;
		}

		return base2Gold.Value;
	}

	public void TryCollect(GoldCollect unit)
	{
		if(!CanTransfer(unit) || unit.haveGold.Value || pileGold.Value == 0)
		{
			return;
		}

		unit.haveGold.Value = true;
		pileGold.Value--;
	}

	public void TryDeposit(GoldCollect unit, int baseNumber)
	{
		if(!CanTransfer(unit) || !unit.haveGold.Value)
		{
			return;
		}

		int unitBase = 2;
		if(unit.OwnerClientId == Unity.Netcode.NetworkManager.ServerClientId)
		{
			unitBase = 1;
		}

		if(baseNumber != unitBase)
		{
			return;
		}

		NetworkVariable<int> score = base1Gold;
		if(baseNumber == 2)
		{
			score = base2Gold;
		}

		unit.haveGold.Value = false;
		score.Value++;

		if(score.Value == 5)
		{
			NetworkManager.GetComponent<PlayerSpawns>().SpawnBonusUnit(unit.OwnerClientId);
		}
		else if(score.Value == 10)
		{
			winningBase.Value = baseNumber;
		}
	}

	private bool CanTransfer(GoldCollect unit)
	{
		return IsServer && IsSpawned && winningBase.Value == 0 && NetworkManager.ConnectedClientsIds.Count == 2 && unit != null && unit.IsSpawned;
	}

	private void UpdateGoldMaterial(bool previous, bool carrying)
	{
		MeshRenderer mesh = GetComponent<MeshRenderer>();
		if(carrying)
		{
			mesh.sharedMaterial = GoldMat;
		}
		else
		{
			mesh.sharedMaterial = NoGoldMat;
		}
	}

	private void UpdateGoldLabels(int previous, int current)
	{
		if(GoldChanged != null)
		{
			GoldChanged();
		}
	}
}
