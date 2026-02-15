using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCtrl : MonoBehaviour
{
    private ObjectPool bulletPool;

    private float shootInterval = 0;
    // Start is called before the first frame update
    void Start()
    {
        bulletPool = StageCtrl.Instance.playerBulletPool;
    }

    // Update is called once per frame
    void Update()
    {
        shootInterval -= Time.deltaTime;
    }
    public void Move(Vector3 _movevec)
    {
        transform.Translate(_movevec * 3 * Time.deltaTime);
        var nowpos = transform.localPosition;
        nowpos.x = Mathf.Clamp(nowpos.x, -2.5f, 2.5f);
        nowpos.z = Mathf.Clamp(nowpos.z, -4, 4);
        transform.localPosition = nowpos;
    }

    public void Shot()
    {
        if (shootInterval <= 0)
        {
            var obj = bulletPool.Launch(transform.position + Vector3.up * 0.2f, 0);
            if (obj != null) obj.GetComponent<BulletMoving>().speed = 10;
            shootInterval = 0.1f;
        }
    }


}
