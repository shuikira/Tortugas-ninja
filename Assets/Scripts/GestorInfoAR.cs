using UnityEngine;
using TMPro;

public class GestorInfoAR : MonoBehaviour
{
    [Header("Referencias de la UI")]
    public GameObject botonInfo;
    public GameObject panelInfo;
    public TextMeshProUGUI textoTitulo;
    public TextMeshProUGUI textoDescripcion;

    void Start()
    {
        if (botonInfo != null) botonInfo.SetActive(false);
        if (panelInfo != null) panelInfo.SetActive(false);
    }

    public void MostrarBoton(string titulo, string descripcion)
    {
        if (textoTitulo != null) textoTitulo.text = titulo;
        if (textoDescripcion != null) textoDescripcion.text = descripcion;

        if (botonInfo != null) botonInfo.SetActive(true);
    }

    public void OcultarTodo()
    {
        if (botonInfo != null) botonInfo.SetActive(false);
        if (panelInfo != null) panelInfo.SetActive(false);
    }

    // Conecta esto al OnClick() del botón de Info (y al de Cerrar si quieres)
    public void AlternarPanel()
    {
        if (panelInfo != null)
            panelInfo.SetActive(!panelInfo.activeSelf);
    }
}