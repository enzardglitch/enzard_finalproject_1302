using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Angel : MonoBehaviour
{

    [SerializeField]
    GameObject face;
    [SerializeField]
    GameObject explosionObject;
    ParticleSystem explosion;
    public GameObject target;

    bool alive = true;

    public float erraticMultiplier = 1f;
    float erratic = 0;
    float erraticSpeed = 0.025f;
    float directionX = 0;
    float directionY = 0;
    float elevation = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        elevation = Random.Range(10, 40);
        explosion = explosionObject.GetComponent<ParticleSystem>();
    }

    void UpdateMomentum()
    {
        erratic += Time.deltaTime * erraticSpeed;
        if (erratic > 1) { erratic = 0; }

        if (Mathf.Abs(directionY) > 200f)
        {
            directionY = 0;
        }
        if (Mathf.Abs(directionX) > 200f)
        {
            directionX = 0;
        }
    }

    void Move()
    {
        Vector3 toTarget = transform.position - target.transform.position;

        float horizontalDistance = new Vector3(toTarget.x, 0f, toTarget.z).magnitude;
        float verticalDistance = toTarget.y;

        float pitchAngle = Mathf.Atan2(verticalDistance, horizontalDistance) * Mathf.Rad2Deg;

        directionX += (float)Random.Range(-20, 21) / 2 * erratic * erraticMultiplier;
        directionY += (float)Random.Range(15 - pitchAngle, elevation) / 2 * erratic * erraticMultiplier;

        face.transform.rotation = Camera.main.transform.rotation;
        transform.LookAt(target.transform);
        Vector3 randomX = transform.right * directionX;
        Vector3 randomY = transform.up * directionY;
        Vector3 randomZ = transform.forward * (float)Random.Range(0, 5) * 30;

        transform.position += (randomX + randomY + randomZ) * Time.deltaTime;
        if (transform.position.y < 5) { directionY = 0;  transform.position += new Vector3(0, 5, 0); }
    }
    void AttemptKill()
    {
        if (Vector3.Distance(target.transform.position, transform.position) < 10)
        {
            GameManager.instance.GameOver();
        }
    }

    public void Die()
    {
        if (alive == false) { return; }
        alive = false;
        explosion.Emit(100);
        face.SetActive(false);
        Destroy(gameObject, 5);
    }
    void Update()
    {
        if (alive == false) { return; }
        UpdateMomentum();
        Move();
        AttemptKill();


    }
}
