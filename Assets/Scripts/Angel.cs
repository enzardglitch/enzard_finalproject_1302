using TMPro;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Angel : MonoBehaviour
{

    [SerializeField]
    GameObject face;
    [SerializeField]
    GameObject target;

    float erraticMultiplier = 0.1f;
    float erratic = 0;
    float erraticSpeed = 0.025f;
    float directionX = 0;
    float directionY = 0;
    float elevation = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        elevation = Random.Range(10, 40);
    }

    // Update is called once per frame
    void Update()
    {
        erratic += Time.deltaTime*erraticSpeed;  
        if (erratic > 1) { erratic = 0; }
        if (Mathf.Abs(directionY) > 1f)
        {
            directionY = 0;
        }
        if (Mathf.Abs(directionX)>2f)
        {
            directionX = 0;
        }


        Vector3 toTarget = transform.position - target.transform.position;

        float horizontalDistance = new Vector3(toTarget.x, 0f, toTarget.z).magnitude;
        float verticalDistance = toTarget.y;

        float pitchAngle = Mathf.Atan2(verticalDistance, horizontalDistance) * Mathf.Rad2Deg;

        directionX += (float)Random.Range(-20, 21)/200* erratic*erraticMultiplier;
        directionY += (float)Random.Range(15-pitchAngle, elevation) / 200* erratic * erraticMultiplier;

        face.transform.rotation = Camera.main.transform.rotation;
        transform.LookAt(target.transform);
        Vector3 randomX = transform.right * directionX;
        Vector3 randomY = transform.up * directionY;
        Vector3 randomZ = transform.forward * (float)Random.Range(0, 5) / 10;

        transform.position += (randomX+randomY+randomZ);

        if (Vector3.Distance(target.transform.position, transform.position) < 10)
        {
            print("AAAAAAAAA");
            GameManager.instance.GameOver();
        }
    }
}
