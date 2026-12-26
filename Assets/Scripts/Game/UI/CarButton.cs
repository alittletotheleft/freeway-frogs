using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class CarButton : MonoBehaviour
{
    [SerializeField] private GameState gameState;
    [SerializeField] private Car car;
    [SerializeField] private CarSelectEvent OnCarSelect;
    [Space]
    [Header("Button UI")]
    [SerializeField] private int waveUnlock = 0;
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text moneyText;
    [SerializeField] private TMP_Text cooldownText;
    [SerializeField] private Image carImage;

    private Button button;
    private bool isCooldown;

    private void Awake()
    {
        EnsureButton();
    }

    private void Start()
    {
        EnsureButton();
        if (car != null)
        {
            UpdateDisplay();
        }
    }

    public void Initialize(Car carPrefab, int? overrideWaveUnlock = null)
    {
        EnsureButton();
        car = carPrefab;
        waveUnlock = overrideWaveUnlock ?? (carPrefab != null ? carPrefab.WaveUnlock : 0);
        UpdateDisplay();
    }

    private void EnsureButton()
    {
        if (button == null)
        {
            button = GetComponent<Button>();
            button.onClick.AddListener(SelectCar);
        }
    }

    private void UpdateDisplay()
    {
        if (car == null) return;
        if (titleText != null) titleText.SetText($"{car.GetName()}");
        if (moneyText != null) moneyText.SetText($"{car.GetCost()}");
        if (cooldownText != null) cooldownText.SetText($"{car.GetCooldown():F1}");
        if (carImage != null) carImage.sprite = car.GetCarSprite();
    }

    private void Update()
    {
        if (car == null) return;
        UpdateDisplay();

        if (!isCooldown && button != null)
        {
            bool isUnlocked = gameState.Waves >= waveUnlock;
            bool canAfford = gameState.Money >= car.GetCost();

            button.interactable = isUnlocked && canAfford;
        }
    }

    private void SelectCar()
    {
        if (car == null) return;
        OnCarSelect.Invoke(car.gameObject, OnSelectComplete);
    }

    private void OnSelectComplete()
    {
        StartCoroutine(StartCooldown());
    }

    private IEnumerator StartCooldown()
    {
        if (button != null) button.interactable = false;
        float time = car.GetCooldown();
        isCooldown = true;

        while (time > 0)
        {
            if (cooldownText != null) cooldownText.SetText($"{time:F1}");
            time -= Time.deltaTime;
            yield return null;
        }

        if (button != null) button.interactable = true;
        if (cooldownText != null) cooldownText.SetText($"{car.GetCooldown():F1}");
        isCooldown = false;
    }

    // private void OnDrawGizmos()
    // {
    //     if (car == null) return;
    //     if (titleText != null) titleText.SetText($"{car.GetName()}");
    //     if (moneyText != null) moneyText.SetText($"$: {car.GetCost()}");
    //     if (cooldownText != null) cooldownText.SetText($"C: {car.GetCooldown():F1}");
    // }
}