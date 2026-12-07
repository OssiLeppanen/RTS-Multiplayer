using UnityEngine;

public class GoldCollect : MonoBehaviour
{
    bool haveGold = false;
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
        if (haveGold && other.GetComponent<>)
        {

        }
	}
}
