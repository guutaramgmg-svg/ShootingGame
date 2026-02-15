using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletMoving : MonoBehaviour
{
    public float speed;
    PoolContent poolcontent;

    // Start is called before the first frame update
    void Start()
    {
        poolcontent = transform.GetComponent<PoolContent>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(transform.up * speed * Time.deltaTime);

        Vector2 pos = transform.localPosition;
        if (Mathf.Abs(pos.x) > 5f || Mathf.Abs(pos.y) > 5f)
        {
            poolcontent.HideFromStage();
        }
    }
}