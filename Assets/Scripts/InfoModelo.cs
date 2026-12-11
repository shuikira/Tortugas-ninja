using UnityEngine;

public class InfoModelo : MonoBehaviour
{
    [Header("Información de este modelo")]
    public string titulo;

    [TextArea(3, 6)]
    public string descripcion;

    [Header("Referencia al Canvas")]
    public GestorInfoAR gestorInfo;

    public void AlEncontrarTarget()
    {
        if (gestorInfo != null)
            gestorInfo.MostrarBoton(this, titulo, descripcion);
    }

    public void AlPerderTarget()
    {
        if (gestorInfo != null)
            gestorInfo.OcultarTodo(this);
    }
}