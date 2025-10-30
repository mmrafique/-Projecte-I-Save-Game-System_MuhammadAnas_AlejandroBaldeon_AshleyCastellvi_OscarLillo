using System.Collections;
using System.Collections.Generic;
using UnityEngine;


/// <summary>
/// Base para objetos que pueden guardar/recuperar su estado.
/// </summary>
public abstract class SaveableObject : MonoBehaviour
{
    // Devuelve un objeto serializable con el estado actual
    public abstract object CaptureState();

    // Restaura el estado desde el objeto serializable
    public abstract void RestoreState(object state);
}