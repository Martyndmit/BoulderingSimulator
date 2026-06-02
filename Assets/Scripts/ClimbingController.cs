using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class ClimbingController : MonoBehaviour
{
    [Header("Data Models")]
    public ClimberModel ClimberData = new ClimberModel();
    private HoldComponent currentHold;

    [Header("Physics & Movement")]
    private Rigidbody myRigidbody;
    private bool isMoving = false;
    private Vector3 targetPosition;
    public float moveSpeed = 5f;

    [Header("Audio")]
    [SerializeField] private AudioSource ambientAudioSource;
    [SerializeField] private AudioSource sfxAudioSource;
    [SerializeField] private AudioClip heavyBreathingClip;
    [SerializeField] private AudioClip fallMatImpactClip;

    private bool playedFallSound = false;

    void Awake()
    {
        myRigidbody = GetComponent<Rigidbody>();
        myRigidbody.isKinematic = true;
    }

    void Start()
    {
        ClimberData.EquippedItems.Add(new ChalkBag());
        ClimberData.EquippedItems.Add(new FingerTape());
    }

    void Update()
    {
        if (ClimberData.State == ClimberState.Falling) return;

        if (isMoving)
        {
            HandleMovement();
        }
        else if (ClimberData.State == ClimberState.Climbing)
        {
            HandleClimbingState();
        }

        HandleAudioFX();
    }

    private void HandleMovement()
    {
        transform.position = Vector3.Lerp(transform.position, targetPosition, Time.deltaTime * moveSpeed);

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            transform.position = targetPosition;
            isMoving = false;
            ClimberData.State = ClimberState.Climbing;
        }
    }

    private void HandleClimbingState()
    {
        if (currentHold == null) return;

        // 1. Віднімаємо гріп на пасивах
        if (currentHold.Data.Type == HoldType.Sloper)
        {
            ClimberData.GripLevel -= 15f * Time.deltaTime;
        }

        // 2. Віднімаємо витривалість
        ClimberData.CurrentStamina -= currentHold.Data.StaminaDrainRate * Time.deltaTime;

        // 3. Застосовуємо ТІЛЬКИ пасивні предмети інвентарю
        foreach (var item in ClimberData.EquippedItems)
        {
            // Пропускаємо магнезію, бо вона має активуватися тільки кнопкою C!
            if (item is ChalkBag) continue;

            item.ApplyEffect(ClimberData, currentHold.Data);
        }

        // 4. Перевірка на зрив
        if (ClimberData.CurrentStamina <= 0 || ClimberData.GripLevel <= 0)
        {
            Fall();
        }
    }

    private void HandleAudioFX()
    {
        float staminaPercentage = ClimberData.CurrentStamina / ClimberData.MaxStamina;
        if (staminaPercentage < 0.2f && ClimberData.State == ClimberState.Climbing)
        {
            if (!ambientAudioSource.isPlaying)
            {
                ambientAudioSource.clip = heavyBreathingClip;
                ambientAudioSource.loop = true;
                ambientAudioSource.Play();
            }
        }
        else if (staminaPercentage >= 0.2f || ClimberData.State == ClimberState.Falling)
        {
            if (ambientAudioSource.isPlaying && ambientAudioSource.clip == heavyBreathingClip)
            {
                ambientAudioSource.Stop();
            }
        }
    }

    // НОВИЙ МЕТОД: викликається з Input-контролера при кліку миші
    public void InitiateMovementToHold(HoldComponent hold)
    {
        if (ClimberData.State == ClimberState.Falling || isMoving) return;

        targetPosition = hold.transform.position;
        isMoving = true;
        ClimberData.State = ClimberState.Idle; // Тимчасово зупиняємо витрату сил у польоті
    }

    // Фізична фіксація хвату при перетині тригера зачепа
    public void OnTriggerEnter(Collider other)
    {
        HoldComponent hold = other.GetComponent<HoldComponent>();
        if (hold != null && ClimberData.State != ClimberState.Falling)
        {
            currentHold = hold;
            transform.position = hold.transform.position; // Остаточна фіксація в точці
            isMoving = false;
            ClimberData.State = ClimberState.Climbing; // Вмикаємо виснаження для нового зачепа
            Debug.Log($"Фізичний хват зафіксовано на зачепі: {hold.Data.Type}");
        }
    }

    public void UseChalk()
    {
        var chalk = ClimberData.EquippedItems.Find(item => item is ChalkBag);
        if (chalk != null)
        {
            chalk.ApplyEffect(ClimberData);
        }
    }

    private void Fall()
    {
        ClimberData.State = ClimberState.Falling;
        myRigidbody.isKinematic = false;

        if (!playedFallSound)
        {
            sfxAudioSource.PlayOneShot(fallMatImpactClip);
            playedFallSound = true;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Mats") && ClimberData.State == ClimberState.Falling)
        {
            myRigidbody.linearVelocity = Vector3.zero;
            myRigidbody.isKinematic = true;
        }
    }
}