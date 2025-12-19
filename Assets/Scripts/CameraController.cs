using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] private Transform currentTarget;
    [SerializeField] private float smoothTime = 0.15f;
    [SerializeField] private float rotationSmoothTime = 5f;

    public float offSetZ = -20f;
    public float offSetY = 15f;
    [SerializeField] private Vector3 targetRotationEuler = new Vector3(45, 0, 0);

    // Yeni: Rotasyon takip edilsin mi?
    private bool followRotation = false;

    private Vector3 currentVelocity = Vector3.zero;

    void LateUpdate()
    {
        if (currentTarget == null) return;

        if (followRotation)
        {
            // 1. POZÝSYON: Gemiye tam sabitlenmiþ takip (Geride kalmayý engeller)
            Vector3 worldOffset = currentTarget.rotation * new Vector3(0, offSetY, offSetZ);
            // SmoothDamp yerine direkt pozisyonu setliyoruz veya smoothTime'ý çok küçültüyoruz
            transform.position = currentTarget.position + worldOffset;

            // 2. ROTASYON: Geminin dönüþünü takip et
            Quaternion lookRotation = Quaternion.Euler(targetRotationEuler.x, currentTarget.eulerAngles.y, 0);
            transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotationSmoothTime);
        }
        else
        {
            // Karakter takibi (Eski usul devam edebilir)
            Vector3 targetPosition = new Vector3(currentTarget.position.x, currentTarget.position.y + offSetY, currentTarget.position.z + offSetZ);
            transform.position = Vector3.SmoothDamp(transform.position, targetPosition, ref currentVelocity, smoothTime);

            Quaternion fixedRotation = Quaternion.Euler(targetRotationEuler.x, 0, 0);
            transform.rotation = Quaternion.Lerp(transform.rotation, fixedRotation, Time.deltaTime * rotationSmoothTime);
        }
    }

    // Parametrelere 'shouldRotate' ekledik
    public void ChangeTarget(Transform newTarget, float newZ, float newY, float newRotationX, bool shouldRotate)
    {
        currentTarget = newTarget;
        offSetZ = newZ;
        offSetY = newY;
        targetRotationEuler.x = newRotationX;
        followRotation = shouldRotate; // Rotasyon takibi aktif/pasif
        currentVelocity = Vector3.zero;
    }
}