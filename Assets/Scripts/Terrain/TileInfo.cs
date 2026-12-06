using UnityEngine;
using System;
using System.Collections;

public class TileInfo : MonoBehaviour
{
    public float fogRange;
    private LeaderMovement leaderManager;
    private Companion leader;
    private bool FoggedUp = false;
    private float FogMove = 12f;
    private Vector3 origPos;
    private Vector3 fogPos;
    void Start()
    {
        leaderManager = FindFirstObjectByType<LeaderMovement>();
        leader = leaderManager.CurrentLeader;
        origPos = transform.position;
        fogPos = new Vector3(origPos.x, origPos.y - FogMove, origPos.z);
        UpdateFog();
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void UpdateFog()
    {
        float xDist = MathF.Abs(transform.position.x - leader.transform.position.x);
        float zDist = MathF.Abs(transform.position.z - leader.transform.position.z);
        if((xDist>fogRange || zDist >fogRange) && !FoggedUp)
        {
            StartCoroutine(FogUp());
        }
        else if((xDist <= fogRange && zDist <= fogRange) && FoggedUp)
        {
            StartCoroutine(FogDown());
        }
    }

    private IEnumerator FogUp()
    {
        Vector3 startPosition = transform.position;
        float duration = 0.5f;
        float elapsedTime = 0f;

        while(elapsedTime < duration)
        {
            float progress = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, fogPos, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        FoggedUp = true;
        transform.position = fogPos;
    }

    private IEnumerator FogDown()
    {
        Vector3 startPosition = transform.position;
        float duration = 0.5f;
        float elapsedTime = 0f;

        while(elapsedTime < duration)
        {
            float progress = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, origPos, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        FoggedUp = false;
        transform.position = origPos;
    }
}
