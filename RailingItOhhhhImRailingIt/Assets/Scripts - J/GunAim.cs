using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GunAim : MonoBehaviour
{
    public Transform mouseTarget;   // Assign the empty object here
    public float planeDistance = 10f; // How far from the camera the target will be placed

    void Start()
    {
        // Confine the cursor to the game window
        Cursor.lockState = CursorLockMode.Confined;
    }

    void Update()
    {
        // Get the mouse position in screen space
        Vector3 mousePos = Input.mousePosition;

        // Convert mouse position to world position at a set distance from the camera
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(new Vector3(mousePos.x, mousePos.y, planeDistance));

        // Move the target object to follow the mouse position in world space
        if (mouseTarget != null)
        {
            mouseTarget.position = worldPos;
        }

        // Rotate this object to look at the target
        transform.LookAt(mouseTarget);
    }
}

/*using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GunAim : MonoBehaviour
{
    public float moveSpeed = 5f; // Speed at which the gun moves toward the cursor

    void Update()
    {
        // Get the position of the mouse cursor in screen space
        Vector3 mousePos = Input.mousePosition;

        // Get the screen-to-world ray
        Ray ray = Camera.main.ScreenPointToRay(mousePos);

        //Vector3 screenPosition = Camera.main.WorldToViewportPoint(target.position);
        float screen = Screen.width;
        
        // Calculate the aiming direction
        Vector3 direction = ray.direction;

        if(mousePos.x <= screen && mousePos.x >= 0)
        {
            // Rotate the gun to point in the direction of the mouse cursor
            transform.rotation = Quaternion.LookRotation(direction);
        }

    }
}*/
