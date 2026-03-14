using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ARAÇ : MonoBehaviour
{
    public GameObject tekerlek1;
    public GameObject tekerlek2;
    public GameObject tekerlek3;
    public GameObject tekerlek4;
    public GameObject menu;
    public Button pb;
    public float sure;
    public GameObject text;
    public GameObject süretext;
    public GameObject panelsüretext;
    public GameObject roket;
    public Transform roketkonum;
    public GameObject patlama;
    public float speed = 15.0f;
    public void roketat()
    {
        Instantiate(roket, roketkonum.position, roketkonum.rotation);
        
    }
    public void yenidenbaslat()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        menu.SetActive(false);
    }
    void OnTriggerEnter(Collider other)
    {
       
        if (other.gameObject.tag == "engel")
        {
            menu.SetActive(true);
            gameObject.SetActive(false);
            GameObject patlamax = Instantiate(patlama, transform.position, Quaternion.identity);
            Destroy(patlamax, 2f);

        }
        if (other.gameObject.tag == "duvar")
        {
            menu.SetActive(true);
            gameObject.SetActive(false);
             GameObject patlamax = Instantiate(patlama, transform.position, Quaternion.identity);
            Destroy(patlamax, 2f);
        }
    }

    void Start()
    {
        menu.SetActive(false);
         pb.GetComponent<Button>();

       pb.onClick.AddListener(yenidenbaslat);
       süretext.GetComponent<TextMeshProUGUI>().text="Süre: " + sure.ToString("F2") + " sn";
       panelsüretext.GetComponent<TextMeshProUGUI>().text="Süre: " + sure.ToString("F2") + " sn";
    }

    // Update is called once per frame
    void Update()
    {
        text.GetComponent<TextMeshProUGUI>().text = "Süre: " + sure.ToString("F2") + " sn";
        float move = Input.GetAxis("Vertical") * Time.deltaTime * speed;
        sure+=Time.deltaTime;
        float turn = Input.GetAxis("Horizontal") * Time.deltaTime * 100.0f;
        transform.Translate(0, 0, move);
        if(move!=0)
{
           transform.Rotate(0, turn, 0);
           tekerlek1.transform.Rotate(move * 20, 0, 0);
           tekerlek2.transform.Rotate(move * 20, 0, 0);
           tekerlek3.transform.Rotate(move * 20, 0, 0);
           tekerlek4.transform.Rotate(move * 20, 0, 0);
        }
        if (Input.GetKeyDown(KeyCode.Space))
        {
            speed=2*speed;
        }
        if (Input.GetKeyUp(KeyCode.Space))
        {
            speed=speed/2;
        }
        süretext.GetComponent<TextMeshProUGUI>().text="Süre: " + sure.ToString("F2") + " sn";
        panelsüretext.GetComponent<TextMeshProUGUI>().text="Süre: " + sure.ToString("F2") + " sn";
        if(Input.GetKeyDown(KeyCode.E))
        {
            roketat();
        }
        
    }
    
    void LateUpdate()
    {
        Camera.main.transform.position = new Vector3(transform.position.x, transform.position.y + 3, transform.position.z - 8);
        Camera.main.transform.LookAt(transform);
    }
}
