using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GaleriaUI : MonoBehaviour
{
    public GaleriaData galeriaData;       // ScriptableObject con todas las imágenes
    public GameObject prefabBotonImagen;  // Prefab del botón
    public Transform content;             // Contenedor (GridLayoutGroup o VerticalLayoutGroup)
    public TMP_Text descripcionText;      // Texto donde se mostrará la descripción

    private void Start()
    {
        foreach (var imgData in galeriaData.imagenes)
        {
            GameObject boton = Instantiate(prefabBotonImagen, content);
            ImagenButton script = boton.GetComponent<ImagenButton>();
            script.Setup(imgData, this);
        }
    }

    public void MostrarDescripcion(ImagenData data)
    {
        descripcionText.text = data.descripcion;
    }
}

