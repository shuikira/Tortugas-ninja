using UnityEngine;
using UnityEngine.EventSystems;

public class Rotar : MonoBehaviour
{
    public float velocidadRotacion = 0.3f;

    void Update()
    {
        if (Input.touchCount == 1)
        {
            Touch toque = Input.GetTouch(0);

            // Ignora el toque si el dedo está sobre un botón o panel del Canvas
            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(toque.fingerId))
                return;

            if (toque.phase == TouchPhase.Moved)
            {
                float rotacionY = -toque.deltaPosition.x * velocidadRotacion;
                transform.Rotate(0f, rotacionY, 0f, Space.Self);
            }
        }
    }
}