using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class Ingredient : MonoBehaviour
{
    [SerializeField] private IngredientData ingredientData;

    public IngredientData Data => ingredientData;

    protected Rigidbody rb;
    protected XRGrabInteractable grabInteractable;

    protected RigidbodyConstraints originalConstraints;

    protected void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(HandleGrabbed);

        originalConstraints = rb.constraints;
    }

    public void PlaceOnDish(Dish dish)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = dish.PlacePoint.position;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        transform.SetParent(dish.transform);
        LockPhysics();
    }

    public void RemoveFromDish()
    {
        transform.SetParent(null);
        RestorePhysics();
    }

    protected void HandleGrabbed(SelectEnterEventArgs args)
    {
        RestorePhysics();
    }

    protected void LockPhysics()
    {
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    protected void RestorePhysics()
    {
        rb.constraints = originalConstraints;
    }
}
