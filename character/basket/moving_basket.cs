using UnityEngine;
using UnityEngine.InputSystem;


public class moving_basket : MonoBehaviour
{
    public AudioClip appleSE;
    public AudioClip bombSE;
    AudioSource aud;
    GameObject director;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Application.targetFrameRate = 60;
        this.aud = GetComponent<AudioSource>();
        this.director = GameObject.Find("GameDirector");
    }
    
    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("apple"))
        {
            this.aud.PlayOneShot(appleSE);
            this.director.GetComponent<GameDirector>().getApple();

        }
        else
        {
            this.aud.PlayOneShot(bombSE);
            this.director.GetComponent<GameDirector>().getBomb();
        }

        Destroy(other.gameObject);


    }
    // Update is called once per frame
    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(
            Mouse.current.position.ReadValue()
        );

        Plane plane = new Plane(Vector3.up, new Vector3(0, 0, 0));

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 point = ray.GetPoint(distance);

            float x = Mathf.Round(point.x);
            float z = Mathf.Round(point.z);

            // ­­¨î²¾°Ê½d³ò
            x = Mathf.Clamp(x, -1, 1);
            z = Mathf.Clamp(z, -1, 1);

            transform.position = new Vector3(x, 0.5f, z);
        }
    }
}
