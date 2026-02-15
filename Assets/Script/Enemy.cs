using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [SerializeField] private int hitPoint = 1;
    private Material flashMaterial = null;

    private ObjectPool bulletpool;
    private ObjectPool explosionpool;

    // Start is called before the first frame update
    void Start()
    {
        flashMaterial = transform.GetComponentsInChildren<Renderer>()[0].material;
        flashMaterial.EnableKeyword("_EMISSION");

        bulletpool = StageCtrl.Instance.enemyBulletPool;
        explosionpool = StageCtrl.Instance.explosionPool;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void HideFromStage()
    {
        Destroy(gameObject);
    }
    private void OnTriggerEnter(Collider _other)
    {
        if (_other.CompareTag("PlayerBullet"))
        {
            var pool = _other.GetComponent<PoolContent>();
            pool.HideFromStage();
            hitPoint -= 1;
            if (hitPoint <= 0)
            {
                explosionpool.Launch(transform.position, 0).GetComponent<ExplosionParticle>().PlayParticle();
                HideFromStage();
            }
            else
            {
                StartCoroutine(FlashTimeWait());
            }
        }
    }

    private IEnumerator FlashTimeWait()
    {
        flashMaterial.SetColor("_EmissionColor", Color.red);
        yield return new WaitForSeconds(0.05f);
        flashMaterial.SetColor("_EmissionColor", Color.black);
    }

    public void Shot(EnemyBulletPattern _o)
    {
        var angleOffset = (_o.Count - 1) / 2.0f;
        float baseDirection = 0;
        if (_o.IsAimPlayer)
        {
            baseDirection = Vector3.SignedAngle(
                Vector3.forward,
                StageCtrl.Instance.playerObj.transform.localPosition - transform.localPosition,
                Vector3.up);
        }
        else
        {
            baseDirection = _o.Direction;
        }
        for (int i = 0; i < _o.Count; ++i)
        {
            var d = ((i - angleOffset) * _o.OpenAngle);
            var obj = bulletpool.Launch(transform.position + Vector3.up * 0.2f, d + baseDirection);
            if (obj != null) obj.GetComponent<BulletMoving>().speed = _o.Speed;
        }
    }
}
