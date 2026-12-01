using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class Counter : Interactable
{
	[SerializeField] float timeToPrepare=1.0f;
	[SerializeField] Slider counterSlider;
	PlayerController playerController;
	bool isPreparing=false;
	InputManager inputManager;
	void Awake()
	{
		inputManager=GameManager.Instance.InputManager;
		counterSlider.gameObject.SetActive(false);
		counterSlider.minValue=0f;
		counterSlider.maxValue=timeToPrepare;
		counterSlider.value=0f;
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
		counterSlider.gameObject.SetActive(true);
		counterSlider.value=0f;
		float sliderValue=0f;
		while(sliderValue<timeToPrepare)
		{
			sliderValue+=Time.deltaTime;
			counterSlider.value=sliderValue;
			yield return null;
		}
		counterSlider.value=timeToPrepare;
		counterSlider.gameObject.SetActive(false);
		item.SetStage(Food.Stage.Raw);
		isPreparing=false;
		inputManager.SetPlayerState(InputManager.PlayerState.Player);
	}
}
