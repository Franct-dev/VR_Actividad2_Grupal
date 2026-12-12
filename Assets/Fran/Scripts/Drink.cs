using UnityEngine;

public class Drink : Ingredient
{
    public new DrinkData Data;

    public void PlaceOnTray(Tray tray)
    {
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        transform.position = tray.DrinkPlacePoint.position;
        transform.rotation = Quaternion.Euler(0, 0, 0);
        transform.SetParent(tray.transform);
        LockPhysics();
    }
}
