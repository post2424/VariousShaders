using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;
using rand = UnityEngine.Random;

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
    [SerializeField] int resolution = 16000;

    InputAction fire;
    InputAction changeRadius;
    List<Vector3> positionsList = new();
    List<VisualEffect> vfxList = new();
    VisualEffect currentVFX;
    Texture2D texture;
    Color[] positions;
    bool createNewVFX;
    LineRenderer lineRenderer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fire = playerInput.actions["Fire"];
        changeRadius = playerInput.actions["Scroll"];
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.enabled = false;
        createNewVFX = true;
        CreateNewVFX();
        ApplyPositions();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        Scan();
        ChangeRadius();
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
        if (fire.IsPressed())
        {
            for (int i = 0; i < pointsPerScan; i++)
            {
                // Generating a random point
                Vector3 randPoint = Random.insideUnitSphere * radius;
                randPoint += castPoint.position;

                // Calculate direction
                Vector3 direction = (randPoint - transform.position).normalized;

                // Raycasting
                if (Physics.Raycast(transform.position, direction, out RaycastHit hit, range, layerMask))
                {
                    Debug.DrawRay(transform.position, direction * hit.distance, Color.green);

                    // add particle only when the limit is not reached
                    if (positionsList.Count < resolution * resolution)
                    {
                        positionsList.Add(hit.point);
                        lineRenderer.enabled = true;
                        lineRenderer.SetPositions(new[]
                        {
                            transform.position,
                            hit.point
                        });
                    }
                    else
                    {
                        createNewVFX = true;
                        CreateNewVFX();
                        break;
                    }
                }
            }

            ApplyPositions();
        }
        else
        {
            lineRenderer.enabled = false;
        }
    }

    void CreateNewVFX()
    {
        if (createNewVFX == false) return;

        // add old VFX to list
        vfxList.Add(currentVFX);

        // creating new VFX
        currentVFX = Instantiate(vfxPrefab, transform.position, Quaternion.identity, vfxContainer.transform);
        currentVFX.SetUInt("Resolution", (uint)resolution);

        // texture
        texture = new Texture2D(resolution, resolution, TextureFormat.RGBAFloat, false);

        // color array for positions
        positions = new Color[resolution * resolution];

        positionsList.Clear();

        createNewVFX = false;
    }

    void ApplyPositions()
    {
        Vector3[] pos = positionsList.ToArray();

        Vector3 vfxPos = currentVFX.transform.position;
        Vector3 transformPos = transform.position;

        for (int i = 0; i < texture.width * texture.height; i++)
        {
            Color data;

            if (i < pos.Length - 1)
            {
                data = new Color(pos[i].x - vfxPos.x, pos[i].y - vfxPos.y, pos[i].z - vfxPos.z, 1);
            }
            else
            {
                data = new Color(0, 0, 0);
            }

            positions[i] = data;
        }

        texture.SetPixels(positions);
        texture.Apply();

        currentVFX.SetTexture("PosTexture", texture);
        currentVFX.Reinit();
    }
}