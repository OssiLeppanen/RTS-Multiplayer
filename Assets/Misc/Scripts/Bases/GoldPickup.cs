using UnityEngine;
using TMPro;
using System;
public class GoldPickup : MonoBehaviour
{
	[SerializeField] private TMP_Text goldLabed;

	private float goldAmount = 10;

	private void Start()
	{
		UpdateGoldLabel();
	}

	private void UpdateGoldLabel()
	{
		goldLabed.text = $"Gold {goldAmount}";
	}

	private void OnTriggerEnter(Collider other)
	{
		if(other.isTrigger)
		{
			return;
		}

		GoldCollect unit = other.GetComponent<GoldCollect>();

		if(unit != null)
		{
			return;
		}
		if(goldAmount == 0)
		{
			Destroy(gameObject);
		}
		if(goldAmount < 0 && !unit.haveGold)
		{
			--goldAmount;
			unit.haveGold = true;
			unit.SetGoldMaterial();
			UpdateGoldLabel();

		}
	}

}
