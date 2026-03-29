using UnityEngine;

public class GiroColindro : MonoBehaviour
{
    public float velocidadRotacion = 100f;

    void Update()
    {
        transform.Rotate(0, velocidadRotacion * Time.deltaTime, 0);
    }
}
