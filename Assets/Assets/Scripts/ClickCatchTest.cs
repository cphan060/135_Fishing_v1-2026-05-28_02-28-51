using UnityEngine;

public class ClickToCatchFish : MonoBehaviour
{
    void Update()
    {
        // A button on right controller
        if (OVRInput.GetDown(OVRInput.Button.One))
        {
            FishSwim fish = GetComponent<FishSwim>();

            if (fish != null)
            {
                fish.CatchFish();
            }
        }
    }
}