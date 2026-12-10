using UnityEngine;
using UnityEngine.EventSystems;

public class Escalar : MonoBehaviour
{
    public float escalaMinima = 0.2f;
    public float escalaMaxima = 3.0f;

    private float distanciaInicial;
    private Vector3 escalaInicial;

    void Update()
    {
        if (Input.touchCount == 2)
        {
            Touch toque0 = Input.GetTouch(0);
            Touch toque1 = Input.GetTouch(1);

            // Ignora el pellizco si alguno de los dedos está sobre el botón o el panel
            if (EventSystem.current != null &&
                (EventSystem.current.IsPointerOverGameObject(toque0.fingerId) ||
                 EventSystem.current.IsPointerOverGameObject(toque1.fingerId)))
                return;

            // Guardamos la referencia al apoyar el segundo dedo
            if (toque0.phase == TouchPhase.Began || toque1.phase == TouchPhase.Began)
            {
                distanciaInicial = Vector2.Distance(toque0.position, toque1.position);
                escalaInicial = transform.localScale;
            }
            else if (toque0.phase == TouchPhase.Moved || toque1.phase == TouchPhase.Moved)
            {
                float distanciaActual = Vector2.Distance(toque0.position, toque1.position);

                if (Mathf.Approximately(distanciaInicial, 0f)) return;

                float factor = distanciaActual / distanciaInicial;
                Vector3 nuevaEscala = escalaInicial * factor;

                // Aplicamos los límites a los tres ejes
                nuevaEscala.x = Mathf.Clamp(nuevaEscala.x, escalaMinima, escalaMaxima);
                nuevaEscala.y = Mathf.Clamp(nuevaEscala.y, escalaMinima, escalaMaxima);
                nuevaEscala.z = Mathf.Clamp(nuevaEscala.z, escalaMinima, escalaMaxima);

                transform.localScale = nuevaEscala;
            }
        }
    }
}