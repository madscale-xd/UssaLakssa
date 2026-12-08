using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;
using System.Collections.Generic;
using MyGrid.Code;
using System;
using Unity.VisualScripting;

public class TileSharing : MonoBehaviour
{
    private TileController currentTile;
    public TileController CurrentTile => currentTile;   //getter
    private TileController previousTile;
    public TileController PreviousTile => previousTile;   //getter
    private TileSharing[] TileSharers;
    private SpriteRenderer sprite;

    void Start()
    {
        sprite = transform.Find("SpriteHolder").GetComponent<SpriteRenderer>();
        RandomizeLocation();
        transform.position = currentTile.transform.position + Vector3.up * 1.25f;
        FindTileSharers();
        UpdateAlpha();
    }

    void Update()
    {
    }
    private void FindTileSharers()
    {
        TileSharers = FindObjectsByType<TileSharing>(FindObjectsSortMode.None);
    }
    public void TryTileShare()
    {
        Vector3 tileCenter = currentTile.transform.position;
        float radius = 0.25f;
        List<TileSharing> sharers = TileOccupancy();
        if(sharers.Count > 1)
        {
            int sharerCount = 0;
            foreach(TileSharing unit in sharers)
            {
                float angle = (360f / sharers.Count) * sharerCount;
                float angleRad = angle * Mathf.Deg2Rad;

                float sharedX = tileCenter.x + radius * Mathf.Cos(angleRad);
                float sharedZ = tileCenter.z + radius * Mathf.Sin(angleRad);

                Vector3 formationPosition = new Vector3(sharedX, unit.transform.position.y, sharedZ);

                unit.StartCoroutine(unit.RepositionUnit(0.25f, formationPosition));
                sharerCount++;
                Debug.Log(unit.name + " -> " + formationPosition);
            }
        }
    }
    public void UpdateTile(TileController newTile)
    {
        previousTile = currentTile;
        currentTile = newTile;
    }
    private IEnumerator RepositionUnit(float duration, Vector3 targetPosition)
    {
        Vector3 startPosition = transform.position;
        float elapsedTime = 0f;

        while(elapsedTime < duration)
        {
            float progress = elapsedTime / duration;
            transform.position = Vector3.Lerp(startPosition, targetPosition, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.position = targetPosition;
    }
    public List<TileSharing> TileOccupancy()
    {
        List<TileSharing> sharers = new List<TileSharing>();
        foreach(TileSharing unit in TileSharers)
        {
            if(unit.currentTile == currentTile)
            {
               sharers.Add(unit);
            }
        }
        return sharers;
    }
    public Companion CompanionCall()
    {
        return GetComponent<Companion>();
    }
    public void UpdateAlpha()
    {
        if(currentTile.GameObject().GetComponent<TileInfo>()._foggedUp == true)
        {
            StartCoroutine(SetAlpha(0));
        }
        else
        {
            StartCoroutine(SetAlpha(1));
        }
    }
    public IEnumerator SetAlpha(float alpha)
    {
        Color startColor = sprite.color;
        Color targetColor = startColor;
        targetColor.a = Mathf.Clamp01(alpha);

        float duration = 0.5f;
        float elapsedTime = 0f;

        while(elapsedTime < duration)
        {
            float progress = elapsedTime / duration;
            sprite.color = Color.Lerp(startColor, targetColor, progress);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        sprite.color = targetColor;
    }
    public void RandomizeLocation()
    {
        List<TileController> tiles = GridManager.Instance.Tiles;
        currentTile = tiles[UnityEngine.Random.Range(0,tiles.Count)];
    }
}