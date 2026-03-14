using UnityEngine;
using System.Collections.Generic;
using TMPro;

public class yolkontrol : MonoBehaviour
{
    public GameObject yol;
    public GameObject araba;
    public float yenikonum;
    public float sınır;
    public float xalt;
    public float xüst;
    public float zalt;
    public float züst; 
    public GameObject eklenenyol;
    public GameObject engelaraba;
    public List<GameObject> araclar = new List<GameObject>();
    public int aracsayısı=0;
    public List<GameObject> yollar = new List<GameObject>();
    public int skor=0;
    public GameObject puanobje;
    public GameObject panelpuanobje;
    public GameObject puan;


  
    
    void engelekle()
    {
       for(int i=0;i<3;i++)
        {
        xalt=eklenenyol.transform.position.x-4;
        xüst=eklenenyol.transform.position.x+4;
        zalt=eklenenyol.transform.position.z-40;
        züst=eklenenyol.transform.position.z+40;
        float kontrolycap=5;
        float x=Random.Range(xalt,xüst);
        float z= Random.Range(zalt,züst);
        Vector3 yeniaraba=new Vector3(x,0,z);
        int engelmaskesi=LayerMask.GetMask("engelengel");
        if(!Physics.CheckSphere(yeniaraba,kontrolycap, engelmaskesi))
        {
        GameObject ENGEL=Instantiate(engelaraba,new Vector3(x,0,z),Quaternion.identity);
        araclar.Add(ENGEL);
        aracsayısı++;
        }
        else
        {
            i--;
        }
        }
    }
    
   
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        yenikonum = yol.transform.localScale.z*10;
        puanobje.GetComponent<TextMeshProUGUI>().text="Skor: " + skor;
       
    }

    // Update is called once per frame
    void Update()
    {
        if(araba.transform.position.z>= sınır)
        {
            eklenenyol=Instantiate(yol, new Vector3(0, 0, yenikonum), Quaternion.identity);
            yenikonum += yol.transform.localScale.z * 10;
            sınır += yol.transform.localScale.z * 10;
            yollar.Add(eklenenyol);
            if(aracsayısı<=6)
        {
            
           engelekle();
        }
        }
         if(yollar.Count>0)
        {
            GameObject silinecek=yollar[0];
            if(araba.transform.position.z - silinecek.transform.position.z > 60)
            {
                yollar.RemoveAt(0);
                Destroy(silinecek);
            }
        }
         for(int i =araclar.Count-1;i>=0;i--)
            {
                GameObject silinecek=araclar[i];
                if(araba.transform.position.z - silinecek.transform.position.z > 20)
                {
                araclar.RemoveAt(i);
                Destroy(silinecek);
                aracsayısı--;
                }
            }
           
            panelpuanobje.GetComponent<TextMeshProUGUI>().text="Skor: " + skor;
            puanobje.GetComponent<TextMeshProUGUI>().text="Skor: " + skor;

    }
}
