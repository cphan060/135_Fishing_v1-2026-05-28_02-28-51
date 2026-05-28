using UnityEngine;

public class FishCatcher : MonoBehaviour
{
    public Transform rayOrigin;          // RightHandAnchor
    public LineRenderer laserLine;
    public GameObject aimPointer;

    public float catchDistance = 20f;
    public float catchCooldown = 0.3f;

    private float nextCatchTime = 0f;

    void Update()
    {
        UpdateLaser();

        if (Time.time < nextCatchTime)
            return;

        if (OVRInput.GetDown(OVRInput.Button.One) || Input.GetMouseButtonDown(0))
        {
            TryCatch();
        }
    }

    void UpdateLaser()
    {
        if (rayOrigin == null || laserLine == null)
            return;

        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
        RaycastHit hit;

        Vector3 endPoint = rayOrigin.position + rayOrigin.forward * catchDistance;

        if (Physics.Raycast(ray, out hit, catchDistance))
        {
            endPoint = hit.point;

            if (aimPointer != null)
            {
                aimPointer.SetActive(true);
                aimPointer.transform.position = hit.point;
            }
        }
        else
        {
            if (aimPointer != null)
                aimPointer.SetActive(false);
        }

        laserLine.SetPosition(0, rayOrigin.position);
        laserLine.SetPosition(1, endPoint);
    }

    void TryCatch()
    {
        if (rayOrigin == null)
            return;

        Ray ray = new Ray(rayOrigin.position, rayOrigin.forward);
        RaycastHit hit;

        if (Physics.Raycast(ray, out hit, catchDistance))
        {
            FishSwim fish = hit.collider.GetComponentInParent<FishSwim>();

            if (fish != null)
            {
                fish.CatchFish();
                nextCatchTime = Time.time + catchCooldown;
                return;
            }

            StartGameButton button = hit.collider.GetComponentInParent<StartGameButton>();

            if (button != null)
            {
                button.PressButton();
                nextCatchTime = Time.time + catchCooldown;
                return;
            }
        }
    }
}