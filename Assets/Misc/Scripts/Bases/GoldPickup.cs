using UnityEngine;
using TMPro;

public class GoldPickup : MonoBehaviour
{
	[SerializeField] private TMP_Text goldLabed;

	private void OnEnable()
	{
		GoldCollect.GoldChanged += UpdateGoldLabel;
		UpdateGoldLabel();
	}

	private void OnDisable()
	{
		GoldCollect.GoldChanged -= UpdateGoldLabel;
	}

	private void UpdateGoldLabel()
	{
		int goldAmount = GoldCollect.StartingGold;
		GoldCollect match = GoldCollect.Match;
		if(match != null)
		{
			goldAmount = match.GetPileGold();
		}

		goldLabed.text = $"Gold {goldAmount}";
	}

	private void OnTriggerEnter(Collider other)
	{
		GoldCollect match = GoldCollect.Match;
		if(other.isTrigger || match == null || !match.IsServer)
		{
			return;
		}

		GoldCollect unit = other.GetComponent<GoldCollect>();
		match.TryCollect(unit);
	}
}
