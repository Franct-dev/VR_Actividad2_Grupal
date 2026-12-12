using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class RecipeObject : MonoBehaviour
{
    [SerializeField] private RecipeData ingredientData;

    public RecipeData Data => ingredientData;

    private Rigidbody rb;
    private XRGrabInteractable grabInteractable;
    private RigidbodyConstraints originalConstraints;

    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(HandleGrabbed);

        originalConstraints = rb.constraints;

        //empiezan activados en la escena para que hagan toda la historia del Start, así que se auto desactivan al inicio
        gameObject.SetActive(false);
    }

    private void HandleGrabbed(SelectEnterEventArgs args)
    {
        RestorePhysics();
    }

    void LockPhysics()
    {
        rb.constraints = RigidbodyConstraints.FreezeAll;
    }

    void RestorePhysics()
    {
        rb.constraints = originalConstraints;
    }

    public void PlaceOnDish(Dish dish)
    {
        //auto actívate payaso, que puedes hacerlo, no me seas mierdaseca
        gameObject.SetActive(true);
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = dish.PlacePoint.position;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        transform.SetParent(dish.transform);
        LockPhysics();
    }

    //lo "suelta" del plato porque lo ha cogido
    public void DetachFromDish()
    {
        transform.SetParent(null);
        RestorePhysics();
    }

    //lo quita del plato porque ya se ha completado un pedido
    public void RemoveFromDish()
    {
        DetachFromDish();
        gameObject.SetActive(false);
    }
}
