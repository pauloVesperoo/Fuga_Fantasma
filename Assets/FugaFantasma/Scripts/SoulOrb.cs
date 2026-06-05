using UnityEngine;

namespace FugaFantasma
{
    [RequireComponent(typeof(Collider2D))]
    public class SoulOrb : MonoBehaviour
    {
        private static Material particleMaterial;

        private bool collected;
        private ParticleSystem auraParticles;

        private void Awake()
        {
            Collider2D orbCollider = GetComponent<Collider2D>();
            orbCollider.isTrigger = true;
            EnsureAuraParticles();
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (collected || !other.TryGetComponent(out GhostPlayer _))
            {
                return;
            }

            collected = true;
            GameManager.Instance.AddScore();
            AudioManager.Instance?.PlayCollect();
            SpawnCollectParticles();
            gameObject.SetActive(false);
        }

        private void EnsureAuraParticles()
        {
            auraParticles = GetComponentInChildren<ParticleSystem>();

            if (auraParticles != null)
            {
                return;
            }

            GameObject particlesObject = new GameObject("ParticulasOrbe");
            particlesObject.transform.SetParent(transform, false);
            particlesObject.transform.localPosition = Vector3.zero;

            auraParticles = particlesObject.AddComponent<ParticleSystem>();
            ParticleSystemRenderer particlesRenderer = particlesObject.GetComponent<ParticleSystemRenderer>();
            ConfigureAuraParticles(auraParticles, particlesRenderer);
        }

        private static void ConfigureAuraParticles(ParticleSystem particles, ParticleSystemRenderer particlesRenderer)
        {
            ParticleSystem.MainModule main = particles.main;
            main.loop = true;
            main.playOnAwake = true;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.9f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.08f, 0.35f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.16f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.45f, 1f, 0.82f, 0.75f), new Color(0.92f, 1f, 1f, 0.95f));
            main.maxParticles = 45;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 18f;

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.72f;
            shape.radiusThickness = 0.15f;

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(new Color(0.72f, 1f, 0.92f), 0f),
                    new GradientColorKey(new Color(0.35f, 0.85f, 1f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(0f, 0f),
                    new GradientAlphaKey(0.85f, 0.2f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = gradient;

            ParticleSystem.VelocityOverLifetimeModule velocity = particles.velocityOverLifetime;
            velocity.enabled = true;
            velocity.space = ParticleSystemSimulationSpace.Local;
            velocity.x = new ParticleSystem.MinMaxCurve(-0.18f, 0.18f);
            velocity.y = new ParticleSystem.MinMaxCurve(0.08f, 0.32f);
            velocity.z = new ParticleSystem.MinMaxCurve(0f, 0f);

            particlesRenderer.sortingOrder = 1;
            particlesRenderer.sharedMaterial = GetParticleMaterial();
        }

        private void SpawnCollectParticles()
        {
            GameObject burstObject = new GameObject("ParticulasColetaOrbe");
            burstObject.transform.position = transform.position;

            ParticleSystem burstParticles = burstObject.AddComponent<ParticleSystem>();
            ParticleSystemRenderer burstRenderer = burstObject.GetComponent<ParticleSystemRenderer>();
            ConfigureCollectParticles(burstParticles, burstRenderer);
            burstParticles.Play();
            Destroy(burstObject, 1.2f);
        }

        private static void ConfigureCollectParticles(ParticleSystem particles, ParticleSystemRenderer particlesRenderer)
        {
            ParticleSystem.MainModule main = particles.main;
            main.loop = false;
            main.playOnAwake = false;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.startLifetime = new ParticleSystem.MinMaxCurve(0.35f, 0.7f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(1.1f, 2.2f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.08f, 0.18f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.45f, 1f, 0.82f, 0.9f), Color.white);
            main.maxParticles = 32;

            ParticleSystem.EmissionModule emission = particles.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 24) });

            ParticleSystem.ShapeModule shape = particles.shape;
            shape.shapeType = ParticleSystemShapeType.Circle;
            shape.radius = 0.12f;

            ParticleSystem.ColorOverLifetimeModule colorOverLifetime = particles.colorOverLifetime;
            colorOverLifetime.enabled = true;
            Gradient gradient = new Gradient();
            gradient.SetKeys(
                new[]
                {
                    new GradientColorKey(Color.white, 0f),
                    new GradientColorKey(new Color(0.45f, 1f, 0.82f), 1f)
                },
                new[]
                {
                    new GradientAlphaKey(1f, 0f),
                    new GradientAlphaKey(0f, 1f)
                });
            colorOverLifetime.color = gradient;

            particlesRenderer.sortingOrder = 2;
            particlesRenderer.sharedMaterial = GetParticleMaterial();
        }

        private static Material GetParticleMaterial()
        {
            if (particleMaterial == null)
            {
                particleMaterial = new Material(Shader.Find("Sprites/Default"));
            }

            return particleMaterial;
        }
    }
}
