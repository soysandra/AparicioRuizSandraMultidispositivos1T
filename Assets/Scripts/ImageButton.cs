using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ImagenButton : MonoBehaviour
{
    public Image imageUI; // referencia al componente Image del botón
    private ImagenData data;
    private GaleriaUI galeriaUI;

    public void Setup(ImagenData newData, GaleriaUI ui)
    {
        data = newData;
        galeriaUI = ui;
        imageUI.sprite = data.imagen;
    }

    public void OnClick()
    {
        galeriaUI.MostrarDescripcion(data);
    }
}
