using UnityEngine;
using System;
using System.Collections;

public class TileInfo : MonoBehaviour
{
    public float fogRange;
    private LeaderMovement leaderManager;
    private Companion leader;
    private bool FoggedUp = false;
    public bool _foggedUp => FoggedUp;
    private bool MovedDown = false;
    private float FogMove = 3f;
    private Vector3 origPos;
    private Vector3 fogPos;
    private MeshRenderer mesh;
    void Start()
    {
        leaderManager = FindFirstObjectByType<LeaderMovement>();
        mesh = GetComponent<MeshRenderer>();
        leader = leaderManager.CurrentLeader;
        origPos = transform.position;
        fogPos = new Vector3(origPos.x, origPos.y - FogMove, origPos.z);
        UpdateFog();
        UpdateAlphaOneTime();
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

    private IEnumerator FogUp() //fog activate, alpha on tiles to be slightly visible but not
    {
        FoggedUp = true;
        float duration = 0.5f;
        float elapsedTime = 0f;
        Color startColor = mesh.material.color;
        Color targetColor = startColor;
        targetColor.a = 0f;

        while(elapsedTime < duration)
        {
            float progress = elapsedTime / duration;
            mesh.material.color = Color.Lerp(startColor, targetColor, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mesh.material.color = targetColor;
    }

    private IEnumerator FogDown()   //fog deactivate
    {
        FoggedUp = false;
        Vector3 startPosition = transform.position;
        float duration = 0.5f;
        float elapsedTime = 0f;
        Color startColor = mesh.material.color;
        Color targetColor = startColor;
        targetColor.a = 1f;

        while(elapsedTime < duration)
        {
            float progress = elapsedTime / duration;
            mesh.material.color = Color.Lerp(startColor, targetColor, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        mesh.material.color = targetColor;
    }
    
    private IEnumerator MoveDown()  //move DOWN for battle arena-locking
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
        MovedDown = true;
        transform.position = fogPos;
    }

    private IEnumerator MoveUp()    //move BACK UP for battle arena-locking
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

    private void UpdateAlphaOneTime()
    {
        TileSharing[] Seers = FindObjectsByType<TileSharing>(FindObjectsSortMode.None);
        foreach(TileSharing seer in Seers)
        {
            seer.UpdateAlpha();
        }
    }
}
