using UnityEngine;

public class Rotar : MonoBehaviour
{
    [Tooltip("Sensibilidad de la rotaciÃ³n")]
    public float velocidadRotacion = 0.3f;

    void Update()
    {
        // Solo rota si hay exactamente 1 dedo en pantalla
        if (Input.touchCount == 1)
        {
            Touch toque = Input.GetTouch(0);

            if (toque.phase == TouchPhase.Moved)
            {
                float rotacionY = -toque.deltaPosition.x * velocidadRotacion;
                transform.Rotate(0f, rotacionY, 0f, Space.Self);
            }
        }
    }
}