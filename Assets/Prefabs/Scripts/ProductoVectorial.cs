using UnityEngine;

public class ProductoVectorial : MonoBehaviour
{
    #region Variables
    public Transform objetivo;
    public float velocidad = 3f;
    public float velocidadGiro = 50f;
    #endregion

    void Update()
    {
        /* - - - - - - - - - - PUNTO 2 - - - - - - - - - -
        Implementar esta lógica en un script simple de patrullaje o de conducción de un vehículo.
        
        - - - - - - - - - DESARROLLO - - - - - - - - -
        Se implementó la lógica del producto vectorial utilizando Vector3.Cross(transform.forward, direccionDestino).y
        El signo de la componente Y del producto vectorial indica el sentido en el que el Player debe girar para
        orientarse respecto al objetivo.
        Si el resultado es positivo, gira a la izquierda; si es negativo, gira a la derecha. Luego, el Player avanza
        en la dirección en la que está orientado.
        */

        if (objetivo == null)
            return;

        Vector3 direccionDestino = (objetivo.position - transform.position).normalized;

        float cruz = Vector3.Cross(transform.forward, direccionDestino).y;

        if (cruz > 0)
        {
            Debug.Log("Girar a la izquierda");
        }
        else
        {
            Debug.Log("Girar a la derecha");
        }

        //El producto vectorial determina si el Player debe girar a la izquierda o a la derecha
        //para cambiar su dirección respecto del enemigo.
        if (cruz > 0)
        {
            transform.Rotate(Vector3.up, -velocidadGiro * Time.deltaTime);
        }
        else
        {
            transform.Rotate(Vector3.up, velocidadGiro * Time.deltaTime);
        }

        //Una vez orientado, el Player avanza en la dirección hacia la que está mirando.
        transform.Translate(Vector3.forward * velocidad * Time.deltaTime);
    }

    #region Dibujar Vectores
    void OnDrawGizmos()
    {
        if (objetivo == null)
            return;

        // Dirección hacia el objetivo
        Vector3 direccionDestino = (objetivo.position - transform.position).normalized;

        // Producto vectorial
        float cruz = Vector3.Cross(transform.forward, direccionDestino).y;

        // Vector de dirección del objeto (hacia donde mira)
        Gizmos.color = Color.blue;
        Gizmos.DrawRay(transform.position, transform.forward * 3f);

        // Vector hacia el objetivo
        Gizmos.color = Color.yellow;
        Gizmos.DrawRay(transform.position, direccionDestino * 3f);

        // Línea hasta el objetivo
        Gizmos.color = cruz > 0 ? Color.green : Color.red;
        Gizmos.DrawLine(transform.position, objetivo.position);
    }
    #endregion
}
