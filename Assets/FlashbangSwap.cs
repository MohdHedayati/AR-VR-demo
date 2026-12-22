using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class FlashbangSwap : MonoBehaviour
{
    public GameObject carModel;
    public GameObject robotModel;
    public Image flashPanel;

    private float currentScale = 1.0f;

    public void TriggerSwap()
    {
        StartCoroutine(FlashRoutine());
    }

    private IEnumerator FlashRoutine()
    {
        // 1. Flash the screen white
        Color flashColor = flashPanel.color;
        flashColor.a = 1f; 
        flashPanel.color = flashColor;
        flashPanel.gameObject.SetActive(true);

        // 2. TOGGLE THE MODELS
        // Check if the car is currently visible
        bool isCarActive = carModel.activeSelf; 
        
        // Make the car the opposite of what it was, and the robot the opposite of the car
        carModel.SetActive(!isCarActive); 
        robotModel.SetActive(isCarActive); 

        // 3. Make sure the newly swapped model matches our current size
        ApplyScale();

        // 4. Fade out the white screen
        float fadeDuration = 1.5f;
        float timer = 0f;

        while (timer < fadeDuration)
        {
            timer += Time.deltaTime;
            flashColor.a = 1f - (timer / fadeDuration);
            flashPanel.color = flashColor;
            yield return null;
        }

        flashPanel.gameObject.SetActive(false);
    }

    public void IncreaseScale()
    {
        currentScale += 0.1f;
        ApplyScale();
    }

    public void DecreaseScale()
    {
        currentScale -= 0.1f;
        if (currentScale < 0.1f) 
        {
            currentScale = 0.1f;
        }
        ApplyScale();
    }

    private void ApplyScale()
    {
        Vector3 newScale = new Vector3(currentScale, currentScale, currentScale);
        carModel.transform.localScale = newScale;
        robotModel.transform.localScale = newScale;
    }
}