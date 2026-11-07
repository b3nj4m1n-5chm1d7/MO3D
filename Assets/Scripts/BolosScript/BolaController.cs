using TreeEditor;
using UnityEngine;

public class BolaController : MonoBehaviour
{
    public float velocidad = 5f;

    public float fuerzaMax = 1000f;
    public float velCarga = 500f;

    private Rigidbody rb;
    private float fuerzaActual = 0f;
    private bool lanzada = false;

    public Transform barraFuerza;

    public BoxCollider piso;
    public SphereCollider colliderBola;

    private float limIzq;
    private float limDer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;

        Bounds limites = piso.bounds;

        float radio = colliderBola.bounds.extents.x;

        limIzq = limites.min.x + radio;
        limDer = limites.max.x - radio;
    }

    // Update is called once per frame
    void Update()
    {
        if (lanzada){
            return;
        }

        MoverBola();
        CargaFuerza();
    }

    public void MoverBola(){

        float move = Input.GetAxisRaw("Horizontal");

        Vector3 pos = transform.position;

        pos.x += move * velocidad * Time.deltaTime;

        pos.x = Mathf.Clamp(pos.x, limIzq, limDer);

        transform.position = pos;
    }

    public void CargaFuerza(){

        if (Input.GetKey(KeyCode.Space)){

            fuerzaActual += velCarga * Time.deltaTime;

            fuerzaActual = Mathf.Clamp(fuerzaActual,0, fuerzaMax);

            ActualizarIndicador();
        }

        if (Input.GetKeyUp(KeyCode.Space)){

            LanzarBola();
        }
    }

    public void ActualizarIndicador(){

        if(barraFuerza != null){

            float porcent = fuerzaActual / fuerzaMax;

            Vector3 escala = barraFuerza.localScale;

            escala.x = porcent;

            barraFuerza.localScale = escala;
        }
    }

    public void LanzarBola(){

        if(fuerzaActual <= 0){
            return;
        }

        lanzada = true;

        rb.isKinematic = false;

        rb.AddForce(Vector3.forward * fuerzaActual, ForceMode.Impulse);
    }

    public void ReiniciarBola(Vector3 posInicial){

        rb.isKinematic = true;

        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;

        rb.position = posInicial;
        rb.rotation = Quaternion.identity;

        transform.SetPositionAndRotation(posInicial,Quaternion.identity);

        fuerzaActual = 0;
        lanzada = false;

        ActualizarIndicador();

        Physics.SyncTransforms();
    }

    public bool EstaLanzada(){
        return lanzada;
    }
}
