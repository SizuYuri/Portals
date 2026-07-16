using UnityEngine;
using UnityEngine.InputSystem;

public enum LocationId
{
    LocationA,
    LocationB
}

public class LocationSwitchManager : MonoBehaviour
{
    [Header("Locations")]
    [SerializeField] private GameObject locationA;
    [SerializeField] private GameObject locationB;

    [Header("Optimization")]
    [SerializeField] private bool useLocationOptimization = true;

    [Header("Input")]
    [SerializeField] private bool enableDebugHotkeys = true;

    [Header("Current State")]
    [SerializeField] private LocationId currentLocation = LocationId.LocationA;

    public bool UseLocationOptimization => useLocationOptimization;
    public LocationId CurrentLocation => currentLocation;

    private void Start()
    {
        ApplyLocationState(currentLocation);
    }

    private void Update()
    {
        if (!enableDebugHotkeys || Keyboard.current == null)
            return;

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
            SetOptimizationMode(false);

        if (Keyboard.current.digit2Key.wasPressedThisFrame)
            SetOptimizationMode(true);
    }

    public void SwitchToLocation(LocationId targetLocation)
    {
        currentLocation = targetLocation;
        ApplyLocationState(currentLocation);

        Debug.Log("Switched to location: " + currentLocation);
    }

    public void SetOptimizationMode(bool value)
    {
        useLocationOptimization = value;
        ApplyLocationState(currentLocation);

        string modeName = useLocationOptimization
            ? "One active location"
            : "Two active locations";

        Debug.Log("Location mode: " + modeName);
    }

    private void ApplyLocationState(LocationId activeLocation)
    {
        if (locationA == null || locationB == null)
        {
            Debug.LogWarning("Locations are not assigned.", this);
            return;
        }

        if (!useLocationOptimization)
        {
            locationA.SetActive(true);
            locationB.SetActive(true);
            return;
        }

        locationA.SetActive(activeLocation == LocationId.LocationA);
        locationB.SetActive(activeLocation == LocationId.LocationB);
    }
}
