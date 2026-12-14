using System.Collections;
using UnityEngine;

public class LightningEffect : MonoBehaviour
{
    [Header("Lightning")]
    [SerializeField, Min(2)]
    private int segments = 8;

    [SerializeField, Min(0f)]
    private float jaggedness = 0.25f;

    [SerializeField, Min(0.01f)]
    private float lineWidth = 0.09f;

    [SerializeField, Min(0.01f)]
    private float duration = 1.5f;

    [Header("Branches")]
    [SerializeField, Range(0, 5)]
    private int branchCount = 3;

    [SerializeField, Min(0.01f)]
    private float branchLength = 0.35f;

    [Header("Colors")]
    [SerializeField]
    private Color outerColor = new Color(0.1f, 0.65f, 1f, 0.9f);

    [SerializeField]
    private Color innerColor = Color.white;

    [Header("Sparks")]
    [SerializeField, Min(1)]
    private int sparkCount = 12;

    private Coroutine _lifetimeCoroutine;

    public void Initialize(Vector3 start, Vector3 end)
    {
        transform.position = Vector3.zero;

        CreateLightningLine(
            "MainLightning",
            start,
            end,
            lineWidth,
            outerColor
        );

        CreateLightningLine(
            "InnerLightning",
            start,
            end,
            lineWidth * 0.35f,
            innerColor
        );

        CreateBranches(start, end);
        CreateSparks(end);

        _lifetimeCoroutine = StartCoroutine(DestroyAfterDuration());
    }

    private void CreateLightningLine(
        string objectName,
        Vector3 start,
        Vector3 end,
        float width,
        Color color
    )
    {
        GameObject lineObject = new GameObject(objectName);
        lineObject.transform.SetParent(transform, false);

        LineRenderer line = lineObject.AddComponent<LineRenderer>();

        line.positionCount = segments + 1;
        line.useWorldSpace = true;
        line.startWidth = width;
        line.endWidth = width * 0.5f;
        line.numCapVertices = 4;
        line.numCornerVertices = 4;
        line.sortingOrder = 20;

        line.material = new Material(
            Shader.Find("Sprites/Default")
        );

        line.startColor = color;
        line.endColor = color;

        Vector3 direction = end - start;
        Vector3 perpendicular = new Vector3(
            -direction.y,
            direction.x,
            0f
        ).normalized;

        line.SetPosition(0, start);

        for (int i = 1; i < segments; i++)
        {
            float t = (float)i / segments;

            Vector3 point = Vector3.Lerp(start, end, t);

            point += perpendicular *
                Random.Range(-jaggedness, jaggedness);

            line.SetPosition(i, point);
        }

        line.SetPosition(segments, end);
    }

    private void CreateBranches(Vector3 start, Vector3 end)
    {
        for (int i = 0; i < branchCount; i++)
        {
            float t = Random.Range(0.2f, 0.85f);

            Vector3 branchStart = Vector3.Lerp(start, end, t);

            Vector3 offset = new Vector3(
                Random.Range(-branchLength, branchLength),
                Random.Range(-branchLength, branchLength),
                0f
            );

            Vector3 branchEnd = branchStart + offset;

            CreateLightningLine(
                "LightningBranch",
                branchStart,
                branchEnd,
                lineWidth * 0.4f,
                outerColor
            );
        }
    }

    private void CreateSparks(Vector3 position)
    {
        GameObject sparkObject = new GameObject("LightningSparks");
        sparkObject.transform.position = position;
        sparkObject.transform.SetParent(transform, true);

        ParticleSystem particles =
            sparkObject.AddComponent<ParticleSystem>();

        particles.Stop(
            true,
            ParticleSystemStopBehavior.StopEmittingAndClear
        );

        var main = particles.main;
        main.playOnAwake = false;
        main.duration = duration;
        main.loop = false;
        main.startLifetime = 0.25f;
        main.startSpeed = 2f;
        main.startSize = 0.08f;
        main.startColor = innerColor;
        main.maxParticles = sparkCount;

        var emission = particles.emission;
        emission.rateOverTime = 0f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(0f, (short)sparkCount)
        });

        var shape = particles.shape;
        shape.shapeType = ParticleSystemShapeType.Sphere;
        shape.radius = 0.15f;

        particles.Play();
    }

    private IEnumerator DestroyAfterDuration()
    {
        yield return new WaitForSeconds(duration);
        Destroy(gameObject);
    }
}