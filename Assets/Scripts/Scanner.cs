using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;
using rand = UnityEngine.Random;
using Unity.Collections;

public class Scanner : MonoBehaviour
{
    [SerializeField] LayerMask layerMask;
    [SerializeField] PlayerInput playerInput;
    [SerializeField] VisualEffect vfxPrefab;
    [SerializeField] GameObject vfxContainer;
    [SerializeField] Transform castPoint;
    [SerializeField] float radius = 10f;
    [SerializeField] float maxRadius = 10f;
    [SerializeField] float minRadius = 1f;
    [SerializeField] int pointsPerScan = 100;
    [SerializeField] float range = 10f;
    [SerializeField] int resolution = 256;          // Capacity VFX Graphis >= resolution * resolution
    [SerializeField] float uploadInterval = 0.1f;   // kui tihti punktid GPU-sse lähevad

    InputAction fire;
    InputAction changeRadius;
    readonly List<VisualEffect> vfxList = new();
    VisualEffect currentVFX;
    Texture2D texture;
    LineRenderer lineRenderer;
    int count;
    bool dirty;
    float nextUpload;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fire = playerInput.actions["Fire"];
        changeRadius = playerInput.actions["Scroll"];
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 2;
        lineRenderer.enabled = false;
        CreateNewVFX();
    }

    // Update is called once per frame
    void Update()
    {
        ChangeRadius();
        Scan();
        UploadIfNeeded();
    }

    void ChangeRadius()
    {
        if (changeRadius.triggered)
        {
            radius = Mathf.Clamp(radius + changeRadius.ReadValue<float>() * Time.deltaTime, minRadius, maxRadius);
        }
    }


    void Scan()
    {
        if (!fire.IsPressed())
        {
            lineRenderer.enabled = false;
            return;
        }

        int capacity = resolution * resolution;
        Vector3 origin = transform.position;
        Vector3 lastHit = origin;
        bool anyHit = false;

        NativeArray<Color> raw = texture.GetRawTextureData<Color>();
        Vector3 vfxPos = currentVFX.transform.position;


        for (int i = 0; i < pointsPerScan; i++)
            {
                // Generating a random point
                Vector3 randPoint = Random.insideUnitSphere * radius + castPoint.position;

                // Calculate direction
                Vector3 direction = (randPoint - origin).normalized;

            // Raycasting
            if (!Physics.Raycast(origin, direction, out RaycastHit hit, range, layerMask))
                continue;

            Debug.DrawRay(transform.position, direction * hit.distance, Color.green);

            // add particle only when the limit is not reached
            if (count >= capacity)
            {
                UploadNow();
                CreateNewVFX();
                raw = texture.GetRawTextureData<Color>();
                vfxPos = currentVFX.transform.position;
            }

            Vector3 rel = hit.point - vfxPos;
            raw[count++] = new Color(rel.x, rel.y, rel.z, 1f);
            lastHit = hit.point;
            anyHit = true;
            dirty = true;
        }

        if (anyHit)
        {
            lineRenderer.enabled = true;
            lineRenderer.SetPosition(0, origin);
            lineRenderer.SetPosition(1, lastHit);
        }
    }

    void UploadIfNeeded()
    {
        if (dirty && Time.time >= nextUpload)
            UploadNow();
    }

    void UploadNow()
    {
        texture.Apply(false);
        currentVFX.SetTexture("PosTexture", texture);
        if (currentVFX.HasUInt("Count"))
            currentVFX.SetUInt("Count", (uint)count);
        currentVFX.Reinit();
        dirty = false;
        nextUpload = Time.time + uploadInterval;
    }

    void CreateNewVFX()
    {
        if (currentVFX != null)
            // add old VFX to list
            vfxList.Add(currentVFX);

        // creating new VFX
        currentVFX = Instantiate(vfxPrefab, transform.position, Quaternion.identity, vfxContainer.transform);
        currentVFX.SetUInt("Resolution", (uint)resolution);

        // texture
        texture = new Texture2D(resolution, resolution, TextureFormat.RGBAFloat, false)
        {
            filterMode = FilterMode.Point,
            wrapMode = TextureWrapMode.Clamp
        };

        count = 0;
        dirty = true;
        UploadNow();
    }
}