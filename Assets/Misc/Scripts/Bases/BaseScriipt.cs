using TMPro;
using UnityEngine;

public class BaseScriipt : MonoBehaviour
{
	[SerializeField] private TMP_Text goldLabed;

	private float goldAmount = 0;



	private void Start()
	{
		UpdateGoldLabel();
	}

	private void OnTriggerEnter(Collider other)
	{
		if (other.isTrigger)
		{
			return;
		}

		GoldCollect unit = other.GetComponent<GoldCollect>();

		if (unit == null)
		{
			return;
		}
		if (goldAmount == 10)
		{
			// Win con
		}
		if (goldAmount < 10 && unit.haveGold)
		{
			++goldAmount;
			unit.haveGold = false;
			unit.SetNoGoldMaterial();
			UpdateGoldLabel();

		}
	}
	private void UpdateGoldLabel()
	{
		goldLabed.text = $"Gold {goldAmount}";
	}
}
