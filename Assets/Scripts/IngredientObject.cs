using UnityEngine;
public enum IngredientKind
{
    PanBurguer,
    CarneBurguer,
}
public class IngredientObject : MonoBehaviour
{
    [Tooltip("Qué ingrediente es este objeto")]
    public IngredientKind type;

    [Tooltip("Con qué ingrediente se combina")]
    public IngredientKind combineWith;

    [Tooltip("Prefab que aparece al juntarlos")]
    public GameObject prefabResult;

    [Tooltip("Velocidad mínima del choque para combinar")]
    public float minSpeed = 0f;

    bool used;

    void OnCollisionEnter(Collision collision) {
        if (used || prefabResult == null) return;

        var other = collision.collider.GetComponentInParent<IngredientObject>();
        if (other == null || other.used) return;
        if (other.type != combineWith) return;
        if (collision.relativeVelocity.magnitude < minSpeed) return;

        // Marcamos los dos para que el other pan no cree una segunda hamburguesa
        used = true;
        other.used = true;

        Vector3 posicion = (transform.position + other.transform.position) * 0.5f;
        Instantiate(prefabResult, posicion, Quaternion.identity);

        // Destruir un objeto agarrado es seguro: XRI lo suelta automáticamente
        Destroy(other.gameObject);
        Destroy(gameObject);
    }
}
