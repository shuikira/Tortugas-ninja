using UnityEngine;
using TMPro;

public class GestorInfoAR : MonoBehaviour
{
    [Header("Referencias de la UI")]
    public GameObject botonInfo;
    public TextMeshProUGUI textoBoton;
    public GameObject panelInfo;
    public TextMeshProUGUI textoTitulo;
    public TextMeshProUGUI textoDescripcion;

    private InfoModelo modeloActual;

    void Start()
    {
        if (botonInfo != null) botonInfo.SetActive(false);
        if (panelInfo != null) panelInfo.SetActive(false);
    }

    public void MostrarBoton(InfoModelo modelo, string titulo, string descripcion)
    {
        modeloActual = modelo;

        if (textoTitulo != null) textoTitulo.text = titulo;
        if (textoDescripcion != null) textoDescripcion.text = descripcion;

        if (botonInfo != null) botonInfo.SetActive(true);
        if (panelInfo != null) panelInfo.SetActive(false);
        ActualizarTextoBoton();
    }

    public void OcultarTodo(InfoModelo modelo)
    {
        // Solo oculta la UI si el target perdido es el mismo que se está mostrando
        if (modeloActual != modelo) return;

        modeloActual = null;
        if (botonInfo != null) botonInfo.SetActive(false);
        if (panelInfo != null) panelInfo.SetActive(false);
        ActualizarTextoBoton();
    }

    public void AlternarPanel()
    {
        if (panelInfo != null)
        {
            panelInfo.SetActive(!panelInfo.activeSelf);
            ActualizarTextoBoton();
        }
    }

    private void ActualizarTextoBoton()
    {
        if (textoBoton != null && panelInfo != null)
            textoBoton.text = panelInfo.activeSelf ? "Cerrar" : "Ver info";
    }
}