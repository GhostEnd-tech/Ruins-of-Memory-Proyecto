using UnityEngine;
using UnityEngine.EventSystems;

public class EfectoBoton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public float tamañoNormal = 1f;
    public float tamañoGrande = 1.2f;

    // Cuando el mouse entra encima del botón
    public void OnPointerEnter(PointerEventData eventData)
    {
        transform.localScale = new Vector3(tamañoGrande, tamañoGrande, 1f);
    }

    // Cuando el mouse sale del botón
    public void OnPointerExit(PointerEventData eventData)
    {
        transform.localScale = new Vector3(tamañoNormal, tamañoNormal, 1f);
    }
}