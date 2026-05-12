using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR;

public class DirtEraser : MonoBehaviour
{
    public RenderTexture maskTexture;
    private Texture2D generatedBrush;
    public float brushSize = 0.5f;

    [Header("VR Setup")]
    public Transform[] cleaningTools;
    public float wipeDistance = 0.2f;

    [Range(0, 1)]
    public float amplitude = 0.5f;
    public float duration = 0.1f;

    private float lastHapticTime = 0f;

    // NEU: Variable für den Sound
    private AudioSource scrubSound;

    void Start()
    {
        // NEU: Wir holen uns die AudioSource, die wir gerade im Inspector hinzugefügt haben
        scrubSound = GetComponent<AudioSource>();

        generatedBrush = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        Color clearWhite = new Color(1, 1, 1, 0);

        for (int y = 0; y < 64; y++)
        {
            for (int x = 0; x < 64; x++)
            {
                float distance = Vector2.Distance(new Vector2(x, y), new Vector2(32, 32));
                if (distance < 32)
                    generatedBrush.SetPixel(x, y, Color.white);
                else
                    generatedBrush.SetPixel(x, y, clearWhite);
            }
        }
        generatedBrush.Apply();

        Renderer rend = GetComponent<Renderer>();
        Material privateMaterial = rend.material;

        RenderTexture privateMask = new RenderTexture(1024, 1024, 0);
        privateMask.Create();
        maskTexture = privateMask;
        privateMaterial.SetTexture("_MaskTexture", privateMask);

        RenderTexture.active = privateMask;
        GL.Clear(true, true, Color.black);
        RenderTexture.active = null;
    }

    void Update()
    {
        bool isCleaningThisFrame = false;

        foreach (Transform tool in cleaningTools)
        {
            if (tool == null) continue;

            Ray ray = new Ray(tool.position, tool.forward);

            if (Physics.Raycast(ray, out RaycastHit hit, wipeDistance))
            {
                if (hit.collider.gameObject == gameObject)
                {
                    isCleaningThisFrame = true;

                    // 1. Putzen (Maske aktualisieren)
                    DrawOnMask(hit.textureCoord);

                    // 2. Haptisches Feedback
                    if (Time.time - lastHapticTime > duration)
                    {
                        InputDevice rightHandDevice = InputDevices.GetDeviceAtXRNode(XRNode.RightHand);
                        HapticCapabilities capabilities;
                        if (rightHandDevice.TryGetHapticCapabilities(out capabilities) && capabilities.supportsImpulse)
                        {
                            rightHandDevice.SendHapticImpulse(0, amplitude, duration);
                            lastHapticTime = Time.time;
                        }
                    }

                    // NEU: 3. Visuelles Feedback (Partikel)
                    // Sucht nach dem Partikelsystem, das wir als Kind-Objekt an den Schwamm gehängt haben
                    ParticleSystem particles = tool.GetComponentInChildren<ParticleSystem>();
                    if (particles != null)
                    {
                        // Wir feuern manuell 1 Partikel pro Frame ab (bei 90 FPS = 90 Partikel pro Sekunde)
                        particles.Emit(1);
                    }
                }
            }
        }

        // 4. Audio-Feedback Steuerung (Dein bisheriger Code)
        if (scrubSound != null)
        {
            if (isCleaningThisFrame)
            {
                if (!scrubSound.isPlaying)
                {
                    scrubSound.Play();
                }
            }
            else
            {
                if (scrubSound.isPlaying)
                {
                    scrubSound.Pause();
                }
            }
        }
    }

    void DrawOnMask(Vector2 uv)
    {
        if (maskTexture == null || generatedBrush == null) return;

        RenderTexture.active = maskTexture;
        GL.PushMatrix();
        GL.LoadPixelMatrix(0, maskTexture.width, maskTexture.height, 0);

        float finalWidth = maskTexture.width * 0.1f * brushSize;
        float finalHeight = maskTexture.height * 0.1f * brushSize;

        float drawX = uv.x * maskTexture.width - finalWidth / 2f;
        float drawY = (1.0f - uv.y) * maskTexture.height - finalHeight / 2f;

        Rect drawRect = new Rect(drawX, drawY, finalWidth, finalHeight);
        Graphics.DrawTexture(drawRect, generatedBrush);

        GL.PopMatrix();
        RenderTexture.active = null;
    }
}