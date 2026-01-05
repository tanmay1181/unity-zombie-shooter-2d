using UnityEngine;

public class Shooter : MonoBehaviour
{
    public GameObject bulletPrefab;
    public Transform firePoint;
    SpriteRenderer sr;
    float firePointOffsetX = 2f;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void Shoot()
    {
        float facingDir = sr.flipX ? -1f : 1f;
        GameObject bullet =
            Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);

        Vector2 dir = new Vector2(facingDir, 0.1f);
        bullet.GetComponent<Bullet>().Init(dir);
    }

    public void UpdateFirePoint()
    {
        float dir = sr.flipX ? -1f : 1f;
        firePoint.localPosition = new Vector3(
            Mathf.Abs(firePointOffsetX) * dir,
            firePoint.localPosition.y,
            firePoint.localPosition.z
        );
    }

}