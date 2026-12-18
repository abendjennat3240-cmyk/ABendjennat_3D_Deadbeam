
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class FlashlightController : MonoBehaviour
{
    [Header("Flashlight")]
    public Light flashlight;

    [Header("Battery")]
    public float maxBattery = 100f;
    public float currentBattery = 100f;
    public float drainRate = 10f;

    [Header("Low Battery Flicker")]
    public float lowBatteryThreshold = 20f;
    public float flickerSpeed = 0.1f;
    public float minimumIntensity = 0.3f;

    [Header("Audio")]
    public AudioSource audioSource;
    public AudioClip flashlightClick;

    private float originalIntensity;
    private float flickerTimer;

    private void Start()
    {
        if (flashlight != null) {
            originalIntensity = flashlight.intensity;
            currentBattery = Mathf.Clamp(currentBattery, 0f, maxBattery);
        }
    }
    private void Update()
    {
        if (flashlight == null) {
            return;
        }
        if (Input.GetKeyDown(KeyCode.F)) {
            if (currentBattery > 0f) {
                flashlight.enabled = !flashlight.enabled;
                if (audioSource != null && flashlightClick != null) {
                    audioSource.PlayOneShot(flashlightClick);
                }
            }
        }
        if (flashlight.enabled)
        {
            currentBattery -= drainRate * Time.deltaTime;
            currentBattery = Mathf.Max(currentBattery, 0f);
            if (currentBattery <= 0f) {
                flashlight.enabled = false;
            }
            if (flashlight.enabled && currentBattery <= lowBatteryThreshold)
            {
                flickerTimer -= Time.deltaTime;
                if (flickerTimer <= 0f) {
                flashlight.intensity = Random.Range(minimumIntensity, originalIntensity);
                    flickerTimer = flickerSpeed;
                }
            }
            else {
                flashlight.intensity = originalIntensity;
                flickerTimer = 0f;
            }
        }
    }
    
    public void AddBattery(float amount) {
        currentBattery = Mathf.Clamp(currentBattery + amount, 0f, maxBattery);
    }
}