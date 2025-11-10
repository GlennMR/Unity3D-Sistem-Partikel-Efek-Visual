using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class ParticleController : MonoBehaviour
{
    private void Start()
    {
        ParticleSystem ps = GetComponent<ParticleSystem>();
        ConfigureParticleSystem(ps);
        ps.Play();
    }

    private void ConfigureParticleSystem(ParticleSystem ps)
    {
        // =========================
        // 1. MAIN MODULE
        // =========================
        var main = ps.main;
        main.duration = 5f;
        main.loop = true;
        main.startLifetime = 2f;
        main.startSpeed = 5f;
        main.startSize = 0.5f;
        main.startColor = Color.yellow;
        main.gravityModifier = 0.2f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;

        // =========================
        // 2. EMISSION MODULE
        // =========================
        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 30f;
        emission.SetBursts(new[]
        {
            new ParticleSystem.Burst(1.0f, 50),
            new ParticleSystem.Burst(3.0f, 30)
        });

        // =========================
        // 3. VELOCITY OVER LIFETIME
        // =========================
        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(0.5f);
        velocity.y = new ParticleSystem.MinMaxCurve(1.5f);
        velocity.z = new ParticleSystem.MinMaxCurve(0.0f);

        // =========================
        // 4. COLOR OVER LIFETIME (Fade Out)
        // =========================
        var color = ps.colorOverLifetime;
        color.enabled = true;

        var gradient = new Gradient();
        gradient.SetKeys(
            new GradientColorKey[]
            {
                new GradientColorKey(Color.red, 0.0f),
                new GradientColorKey(Color.yellow, 0.5f),
                new GradientColorKey(Color.white, 1.0f)
            },
            new GradientAlphaKey[]
            {
                new GradientAlphaKey(1.0f, 0.0f),  // Mulai: opacity penuh
                new GradientAlphaKey(0.0f, 1.0f)   // Akhir: transparan (fade out)
            }
        );
        color.color = gradient;

        // =========================
        // 5. SIZE OVER LIFETIME
        // =========================
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.separateAxes = false;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.EaseInOut(0f, 0.2f, 1f, 1f));

        // =========================
        // 6. ROTATION OVER LIFETIME
        // =========================
        var rotation = ps.rotationOverLifetime;
        rotation.enabled = true;
        rotation.separateAxes = false;
        rotation.z = 45f * Mathf.Deg2Rad; // Rotasi 45°/detik (radian)

        // =========================
        // 7. EXTERNAL FORCES
        // =========================
        var externalForces = ps.externalForces;
        externalForces.enabled = true;
        externalForces.multiplier = 1.2f;
    }
}
