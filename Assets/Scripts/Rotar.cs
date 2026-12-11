using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class Rotar : MonoBehaviour
{
    public float velocidadRotacion = 0.3f;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (Touch.activeTouches.Count == 1)
        {
            Touch toque = Touch.activeTouches[0];

            if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(toque.touchId))
                return;

            if (toque.phase == TouchPhase.Moved)
            {
                float rotacion = -toque.delta.x * velocidadRotacion;
                Vector3 ejeVertical = transform.parent != null ? transform.parent.up : Vector3.up;
                transform.Rotate(ejeVertical, rotacion, Space.World);
            }
        }
    }
}