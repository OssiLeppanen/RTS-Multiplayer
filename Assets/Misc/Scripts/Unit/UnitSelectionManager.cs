using System;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class UnitSelectionManager : MonoBehaviour
{
	public static UnitSelectionManager Instance { get; set;}

	public List<GameObject> allUnitsList = new List<GameObject>();
	public List<GameObject> unitsSelected = new List<GameObject>();

	public LayerMask clickable;
	public LayerMask ground;
	public GameObject groundMarker;

	private Camera cam;

	private void Awake()
	{
		if(Instance != null && Instance != this)
		{
			Destroy(gameObject);
		}
		else
		{
			Instance = this;
		}
	}

	private void Start()
	{
		cam = Camera.main;
	}
	private void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			RaycastHit hit;
			Ray ray = cam.ScreenPointToRay(Input.mousePosition);

			// If we are hitting clickable object
			if (Physics.Raycast(ray, out hit, Mathf.Infinity, clickable))
			{
				if(Input.GetKey(KeyCode.LeftShift))
				{
					MultiSelect(hit.collider.gameObject);
				}
				SelectByClicking(hit.collider.gameObject);
			}
			else // If we are not hitting clickable object
			{
				if(!Input.GetKey(KeyCode.LeftShift))
				{
					DeselectAll();

				}
			}
		}
	}

	private void MultiSelect(GameObject unit)
	{
		if(unitsSelected.Contains(unit) == false)
		{
			unitsSelected.Add(unit);
			EnableUnitMovement(unit, true);
		}
		else
		{
			EnableUnitMovement(unit, false);
			unitsSelected.Remove(unit);
		}
	}

	private void DeselectAll()
	{
		foreach(var unit in unitsSelected)
		{
			EnableUnitMovement(unit, false);
		}
		unitsSelected.Clear();
	}

	private void SelectByClicking(GameObject unit)
	{
		DeselectAll();

		unitsSelected.Add(unit);

		EnableUnitMovement(unit,true);
	}

	private void EnableUnitMovement(GameObject unit, bool shouldMove)
	{
		unit.GetComponent<UnitMovement>().enabled = shouldMove;
	}
}
