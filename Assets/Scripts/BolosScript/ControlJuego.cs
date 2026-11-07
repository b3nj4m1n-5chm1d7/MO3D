using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ControlJuego : MonoBehaviour
{
    public BolaController bola;
    public Transform formaPinos;

    public float limiteFondo = -5f;

    private Vector3 posInicialBola;

    private List<Vector3> posicionesPinos = new List<Vector3>();
    private List<Quaternion> rotaPino = new List<Quaternion>();

    private List<Rigidbody> rigidbodiesPinos = new List<Rigidbody>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created

    IEnumerator Start(){
        posInicialBola = bola.transform.position;

        yield return null;

        GuardarPosicionPinos();

        ReiniciarJuego();
    }

    // Update is called once per frame
    void Update(){
        if (Input.GetKeyDown(KeyCode.R)){

            ReiniciarJuego();
        }

        if(bola.transform.position.z > limiteFondo){

            ReiniciarJuego();
        }
    }

    void GuardarPosicionPinos(){

        posicionesPinos.Clear();
        rotaPino.Clear();
        rigidbodiesPinos.Clear();

        foreach (Transform pino in formaPinos){

            Rigidbody rb = pino.GetComponent<Rigidbody>();

            if (rb == null){

                rb = pino.GetComponentInChildren<Rigidbody>();
            }

            posicionesPinos.Add(pino.position);
            rotaPino.Add(pino.rotation);
            rigidbodiesPinos.Add(rb);
        }
    }

    void ReiniciarJuego(){

        bola.ReiniciarBola(posInicialBola);

        for(int i = 0; i < rigidbodiesPinos.Count; i++){

            Rigidbody rb = rigidbodiesPinos[i];

            if (rb == null){
                continue;
            }

            rb.linearVelocity = Vector3.zero;
            rb.angularVelocity = Vector3.zero;

            rb.position = posicionesPinos[i];
            rb.rotation = rotaPino[i];
        }
    }
}
