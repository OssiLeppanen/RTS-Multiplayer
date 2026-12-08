using System;
using UnityEngine;

public class Unit : MonoBehaviour
{

    void Start()
    {
        UnitSelectionManager.Instance.allUnitsList.Add(gameObject);
    }


	private void OnDestroy()
    {
		UnitSelectionManager manager = UnitSelectionManager.Instance;
		if(manager != null)
		{
			manager.allUnitsList.Remove(gameObject);
			manager.unitsSelected.Remove(gameObject);
		}

	}
}
