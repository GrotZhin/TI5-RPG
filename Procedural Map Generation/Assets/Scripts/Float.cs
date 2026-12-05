using UnityEngine;

public class Float : MonoBehaviour
{
    public float amplitude = 0.2f;
    public float frequency = 1f;

    public float rotationAmount = 5f;
    public float rotationSpeed = 0.8f;
    public float objRotY;

    private Vector3 startPos;
    private Quaternion startRot;
    private float startTime;

    void Start()
    {
        startPos = transform.localPosition;
        startRot = transform.localRotation;
        startTime = Time.time;
    }

    void Update()
    {
        float t = Time.time - startTime;

        float y = Mathf.Sin(t * frequency) * amplitude;
        transform.localPosition = startPos + new Vector3(0, y, 0);

        float rotZ = Mathf.Sin(t * rotationSpeed) * rotationAmount;
        float rotX = Mathf.Cos(t * rotationSpeed * 0.7f) * rotationAmount;

        transform.localRotation = startRot * Quaternion.Euler(rotX, objRotY, rotZ);
    }
}