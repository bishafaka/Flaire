using UnityEngine;
using UnityEngine.UI;

public class Food : MonoBehaviour
{
	public enum Stage { Ingredients, Raw, Cooked }
	[Header("Canvas")]
	[SerializeField] Canvas canvas;
	[SerializeField] Slider slider;
	[SerializeField] Vector3 sliderOffset=new Vector3(0, -0.5f, 0);
	[Header("Mesh")]
	[SerializeField] GameObject ingredientsMesh;
	[SerializeField] GameObject rawMesh;
	[SerializeField] GameObject cookedMesh;
	[Header("Recipe Data")]
	[SerializeField] Recipe recipe;
	[SerializeField] Stage stage;
	Camera mainCamera;

// GETTERS
	public Recipe Recipe => recipe;
	public Stage CurrentStage => stage;
	public Slider Slider => slider;

// INIT ITEM
	public void Init(Recipe newRecipe, Stage newStage)
	{
		recipe=newRecipe;
		SetStage(newStage);
		mainCamera=Camera.main;
		SliderOff();
	}
	void LateUpdate()
	{
		if(slider==null || canvas==null)
			return;
		Vector3 worldPosition=transform.position+sliderOffset;
		Vector3 screenPosition=mainCamera.WorldToScreenPoint(worldPosition);
		slider.transform.position=screenPosition;
	}

// SLIDER INTERACTION
	public void SliderOn()
	{
		slider.value=0;
		slider.gameObject.SetActive(true);
	}
	public void SliderOff()
	{
		slider.value=0;
		slider.gameObject.SetActive(false);
	}

// CHANGE VISUAL STAGE
	public void SetStage(Stage newStage)
	{
		stage=newStage;
		ingredientsMesh.SetActive(stage==Stage.Ingredients);
		rawMesh.SetActive(stage==Stage.Raw);
		cookedMesh.SetActive(stage==Stage.Cooked);
	}
}
