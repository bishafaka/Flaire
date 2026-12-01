using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Oven : Interactable
{
	[SerializeField] float timeToCook=5.0f;
	[SerializeField] Slider ovenSlider;
	[SerializeField] Transform ovenTray;
	PlayerController playerController;
	bool isCooking=false;
	GameObject inOvenProduct;

	// GETTERS
	public bool IsOccupied => inOvenProduct!=null;
	void Awake()
	{
		ovenSlider.gameObject.SetActive(false);
		ovenSlider.minValue=0f;
		ovenSlider.maxValue=timeToCook;
		ovenSlider.value=0f;
	}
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
		ovenSlider.gameObject.SetActive(true);
		ovenSlider.value=0f;
		float sliderValue=0f;
		while(sliderValue<timeToCook)
		{
			sliderValue+=Time.deltaTime;
			ovenSlider.value=sliderValue;
			yield return null;
		}
		ovenSlider.value=timeToCook;
		ovenSlider.gameObject.SetActive(false);
		item.SetStage(Food.Stage.Cooked);
		isCooking=false;
	}
}
