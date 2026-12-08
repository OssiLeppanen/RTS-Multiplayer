using TMPro;
using UnityEngine;

public class BaseScriipt : MonoBehaviour
{
	[SerializeField] private TMP_Text goldLabed;

	private int baseNumber;

	private void Awake()
	{
		if(gameObject.name == "Base1")
		{
			baseNumber = 1;
		}
		else if(gameObject.name == "Base2")
		{
			baseNumber = 2;
		}
	}

	private void OnEnable()
	{
		GoldCollect.GoldChanged += UpdateGoldLabel;
		UpdateGoldLabel();
	}

	private void OnDisable()
	{
		GoldCollect.GoldChanged -= UpdateGoldLabel;
	}

	private void OnTriggerEnter(Collider other)
	{
		GoldCollect match = GoldCollect.Match;
		if(other.isTrigger || baseNumber == 0 || match == null || !match.IsServer)
		{
			return;
		}

		GoldCollect unit = other.GetComponent<GoldCollect>();
		match.TryDeposit(unit, baseNumber);
	}

	private void UpdateGoldLabel()
	{
		int goldAmount = 0;
		GoldCollect match = GoldCollect.Match;
		if(baseNumber != 0 && match != null)
		{
			goldAmount = match.GetBaseGold(baseNumber);
		}

		goldLabed.text = $"Gold {goldAmount}";
	}
}
