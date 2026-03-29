using UnityEngine;

public class Esfera : MonoBehaviour
{
    public Rigidbody rb;
    public float velocidad = 10.0f;
    public int contador = 0;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        rb.useGravity = true;
    }

    private void FixedUpdate()
    {
       float movimientoHorizontal = Input.GetAxis("Horizontal");
       float movimientoVertical = Input.GetAxis("Vertical");
        
        Vector3 direccion = new Vector3(movimientoHorizontal, 0.0f, movimientoVertical);

        if (direccion.magnitude > 1)
        {
            direccion = direccion.normalized;
        }

        Vector3 movimiento = new Vector3(movimientoHorizontal * velocidad, rb.linearVelocity.y, movimientoVertical * velocidad);

        // Debug.Log("Movimiento: " + movimiento.magnitude);

        rb.linearVelocity = movimiento;

        transform.Rotate(0, movimientoHorizontal * velocidad * Time.deltaTime, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        //solo detecta cuando entramos en la zona
        {
            contador++;
            Debug.Log("Trigger Collectible");
            Debug.Log("Contador: " + contador);
            Destroy(other.gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        //detecta cuando chocamos con el obstaculo
        if (collision.gameObject.CompareTag("Collectible"))
        {
            Debug.Log("Collision collectible");
            Destroy(collision.gameObject);
        }
    }
}
