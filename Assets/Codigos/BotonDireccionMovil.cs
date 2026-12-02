using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// Coloca este script en cada botón de dirección (Izquierda/Derecha) del Canvas.
/// A diferencia de OnClick() (que solo dispara al soltar), este detecta
/// "mantener presionado", que es lo que necesitas para mover al personaje
/// mientras el dedo sigue sobre el botón.
/// </summary>
public class BotonDireccionMovil : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [Tooltip("Arrastra aquí el GameObject de tu personaje (el que tiene ControladorPersonaje2D)")]
    [SerializeField] private ControladorPersonaje2D controlador;

    [Tooltip("1 para el botón de mover a la derecha, -1 para el de mover a la izquierda")]
    [SerializeField] private float direccion = 1f;

    public void OnPointerDown(PointerEventData eventData)
    {
        controlador.SetEntradaHorizontalMovil(direccion);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        controlador.SetEntradaHorizontalMovil(0f);
    }

    // Por seguridad: si el dedo se desliza fuera del botón sin soltar bien,
    // igual detenemos el movimiento para que no se quede "pegado".
    private void OnDisable()
    {
        if (controlador != null)
        {
            controlador.SetEntradaHorizontalMovil(0f);
        }
    }
}