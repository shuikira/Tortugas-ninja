using UnityEngine;

public class InfoModelo : MonoBehaviour
{
    [Header("Información de este modelo")]
    public string titulo;

    [TextArea(3, 6)]
    public string descripcion;

    [Header("Referencia al Canvas")]
    public GestorInfoAR gestorInfo;

    // Conectar al evento OnTargetFound() de Vuforia
    public void AlEncontrarTarget()
    {
        if (gestorInfo != null)
            gestorInfo.MostrarBoton(titulo, descripcion);
    }

    // Conectar al evento OnTargetLost() de Vuforia
    public void AlPerderTarget()
    {
        if (gestorInfo != null)
            gestorInfo.OcultarTodo();
    }
}