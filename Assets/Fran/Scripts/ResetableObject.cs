using UnityEngine;

public class ResetableObject : MonoBehaviour
{
    private Vector3 originalPosition;
    private Quaternion originalRotation;

    private Rigidbody rb;

    private void Start()
    {
        originalPosition = transform.position;
        originalRotation = transform.rotation;
        //por si alguno lo lleva como objeto hijo
        rb = GetComponentInChildren<Rigidbody>();
    }

    public void ResetObject()
    {
        transform.position = originalPosition;
        transform.rotation = originalRotation;
        if(rb != null)
        {
            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;
        }
        //por si acaso se desactiva el objeto (como los ingredientes)
        gameObject.SetActive(true);
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.collider.CompareTag("ground"))
        {
            ResetObject();
        }
    }
}
