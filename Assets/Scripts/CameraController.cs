using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform currentTarget;
    [SerializeField] private float smoothTime = 0.05f; // Titremeyi önlemek için düþük tutuldu
    [SerializeField] private float rotationSmoothSpeed = 5f;

    public float offSetZ = -20f;
    public float offSetY = 15f;
    [SerializeField] private Vector3 targetRotationEuler = new Vector3(45, 0, 0);

    private bool followRotation = false;
    private Vector3 currentVelocity = Vector3.zero;

    void LateUpdate()
    {
        if (currentTarget == null) return;

        Vector3 targetPos;
        Quaternion targetRot;

        if (followRotation)
        {
            // Gemi Takibi: Geminin rotasyonuna göre dünya ofseti hesapla
            Vector3 worldOffset = currentTarget.rotation * new Vector3(0, offSetY, offSetZ);
            targetPos = currentTarget.position + worldOffset;

            // Geminin Y dönüþünü baz alan bakýþ açýsý
            targetRot = Quaternion.Euler(targetRotationEuler.x, currentTarget.eulerAngles.y, 0);
        }
        else
        {
            // Karakter Takibi: Sabit dünya ofseti
            targetPos = currentTarget.position + new Vector3(0, offSetY, offSetZ);
            targetRot = Quaternion.Euler(targetRotationEuler.x, 0, 0);
        }

        // Pozisyon Takibi (SmoothDamp pürüzsüz takip saðlar)
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref currentVelocity, smoothTime);

        // Rotasyon Takibi
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * rotationSmoothSpeed);
    }

    public void ChangeTarget(Transform newTarget, float newZ, float newY, float newRotationX, bool shouldRotate)
    {
        currentTarget = newTarget;
        offSetZ = newZ;
        offSetY = newY;
        targetRotationEuler.x = newRotationX;
        followRotation = shouldRotate;
        currentVelocity = Vector3.zero;
    }
}