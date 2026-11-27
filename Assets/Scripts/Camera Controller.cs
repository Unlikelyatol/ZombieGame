using Cinemachine;
using StarterAssets;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] CinemachineVirtualCamera Camera;
    FirstPersonController controller;
    [SerializeField] float RegularFOV = 50f;
    [SerializeField] float ADSFOV = 20f;
    [SerializeField] float ADSSens = 0.5f;
    [SerializeField] float RegularSens = 1.0f;
    private void Start()
    {
        controller = GetComponentInParent<FirstPersonController>();
    }
    private void Update()
    {
        if (Input.GetButton("Fire2"))
        {
            Camera.m_Lens.FieldOfView = ADSFOV;
            controller.RotationSpeed = ADSSens;
        }
        else
        {
            Camera.m_Lens.FieldOfView = RegularFOV;
            controller.RotationSpeed = RegularSens;
        }
    }
}
