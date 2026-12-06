using UnityEngine;
using System;
using System.Collections;

public class TileInfo : MonoBehaviour
{
    public float fogRange;
    private LeaderMovement leaderManager;
    private Companion leader;
    private bool FoggedUp = false;
    private float FogMove = 20f;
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
        float seerCount = 0;
        if(MathF.Abs(transform.position.x - leader.transform.position.x) <= fogRange && 
            MathF.Abs(transform.position.z - leader.transform.position.z) <= fogRange){seerCount++;}
        foreach(Companion companion in leaderManager.CompanionList())
        {
            if(MathF.Abs(transform.position.x - companion.transform.position.x) <= fogRange && 
                MathF.Abs(transform.position.z - companion.transform.position.z) <= fogRange){seerCount++;}
        }
        if(seerCount<=0 && !FoggedUp)
        {
            StartCoroutine(FogUp());
        }
        else if(seerCount>0 && FoggedUp)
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
