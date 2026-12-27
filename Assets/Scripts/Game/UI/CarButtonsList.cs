using System.Collections.Generic;
using UnityEngine;

public class CarButtonsList : MonoBehaviour
{
    [SerializeField] private CarButton carButtonPrefab;
    [SerializeField] private Transform buttonsContainer;
    [SerializeField] private bool clearExistingChildren = false;
    [SerializeField] private List<Car> carPrefabs = new List<Car>();
    
    private readonly List<CarButton> spawnedButtons = new List<CarButton>();

    private void Awake()
    {
        PopulateButtons();
    }

    public void PopulateButtons()
    {
        if (carButtonPrefab == null)
        {
            Debug.LogError($"{name}: CarButton prefab is not assigned on CarButtonsList.", this);
            return;
        }

        Transform parentTransform = buttonsContainer != null ? buttonsContainer : transform;

        if (clearExistingChildren)
        {
            for (int j = parentTransform.childCount - 1; j >= 0; j--)
            {
                Destroy(parentTransform.GetChild(j).gameObject);
            }
        }

        spawnedButtons.Clear();

        foreach (Car carPrefab in carPrefabs)
        {
            if (carPrefab == null) continue;

            CarButton buttonInstance = Instantiate(carButtonPrefab, parentTransform);
            buttonInstance.Initialize(carPrefab);
            spawnedButtons.Add(buttonInstance);
        }
    }
    
    public void ResetAllCooldowns()
    {
        foreach (CarButton button in spawnedButtons)
        {
            if (button != null)
            {
                button.TriggerCooldown();
            }
        }
    }
}