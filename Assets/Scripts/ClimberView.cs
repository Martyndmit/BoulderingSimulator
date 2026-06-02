using UnityEngine;
using UnityEngine.UI;

public class ClimberView : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private Slider staminaBar;
    [SerializeField] private Slider gripBar;
    
    [Header("Effects")]
    [SerializeField] private ParticleSystem chalkParticleSystem;
    
    [Header("Model Reference")]
    [SerializeField] private ClimbingController controller;

    private void OnEnable()
    {
        ChalkBag.OnChalkUsed += PlayChalkEffect;
    }

    private void OnDisable()
    {
        ChalkBag.OnChalkUsed -= PlayChalkEffect;
    }

    private void PlayChalkEffect()
    {
        if (chalkParticleSystem != null) 
        {
            chalkParticleSystem.Play();
        }
    }

    private void Update()
    {
        if (controller != null && controller.ClimberData != null)
        {
            staminaBar.value = controller.ClimberData.CurrentStamina;
            gripBar.value = controller.ClimberData.GripLevel;
        }
    }
}