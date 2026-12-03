using UnityEngine;

public class Display : Furniture
{
	[Header("Display Slots")]
	[SerializeField] DisplaySlot[] slots;
	public DisplaySlot[] Slots => slots;
}
