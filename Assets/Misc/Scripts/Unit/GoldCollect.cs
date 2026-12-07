using UnityEngine;

public class GoldCollect : MonoBehaviour
{
	public Material GoldMat;
	public Material NoGoldMat;
	public bool haveGold = false;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        haveGold = false;

	}

	// Update is called once per frame
	void Update()
    {
        

    }
	private void OnTriggerEnter(Collider other)
	{
        BaseScriipt baseScriipt = other.GetComponent<BaseScriipt>();
        if (haveGold && baseScriipt != null)
        {
            haveGold = false;
			SetNoGoldMaterial();
        }
	}

	public void SetGoldMaterial()
	{
		GetComponent<MeshRenderer>().sharedMaterial = GoldMat;

	}
	public void SetNoGoldMaterial()
	{
		GetComponent<MeshRenderer>().sharedMaterial = NoGoldMat;

	}
}
