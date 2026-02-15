using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FloorScroller : MonoBehaviour
{
    readonly float areaSizeZ = 1.62f * 8;

    Vector3 basepos;
    StageCtrl stage;

    // Start is called before the first frame update
    void Start()
    {
        stage = StageCtrl.Instance;
        basepos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        var posz = Mathf.Round((stage.transform.position.z - basepos.z) / areaSizeZ);

        var nowpos = transform.position;
        nowpos.z = areaSizeZ * posz + basepos.z;
        transform.position = nowpos;
    }
}