using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using Touch = UnityEngine.InputSystem.EnhancedTouch.Touch;
using TouchPhase = UnityEngine.InputSystem.TouchPhase;

public class Escalar : MonoBehaviour
{
    [Tooltip("0.3 = puede encoger hasta un 30% de su tamaño original")]
    public float multiplicadorMinimo = 0.3f;

    [Tooltip("2.5 = puede crecer hasta 2.5 veces su tamaño original")]
    public float multiplicadorMaximo = 2.5f;

    private Vector3 escalaOriginal;
    private float distanciaInicial;
    private Vector3 escalaAlEmpezarGesto;
    private bool escalando;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void Start()
    {
        escalaOriginal = transform.localScale;
    }

    void Update()
    {
        if (Touch.activeTouches.Count == 2)
        {
            Touch toque0 = Touch.activeTouches[0];
            Touch toque1 = Touch.activeTouches[1];

            if (EventSystem.current != null &&
                (EventSystem.current.IsPointerOverGameObject(toque0.touchId) ||
                 EventSystem.current.IsPointerOverGameObject(toque1.touchId)))
                return;

            if (!escalando || toque0.phase == TouchPhase.Began || toque1.phase == TouchPhase.Began)
            {
                distanciaInicial = Vector2.Distance(toque0.screenPosition, toque1.screenPosition);
                escalaAlEmpezarGesto = transform.localScale;
                escalando = true;
            }
            else if (toque0.phase == TouchPhase.Moved || toque1.phase == TouchPhase.Moved)
            {
                float distanciaActual = Vector2.Distance(toque0.screenPosition, toque1.screenPosition);
                if (Mathf.Approximately(distanciaInicial, 0f) || Mathf.Approximately(escalaOriginal.x, 0f)) return;

                float factor = distanciaActual / distanciaInicial;
                Vector3 nuevaEscala = escalaAlEmpezarGesto * factor;

                float minX = escalaOriginal.x * multiplicadorMinimo;
                float maxX = escalaOriginal.x * multiplicadorMaximo;
                float factorFinal = Mathf.Clamp(nuevaEscala.x, minX, maxX) / escalaOriginal.x;

                transform.localScale = escalaOriginal * factorFinal;
            }
        }
        else
        {
            escalando = false;
        }
    }
}