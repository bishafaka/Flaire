using System.Collections;
using UnityEngine;

public class Oven : Furniture
{
	[SerializeField] float timeToCook=5.0f;
	[SerializeField] Transform ovenTray;
	PlayerController playerController;
	bool isCooking=false;
	GameObject inOvenProduct;

	// GETTERS
	public bool IsOccupied => inOvenProduct!=null;

	public override void Interact()
	{
		base.Interact();
		if(isCooking)
			return;
		playerController=PlayerController.Instance;
		if(playerController.IsHoldingSomething)
		{
			if(IsOccupied)
				return;
			Food item=playerController.HeldItem;
			if(item==null || item.CurrentStage!=Food.Stage.Raw)
				return;
			GameObject product=playerController.DisplayHeldRecipe();
			if(product==null)
				return;
			inOvenProduct=product;
			product.transform.SetParent(ovenTray);
			product.transform.localPosition=Vector3.zero;
			product.transform.localRotation=Quaternion.identity;
			StartCoroutine(CookFood(item));
		}
		else
		{
			if(!IsOccupied)
				return;
			Food item=inOvenProduct.GetComponent<Food>();
			bool hasProductBeenPicked=playerController.PickUpRecipe(item.Recipe, Food.Stage.Cooked);
			if(!hasProductBeenPicked)
				return;
			Destroy(inOvenProduct);
			inOvenProduct=null;
		}
	}
	IEnumerator CookFood(Food item)
	{
		isCooking=true;
		item.SliderOn();
		float sliderValue=0f;
		while(sliderValue<timeToCook)
		{
			sliderValue+=Time.deltaTime;
			item.Slider.value=Mathf.Clamp01(sliderValue/timeToCook);
			yield return null;
		}
		item.Slider.value=1f;
		item.SliderOff();
		item.SetStage(Food.Stage.Cooked);
		isCooking=false;
	}
}
