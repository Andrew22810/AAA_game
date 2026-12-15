using System.Collections.Generic;
using UnityEngine;

public class PickupDirectionMarker : MonoBehaviour
{
    [SerializeField]
    private Sprite markerIcon;

    public Sprite MarkerIcon => markerIcon;

    public static readonly List<PickupDirectionMarker> ActiveMarkers =
        new List<PickupDirectionMarker>();

    private void OnEnable()
    {
        if (!ActiveMarkers.Contains(this))
        {
            ActiveMarkers.Add(this);
        }
    }

    private void OnDisable()
    {
        ActiveMarkers.Remove(this);
    }
}