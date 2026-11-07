using UnityEngine;

public class Pinos : MonoBehaviour
{
    public GameObject PinosPrefab;

    public float distX = 1.2f;
    public float distZ = 1.2f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CrearFormacion();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void CrearFormacion(){

        int numeroFilas = 4;

        for(int fila = 0; fila < numeroFilas; fila++){

            int pinosFila = fila + 1;

            for(int columna = 0; columna < pinosFila; columna++){

                float x = (columna - (pinosFila - 1) / 2f) * distX;

                float z = fila * distZ;

                Vector3 pos = transform.position + new Vector3(x,0,z);

                Instantiate(PinosPrefab,pos,transform.rotation,transform);
            }
        }
    }
}
