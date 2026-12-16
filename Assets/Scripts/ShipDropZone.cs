using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class ShipDropZone : MonoBehaviour
{
    [SerializeField] private GameLoop gameLoop;

    [Header("Grid on the ship")]
    [SerializeField] private Transform gridStart;
    [SerializeField] private int boxesPerRow = 2;
    [SerializeField] private float columnSpacing = 2.4f;
    [SerializeField] private float rowSpacing = 1.5f;
    [SerializeField] private Vector3 boxRotation = new Vector3(-90f, 0f, 0f);

    private int boxesPlaced;

    private void OnTriggerStay(Collider other)
    {
        Pickupable box = other.GetComponent<Pickupable>();

        if (box == null || box.pickedUp || !box.enabled)
            return;

        PlaceOnShip(box);
        gameLoop.BoxDelivered();
    }

    private void PlaceOnShip(Pickupable box)
    {
        int column = boxesPlaced % boxesPerRow;
        int row = boxesPlaced / boxesPerRow;

        box.GetComponent<Rigidbody>().isKinematic = true;
        box.GetComponent<Collider>().enabled = false;
        box.enabled = false;

        box.transform.SetParent(gridStart);
        box.transform.localPosition = new Vector3(column * columnSpacing, 0f, row * rowSpacing);
        box.transform.localRotation = Quaternion.Euler(boxRotation);

        boxesPlaced++;
    }
}
