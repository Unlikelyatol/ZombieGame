using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FlashLightSystem : MonoBehaviour
{
    [SerializeField] float lightDecay = .05f;
    [SerializeField] float angleDecay = 0.5f;
    [SerializeField] float minimumAngle = 40f;

    Light myLight;
    bool Enabled = false;
    private void Start()
    {
        myLight = GetComponent<Light>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.T) && Enabled == false)
        {
            Enabled = true;
            myLight.enabled = true;
        }
        else if (Input.GetKeyDown(KeyCode.T) && Enabled == true)
        {
            Enabled = false;
            myLight.enabled=false;
        }
        if (myLight.enabled == true) 
        {
            DecreaseLightAngle();
            DecreaseLightIntensity();
        }
    }

    private void DecreaseLightAngle()
    {
        if (myLight.spotAngle <= minimumAngle)
        {
            return;
        }
        else
        {
            myLight.spotAngle -= angleDecay * Time.deltaTime;
        }
    }

    private void DecreaseLightIntensity()
    {
        myLight.intensity -= lightDecay * Time.deltaTime;
    }
    public void IncreaseLight(float angle, float intensity)
    {
        myLight.intensity = intensity;
        myLight.spotAngle = angle;
    }

}
