using UnityEngine;

[CreateAssetMenu(fileName = "ImagenData", menuName = "Galeria/ImagenData")]
public class ImagenData : ScriptableObject
{
    public Sprite imagen;          // La imagen que se mostrará en la galería
    [TextArea] public string descripcion; // Texto descriptivo
}
