using UnityEngine;

/// <summary>
/// Particles and sounds for one level: a burst and a blip when the ball switches colour, a zap when it dies,
/// a chime and sparkles at the goal. Particle systems are made in code, so the level builder stays simple.
/// </summary>
public class Fx : MonoBehaviour
{
    [SerializeField] ArtSet art;
    [SerializeField] Transform goal;

    PlayerController player;
    ParticleSystem bursts;
    AudioSource audioSource;

    public void Configure(ArtSet artSet, Transform goalTransform)
    {
        art = artSet;
        goal = goalTransform;
    }

    void Awake()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.playOnAwake = false;
        bursts = MakeBursts();
        if (goal != null) MakeGoalSparkles();
    }

    void Start()
    {
        player = LevelFlow.Current.Player;
        player.PolarityChanged += OnPolarityChanged;
        player.Died += OnDied;
        player.ReachedGoal += OnReachedGoal;
    }

    void OnDestroy()
    {
        if (player == null) return;
        player.PolarityChanged -= OnPolarityChanged;
        player.Died -= OnDied;
        player.ReachedGoal -= OnReachedGoal;
    }

    void OnPolarityChanged(Polarity polarity, bool byPlayer)
    {
        if (!byPlayer) return;
        Burst(player.transform.position, polarity.Colour(), 18, 3f, 0.35f);
        Play(art.switchSound, 0.6f);
    }

    void OnDied(Vector2 where, string cause)
    {
        Burst(where, player.Polarity.Colour(), 26, 5f, 0.6f);
        Burst(where, Palette.Hazard, 10, 3f, 0.5f);
        Play(art.deathSound, 0.5f);
    }

    void OnReachedGoal()
    {
        Burst(goal != null ? goal.position : player.transform.position, Palette.Goal, 40, 4f, 0.9f);
        LevelFlow level = LevelFlow.Current;
        Play(level != null && level.IsLastLevel ? art.winSound : art.goalSound, 0.7f);
    }

    void Play(AudioClip clip, float volume)
    {
        if (clip != null) audioSource.PlayOneShot(clip, volume);
    }

    void Burst(Vector2 at, Color colour, int count, float speed, float lifetime)
    {
        var emit = new ParticleSystem.EmitParams
        {
            position = at,
            startColor = colour,
            startLifetime = lifetime,
            applyShapeToPosition = true,
        };
        for (int i = 0; i < count; i++)
        {
            // Even spread around the circle, with a little randomness, so bursts look round.
            float angle = (i + Random.value * 0.6f) / count * Mathf.PI * 2f;
            emit.velocity = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * (speed * Random.Range(0.6f, 1f));
            emit.startSize = Random.Range(0.25f, 0.5f);
            bursts.Emit(emit, 1);
        }
    }

    ParticleSystem MakeBursts()
    {
        var system = NewSystem("Bursts", 400);
        var main = system.main;
        main.gravityModifier = 0.3f;
        var shrink = system.sizeOverLifetime;
        shrink.enabled = true;
        shrink.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));
        var drag = system.limitVelocityOverLifetime;
        drag.enabled = true;
        drag.drag = 3f;
        return system;
    }

    void MakeGoalSparkles()
    {
        var system = NewSystem("Goal sparkles", 60);
        system.transform.SetParent(goal, false);
        system.transform.localPosition = new Vector3(0f, -0.8f, 0f);
        var main = system.main;
        main.loop = true;
        main.startLifetime = 1.6f;
        main.startSpeed = 0.9f;
        main.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.3f);
        main.startColor = Palette.Goal;
        var emission = system.emission;
        emission.rateOverTime = 10f;
        var shape = system.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Box;
        shape.scale = new Vector3(0.8f, 0.1f, 0f);
        shape.rotation = new Vector3(-90f, 0f, 0f); // emit upwards
        var fade = system.colorOverLifetime;
        fade.enabled = true;
        var gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        fade.color = gradient;
        system.Play();
    }

    ParticleSystem NewSystem(string name, int maxParticles)
    {
        var holder = new GameObject(name);
        holder.transform.SetParent(transform, false);
        var system = holder.AddComponent<ParticleSystem>();
        system.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
        var main = system.main;
        main.playOnAwake = false;
        main.loop = false;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = maxParticles;
        var emission = system.emission;
        emission.rateOverTime = 0f;
        var shape = system.shape;
        shape.enabled = false;
        var renderer = holder.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial = art.glowParticle;
        renderer.sortingOrder = 10;
        return system;
    }
}
