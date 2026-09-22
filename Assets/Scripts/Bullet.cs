using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField]
    TrailRenderer trail;
    [SerializeField]
    GameObject glow;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Destroy(gameObject, 5);
    }

    void OnCollisionEnter(Collision collision)
    {
        Angel angel = collision.gameObject.GetComponent<Angel>();
        if (angel != null)
        {
            angel.Die();
        }
        Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        float size = Vector3.Distance(transform.position, Camera.main.transform.position) / 150;
        trail.startWidth = size;
        trail.endWidth = size/5;
        float size2 = Vector3.Distance(transform.position, Camera.main.transform.position) / 70;
        glow.transform.localScale = new Vector3(size2, size2, size2);
    }
}
