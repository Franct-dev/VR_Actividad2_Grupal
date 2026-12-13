using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public enum CookingPoint
{
    Raw, Cooked, Burned
}

public class Ingredient : MonoBehaviour
{
    [SerializeField] private IngredientData ingredientData;

    public CookingPoint cookingPoint;

    public IngredientData Data => ingredientData;

    protected Rigidbody rb;
    protected XRGrabInteractable grabInteractable;

    protected RigidbodyConstraints originalConstraints;

    protected Renderer rend;
    protected Material originalMat;

    protected void Start()
    {
        rb = GetComponent<Rigidbody>();
        grabInteractable = GetComponent<XRGrabInteractable>();

        grabInteractable.selectEntered.AddListener(HandleGrabbed);

        originalConstraints = rb.constraints;

        //si puede cocinarse, se guardan su renderer y el material original
        if(Data && Data.CanBeCooked() == true)
        {
            rend = GetComponentInChildren<Renderer>();
            originalMat = rend.sharedMaterial;
        }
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
        //si se puede cocinar, lo devuelve a estado Crudo
        if(Data && Data.CanBeCooked() == true)
        {
            RestoreCookingPoint();
        }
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

    //solo para ingredientes que se cocinan
    public void Cook()
    {
        cookingPoint = CookingPoint.Cooked;
        rend.material = Data.CookedMaterial;
    }

    void RestoreCookingPoint()
    {
        cookingPoint = CookingPoint.Raw;
        rend.material = originalMat;
    }

    public bool IsCooked()
    {
        return cookingPoint == CookingPoint.Cooked;
    }
}
