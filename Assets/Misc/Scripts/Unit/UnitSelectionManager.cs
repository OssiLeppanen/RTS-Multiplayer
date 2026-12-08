using NUnit.Framework;
using System;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class UnitSelectionManager : MonoBehaviour
{
	public static UnitSelectionManager Instance { get; set;}

	public List<GameObject> allUnitsList = new List<GameObject>();
	public List<GameObject> unitsSelected = new List<GameObject>();

	public LayerMask clickable;
	public LayerMask ground;
	public LayerMask attackable;
	//bool attackCursorVisible = false;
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
				UnitMovement movement = hit.collider.GetComponentInParent<UnitMovement>();
				if(movement == null)
				{
					return;
				}

				if(Input.GetKey(KeyCode.LeftShift))
				{
					MultiSelect(movement.gameObject);
				}
				else
				{
					SelectByClicking(movement.gameObject);

				}
			}
			else // If we are not hitting clickable object
			{
				if(!Input.GetKey(KeyCode.LeftShift))
				{
					DeselectAll();

				}
			}
		}


		if (Input.GetMouseButtonDown(1) && unitsSelected.Count > 0)
		{
			RaycastHit hit;
			Ray ray = cam.ScreenPointToRay(Input.mousePosition);

			// If we are hitting clickable object
			if (Physics.Raycast(ray, out hit, Mathf.Infinity, ground))
			{
				groundMarker.transform.position = hit.point;
				 
				groundMarker.SetActive(false);
				groundMarker.SetActive(true);
			}
		}


		//Attack Target

		if (unitsSelected.Count  > 0 && AtleastOneOffensiveUnit(unitsSelected))
		{
			RaycastHit hit;
			Ray ray = cam.ScreenPointToRay(Input.mousePosition);

			// If we are hitting clickable object
			if (Physics.Raycast(ray, out hit, Mathf.Infinity, attackable))
			{
				Debug.Log("Enemy Hovered with mouse");
				//attackCursorVisible = true;

				if (Input.GetMouseButtonDown(1))
				{
					Transform target = hit.transform;
					foreach(GameObject unit in unitsSelected)
					{
						if(unit.GetComponent<AttackController>().targetToAttack = target)
						{
							unit.GetComponent<AttackController>().targetToAttack = target;
						}
					}
				}

			}
		}
		else
		{
			//attackCursorVisible = false;
		}

	}

	private bool AtleastOneOffensiveUnit(List<GameObject> unitsSelected)
	{
		foreach (GameObject unit in unitsSelected)
		{
			if (unit.GetComponent<AttackController>())
			{
				return true;
			}
		}
		return false;

	}

	private void MultiSelect(GameObject unit)
	{
		if(!CanSelectUnit(unit))
		{
			return;
		}

		if(unitsSelected.Contains(unit) == false)
		{
			unitsSelected.Add(unit);
			SelectUnit(unit, true);
		}
		else
		{
			SelectUnit(unit, false);
			unitsSelected.Remove(unit);
		}
	}

	public void DeselectAll()
	{
		foreach(var unit in unitsSelected)
		{
			SelectUnit(unit, false);


		}

		groundMarker.SetActive(false);

		unitsSelected.Clear();
	}

	private void SelectUnit(GameObject unit, bool IsSelected)
	{
		TriggerSelectionIndicator(unit, IsSelected);
		EnableUnitMovement(unit, IsSelected);
	}
	private void SelectByClicking(GameObject unit)
	{
		if(!CanSelectUnit(unit))
		{
			return;
		}

		DeselectAll();
		unitsSelected.Add(unit);
		SelectUnit(unit, true);
	}

	private void EnableUnitMovement(GameObject unit, bool shouldMove)
	{
		unit.GetComponent<UnitMovement>().enabled = shouldMove;
	}

	private void TriggerSelectionIndicator(GameObject unit, bool isVisible)
	{
		unit.transform.GetChild(0).gameObject.SetActive(isVisible);
	}

	internal void DragSelect(GameObject unit)
	{
		if(!CanSelectUnit(unit))
		{
			return;
		}

		if(unitsSelected.Contains(unit)== false)
		{
			unitsSelected.Add(unit);
			SelectUnit(unit, true);
		}
	}

	private bool CanSelectUnit(GameObject unit)
	{
		UnitMovement movement = unit.GetComponent<UnitMovement>();
		return movement != null && (!movement.IsSpawned || movement.IsOwner);
	}
}
