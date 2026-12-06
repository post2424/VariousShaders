using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.VFX;
using rand = UnityEngine.Random;

public class Scanner : MonoBehaviour
{
    [SerializeField] private LayerMask layerMask;
    [SerializeField] private PlayerInput playerInput;
    [SerializeField] private VisualEffect vfxPrefab;
    [SerializeField] private GameObject vfxContainer;
    [SerializeField] private Transform castPoint;
    [SerializeField] private float radius = 10f;
    [SerializeField] private float maxRadius = 10f;
    [SerializeField] private float minRadius = 1f;
    [SerializeField] private int pointsPerScan = 100;
    [SerializeField] private float range = 10f;
    [SerializeField] private int resolution = 16000;

    private InputAction fire;
    private InputAction changeRadius;
    private List<Vector3> positionsList = new();
    private List<VisualEffect> vfxList = new();
    private VisualEffect currentVFX;
    private Texture2D texture;
    private Color[] positions;
    private bool createNewVFX;
    private LineRenderer lineRenderer;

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
            for (int i = 0; i < pointsPerScan; i++) {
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
