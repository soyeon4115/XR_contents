using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class AutoTiling : MonoBehaviour
{
    // 텍스처의 밀도를 조절 (숫자가 클수록 무늬가 촘촘)
    public float tileScale = 0.5f;

    // 만약 무늬가 이상하게 늘어나면 이걸 체크
    public bool isWall = false;

    void Update()
    {
        Renderer rend = GetComponent<Renderer>();

        if (rend != null)
        {
            float scaleX = transform.lossyScale.x;
            float scaleY = 0f;

            // 바닥이나 큐브 윗면이면 Z축을 사용, 서 있는 벽이면 Y축을 사용
            if (isWall)
                scaleY = transform.lossyScale.y;
            else
                scaleY = transform.lossyScale.z;

            // 계산된 크기를 Tiling 값에 적용
            Vector2 newTiling = new Vector2(scaleX * tileScale, scaleY * tileScale);

            // 에디터 모드일 때와 플레이 모드일 때를 구분해서 적용
            if (Application.isPlaying)
                rend.material.mainTextureScale = newTiling;
            else
                rend.sharedMaterial.mainTextureScale = newTiling;
        }
    }
}