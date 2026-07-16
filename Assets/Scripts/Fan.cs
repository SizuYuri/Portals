using UnityEngine;

public class RotatingObject : MonoBehaviour
{
    [SerializeField] private Vector3 rotationSpeed = new Vector3(0f, 0f, 180f);

    private void Update()
    {
        transform.Rotate(rotationSpeed * Time.deltaTime);
    }
}