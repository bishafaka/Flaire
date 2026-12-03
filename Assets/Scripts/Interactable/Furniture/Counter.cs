using System.Collections;
using UnityEngine;

public class Counter : Furniture
{
	[SerializeField] float timeToPrepare=1.0f;
	PlayerController playerController;
	bool isPreparing=false;
	InputManager inputManager;
	void Awake()
	{
		inputManager=GameManager.Instance.InputManager;
	}
	public override void Interact()
	{
		base.Interact();
		if(isPreparing)
			return;
		playerController=PlayerController.Instance;
		if(!playerController.IsHoldingSomething)
			return;
		Food item=playerController.HeldItem;
		if(item==null)
			return;
		if(item.CurrentStage!=Food.Stage.Ingredients)
			return;
		StartCoroutine(PrepareFood(item));
	}
	IEnumerator PrepareFood(Food item)
	{
		isPreparing=true;
		inputManager.SetPlayerState(InputManager.PlayerState.Cinematic);
		item.SliderOn();
		float sliderValue=0f;
		while(sliderValue<timeToPrepare)
		{
			sliderValue+=Time.deltaTime;
			item.Slider.value=Mathf.Clamp01(sliderValue/timeToPrepare);
			yield return null;
		}
		item.Slider.value=1f;
		item.SliderOff();
		item.SetStage(Food.Stage.Raw);
		isPreparing=false;
		inputManager.SetPlayerState(InputManager.PlayerState.Player);
	}
}
