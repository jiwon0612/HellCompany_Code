using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class Fire : MonoBehaviour
{
    private Rigidbody2D rb;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    public void Direct(Vector3 targetPos)
    {
        Vector3 direction = targetPos - transform.position;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle + 90);
    }

    Vector3[] poses;
    Vector3 endPoses;
    public void InitBullet(Vector3 start, Vector3 end, float duration)
    {
        poses = new Vector3[3];
        endPoses = end;

        poses[0] = start;
        poses[1] = start + (Vector3)Random.insideUnitCircle * Random.Range(10f, 6f);
        poses[2] = end;


        transform.position = poses[0];
        StartCoroutine(moveRoutine(duration));
    }
    IEnumerator moveRoutine(float duration)
    {
        float timer = 0f;

        while (timer < duration)
        {
            transform.position = cubicBezier(poses[0], poses[1], poses[2], timer / duration);
            timer += Time.deltaTime;
            yield return null;
        }

        Vector3 lastDir = (poses[2] - poses[1]).normalized;

        float straightSpeed = 24f;

        while (true)
        {
            transform.position += lastDir * straightSpeed * Time.deltaTime;
            yield return null;
        }
    }

    Vector3 cubicBezier(Vector3 a, Vector3 b, Vector3 c, float t)
    {
        var ab = Vector3.Lerp(a, b, t);
        var bc = Vector3.Lerp(b, c, t);

        var abbc = Vector3.Lerp(ab, bc, t);
        return abbc;
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            Destroy(gameObject);
        }
    }
}
