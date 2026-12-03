#if UNITY_EDITOR
using System;
#endif
using UnityEngine;

public class Furniture : Interactable
{
	public string furnitureID;
	public enum Category { Default, Mandatory, Display }
	public Category category;

// ID GENERATOR
#if UNITY_EDITOR
	void OnValidate()
	{
		if(string.IsNullOrEmpty(furnitureID))
		{
			furnitureID=Guid.NewGuid().ToString("N").Substring(0, 10);
			UnityEditor.EditorUtility.SetDirty(this);
		}
	}
#endif
}
