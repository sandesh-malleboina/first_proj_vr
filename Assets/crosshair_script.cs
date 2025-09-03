using UnityEngine;

public class crosshair_script : MonoBehaviour
{
    public Transform cam;
    public Transform other_crosshair;
    bool interacted = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 target = cam.position + cam.forward * 2;
        transform.position = target;
        transform.LookAt(cam.position);

        other_crosshair.position = target;
        other_crosshair.LookAt(cam.position);
        other_crosshair.Rotate(0,0, -cam.rotation.eulerAngles.z * 2);

        float angle = Quaternion.Angle(transform.rotation, other_crosshair.rotation);
        //Debug.Log(angle);

        if(angle < 5 && !interacted)
        {
            interacted = true;
            RaycastHit hit;
             
            if (Physics.Raycast(cam.position, cam.forward, out hit, 10000))
            {
                hit.transform.gameObject.SendMessage("Dissapear");
                Debug.Log("touched object");
            }
            Debug.Log("clicked");

        }
        if(angle > 10)
        {
            interacted=false;
        }

    }
}
