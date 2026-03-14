using UnityEngine;

public class roket : MonoBehaviour
{
    GameObject objx;
    public GameObject patlama;
    yolkontrol yolkontrolscript;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        objx = GameObject.Find("yolkontrol");
        yolkontrolscript = objx.GetComponent<yolkontrol>();
        

        
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.up * Time.deltaTime * 50);
        
    }
     void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag=="engel")
        {
            Destroy(other.gameObject);
            Destroy(gameObject);
            yolkontrolscript.araclar.Remove(other.gameObject);
            yolkontrolscript.skor+=10;
            GameObject patlamax = Instantiate(patlama, transform.position, Quaternion.identity);
            Destroy(patlamax, 2f);
            yolkontrolscript.aracsayısı--;

            
        }
        if(other.gameObject.tag=="duvar")
        {
            Destroy(gameObject);
            GameObject patlamax = Instantiate(patlama, transform.position, Quaternion.identity);
            Destroy(patlamax, 2f);
        }
    }
}
