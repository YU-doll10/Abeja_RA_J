using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(CharacterController))]
public class TerrenoYUBeeController : MonoBehaviour
{
    const int StartingLives = 6;
    const int FlowersToCollect = 5;
    const float RoundDuration = 15f * 60f;
    public float speed = 8f;
    public float hoverHeight = 2f;
    public float climbSpeed = 5f;
    public Transform visual;
    public Camera followCamera;
    public GameObject plant07CPrefab;
    private CharacterController controller;
    private Vector3 cameraVelocity;
    private float currentHover;
    private int lives;
    private float timeRemaining;
    private bool gameEnded;
    private bool won;
    private bool collidedWithObstacle;
    private float nextDamageTime;
    private Vector3 lastSafePosition;
    private Transform[] objectiveFlowers = new Transform[0];
    private Transform[] hiddenDecorativeFlowers = new Transform[0];
    private int flowersCollected;
    private AudioClip flowerSound;
    private AudioSource flowerAudio;
    private Text flowersText;
    private Text livesText;
    private Text timeText;
    private Text messageText;
    private float messageUntil;

    void Awake()
    {
        controller = GetComponent<CharacterController>();
        currentHover = hoverHeight;
        lives = StartingLives;
        timeRemaining = RoundDuration;
        lastSafePosition = transform.position;
        flowerSound = Resources.Load<AudioClip>("Audio/1campana");
        // Keep the bee's existing ambience source untouched; this source is for pickup effects.
        flowerAudio = gameObject.AddComponent<AudioSource>();
        flowerAudio.playOnAwake = false;
        flowerAudio.loop = false;
        flowerAudio.mute = false;
        flowerAudio.volume = 1f;
        flowerAudio.pitch = 1f;
        flowerAudio.spatialBlend = 0f;
        flowerAudio.bypassEffects = true;
        flowerAudio.bypassListenerEffects = true;
        flowerAudio.bypassReverbZones = true;
        if (flowerSound) flowerSound.LoadAudioData();
        ChooseObjectiveFlowers();
        BuildHUD();
        RefreshHUD();
    }

    void Update()
    {
        if (gameEnded)
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.rKey.wasPressedThisFrame && !GameOverUI.IsVisible) RestartGame();
#elif ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.R)) RestartGame();
#endif
            RefreshHUD();
            return;
        }

        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        if (timeRemaining <= 0f)
        {
            EndGame(false, "Se terminó el tiempo. Pulsa R para reintentar.");
            return;
        }

        Vector2 input = Vector2.zero;
        bool up = false, down = false;
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        if (keyboard != null)
        {
            input.x = ((keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) ? 1 : 0)
                    - ((keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) ? 1 : 0);
            input.y = ((keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) ? 1 : 0)
                    - ((keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) ? 1 : 0);
            up = keyboard.spaceKey.isPressed;
            down = keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed;
        }
#elif ENABLE_LEGACY_INPUT_MANAGER
        input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        up = Input.GetKey(KeyCode.Space);
        down = Input.GetKey(KeyCode.LeftShift);
#endif
        input = Vector2.ClampMagnitude(input, 1f);
        currentHover = Mathf.MoveTowards(currentHover, up ? 3.5f : down ? 1.2f : hoverHeight, climbSpeed * Time.deltaTime);
        Vector3 horizontal = new Vector3(input.x, 0, input.y) * speed;
        var terrain = Terrain.activeTerrain;
        if (terrain != null)
        {
            Vector3 next = transform.position + horizontal * Time.deltaTime;
            var origin = terrain.transform.position;
            var size = terrain.terrainData.size;
            next.x = Mathf.Clamp(next.x, origin.x + 1, origin.x + size.x - 1);
            next.z = Mathf.Clamp(next.z, origin.z + 1, origin.z + size.z - 1);
            horizontal.x = (next.x - transform.position.x) / Mathf.Max(Time.deltaTime, .0001f);
            horizontal.z = (next.z - transform.position.z) / Mathf.Max(Time.deltaTime, .0001f);
            float ground = terrain.SampleHeight(next) + origin.y;
            horizontal.y = Mathf.Clamp((ground + currentHover - transform.position.y) * 8f, -climbSpeed, climbSpeed);
        }
        collidedWithObstacle = false;
        controller.Move(horizontal * Time.deltaTime);
        if (collidedWithObstacle && Time.time >= nextDamageTime)
        {
            lives--;
            nextDamageTime = Time.time + 1.5f;
            if (lives <= 0)
            {
                EndGame(false, "La abeja agotó sus seis vidas. Pulsa R para reintentar.");
                return;
            }

            controller.enabled = false;
            transform.position = lastSafePosition;
            controller.enabled = true;
            currentHover = hoverHeight;
            ShowMessage("¡Choque con un obstáculo! Vidas restantes: " + lives, 3f);
        }
        else if (!collidedWithObstacle)
        {
            lastSafePosition = transform.position;
        }

        if (visual != null && input.sqrMagnitude > .01f)
            visual.rotation = Quaternion.Slerp(visual.rotation, Quaternion.LookRotation(new Vector3(input.x, 0, input.y)), 9 * Time.deltaTime);

        CollectNearbyFlowers();
        RefreshHUD();
    }

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit == null || hit.collider == null || hit.collider is TerrainCollider || hit.collider.isTrigger) return;
        if (hit.normal.y > .65f) return;
        collidedWithObstacle = true;
    }

    void ChooseObjectiveFlowers()
    {
        var candidates = new List<Transform>();
        var allTransforms = FindObjectsByType<Transform>(FindObjectsSortMode.None);
        foreach (var item in allTransforms)
        {
            if (!item || !item.gameObject.activeInHierarchy || item == transform) continue;
            string n = item.name;
            bool flowerName = n.StartsWith("Flor1 ") || n.StartsWith("Flor2 ") || n.StartsWith("Flor3 ") || n.StartsWith("Flor4 ");
            if (!flowerName || item.GetComponentInChildren<Renderer>(true) == null) continue;

            bool underFlowerGroup = false;
            for (Transform parent = item.parent; parent != null; parent = parent.parent)
            {
                if (parent.name == "Flores Flor1 Flor2 Flor3 Flor4") { underFlowerGroup = true; break; }
            }
            if (underFlowerGroup) candidates.Add(item);
        }

        var chosen = new List<Transform>();
        while (chosen.Count < FlowersToCollect && candidates.Count > 0)
        {
            Transform best = null;
            float bestScore = chosen.Count == 0 ? float.MaxValue : float.MinValue;
            foreach (var candidate in candidates)
            {
                float score;
                if (chosen.Count == 0) score = -Vector3.Distance(transform.position, candidate.position);
                else
                {
                    score = float.MaxValue;
                    foreach (var selected in chosen) score = Mathf.Min(score, (candidate.position - selected.position).sqrMagnitude);
                }
                if (best == null || score > bestScore) { best = candidate; bestScore = score; }
            }
            if (best == null) break;
            chosen.Add(best);
            candidates.Remove(best);
        }

        hiddenDecorativeFlowers = chosen.ToArray();
        objectiveFlowers = new Transform[hiddenDecorativeFlowers.Length];
        var terrain = Terrain.activeTerrain;
        for (int i = 0; i < hiddenDecorativeFlowers.Length; i++)
        {
            Transform oldFlower = hiddenDecorativeFlowers[i];
            if (!oldFlower) continue;
            Vector3 position = oldFlower.position;
            if (terrain != null)
                position.y = terrain.SampleHeight(position) + terrain.transform.position.y + .04f;

            if (plant07CPrefab != null)
            {
                // Source decorative plants can be tilted or upside down; keep only their yaw.
                Quaternion uprightRotation = Quaternion.Euler(0f, oldFlower.eulerAngles.y, 0f);
                GameObject plant = Instantiate(plant07CPrefab, position, uprightRotation);
                plant.name = "Plant07C_TerrenoYU_0" + (i + 1);
                plant.transform.localScale = Vector3.one * 2.3f;
                // Keep the complete mesh for each objective flower. The distant LODs
                // simplify the model enough that some flowers look like leaves only.
                LODGroup lodGroup = plant.GetComponent<LODGroup>();
                if (lodGroup)
                {
                    lodGroup.enabled = false;
                    Destroy(lodGroup);
                }
                foreach (Transform lod in plant.GetComponentsInChildren<Transform>(true))
                {
                    if (lod == plant.transform || !lod.name.StartsWith("Plant07C_LOD")) continue;
                    Vector3 localPosition = lod.localPosition;
                    localPosition.y = 0f;
                    lod.localPosition = localPosition;
                    bool useFullModel = lod.name == "Plant07C_LOD0";
                    lod.gameObject.SetActive(useFullModel);
                    Renderer lodRenderer = lod.GetComponent<Renderer>();
                    if (lodRenderer) lodRenderer.enabled = useFullModel;
                }
                if (terrain != null)
                {
                    bool foundVisibleMesh = false;
                    Bounds visibleBounds = default;
                    foreach (Renderer renderer in plant.GetComponentsInChildren<Renderer>(true))
                    {
                        if (!renderer.enabled || !renderer.gameObject.activeInHierarchy) continue;
                        if (!foundVisibleMesh) { visibleBounds = renderer.bounds; foundVisibleMesh = true; }
                        else visibleBounds.Encapsulate(renderer.bounds);
                    }
                    if (foundVisibleMesh)
                    {
                        float groundY = terrain.SampleHeight(plant.transform.position) + terrain.transform.position.y;
                        plant.transform.position += Vector3.up * (groundY + .04f - visibleBounds.min.y);
                    }
                }
                objectiveFlowers[i] = plant.transform;
                oldFlower.gameObject.SetActive(false);
            }
            else
            {
                objectiveFlowers[i] = oldFlower;
                Debug.LogWarning("No se asignó el prefab Plant07C para TerrenoYU.", this);
            }
        }
        if (objectiveFlowers.Length < FlowersToCollect)
            Debug.LogWarning("TerrenoYU: solo se encontraron " + objectiveFlowers.Length + " flores para recolectar.", this);
    }

    void CollectNearbyFlowers()
    {
        for (int i = 0; i < objectiveFlowers.Length; i++)
        {
            Transform flower = objectiveFlowers[i];
            if (!flower || !flower.gameObject.activeSelf) continue;
            if (Vector3.Distance(transform.position, flower.position) > 2.8f) continue;

            flower.gameObject.SetActive(false);
            flowersCollected++;
            if (flowerSound && flowerAudio) flowerAudio.PlayOneShot(flowerSound, 1.4f);
            ShowMessage("¡Flor recolectada! " + flowersCollected + " / " + FlowersToCollect, 2.5f);
            if (flowersCollected >= FlowersToCollect)
            {
                EndGame(true, "¡Recolectaste las cinco flores! Pulsa R para volver a jugar.");
                return;
            }
        }
    }

    void BuildHUD()
    {
        var canvasObject = new GameObject("HUD_TerrenoYU", typeof(Canvas), typeof(CanvasScaler));
        var canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        var scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280, 720);
        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        flowersText = MakeMetricPanel("PanelFlores", canvasObject.transform, font, 0);
        livesText = MakeMetricPanel("PanelVidas", canvasObject.transform, font, 1);
        timeText = MakeMetricPanel("PanelTiempo", canvasObject.transform, font, 2);
        messageText = MakeHudLabel("Mensaje", canvasObject.transform, font, 24, new Vector2(0, 65), new Vector2(1000, 70), TextAnchor.MiddleCenter);
        messageText.rectTransform.anchorMin = messageText.rectTransform.anchorMax = new Vector2(.5f, 0);
        messageText.rectTransform.anchoredPosition = new Vector2(0, 45);
    }

    Text MakeMetricPanel(string panelName, Transform parent, Font font, int row)
    {
        var panelObject = new GameObject(panelName, typeof(RectTransform), typeof(Image));
        panelObject.transform.SetParent(parent, false);
        var panelRect = panelObject.GetComponent<RectTransform>();
        panelRect.anchorMin = panelRect.anchorMax = new Vector2(0, 1);
        panelRect.pivot = new Vector2(0, 1);
        panelRect.anchoredPosition = new Vector2(16, -16 - row * 46);
        panelRect.sizeDelta = new Vector2(300, 38);
        var panelImage = panelObject.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, .70f);
        panelImage.raycastTarget = false;
        return MakeHudLabel("Texto", panelObject.transform, font, 18,
            new Vector2(10, -2), new Vector2(280, 34), TextAnchor.MiddleLeft);
    }

    Text MakeHudLabel(string labelName, Transform parent, Font font, int size, Vector2 position, Vector2 dimensions, TextAnchor alignment)
    {
        var obj = new GameObject(labelName, typeof(RectTransform), typeof(Text), typeof(Shadow));
        obj.transform.SetParent(parent, false);
        var rect = obj.GetComponent<RectTransform>();
        rect.anchorMin = rect.anchorMax = new Vector2(0, 1);
        rect.pivot = new Vector2(0, 1);
        rect.anchoredPosition = position;
        rect.sizeDelta = dimensions;
        var text = obj.GetComponent<Text>();
        text.font = font;
        text.fontSize = size;
        text.alignment = alignment;
        text.color = Color.white;
        text.horizontalOverflow = HorizontalWrapMode.Wrap;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        obj.GetComponent<Shadow>().effectDistance = new Vector2(1, -2);
        return text;
    }

    void RefreshHUD()
    {
        int seconds = Mathf.CeilToInt(timeRemaining);
        if (flowersText) flowersText.text = "FLORES POR RECOGER: " + Mathf.Max(0, objectiveFlowers.Length - flowersCollected);
        if (livesText) livesText.text = "VIDAS: " + Mathf.Max(0, lives) + " / " + StartingLives;
        if (timeText) timeText.text = "TIEMPO RESTANTE: " + (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
        if (messageText)
        {
            if (gameEnded) messageText.text = (won ? "¡NIVEL COMPLETADO!\n" : "FIN DEL JUEGO\n") + gameEndMessage;
            else messageText.text = Time.time < messageUntil ? gameEndMessage : "";
        }
    }

    string gameEndMessage;

    void ShowMessage(string message, float seconds)
    {
        gameEndMessage = message;
        messageUntil = Time.time + seconds;
    }

    void EndGame(bool completed, string message)
    {
        gameEnded = true;
        won = completed;
        if (completed) ProgresoNiveles.CompletarNivelActual();
        else GameOverUI.Mostrar(message);
        gameEndMessage = message;
        RefreshHUD();
    }

    void RestartGame()
    {
        foreach (var flower in objectiveFlowers) if (flower) flower.gameObject.SetActive(true);
        lives = StartingLives;
        timeRemaining = RoundDuration;
        flowersCollected = 0;
        gameEnded = false;
        won = false;
        nextDamageTime = Time.time + 1.5f;
        lastSafePosition = transform.position;
        currentHover = hoverHeight;
        gameEndMessage = "";
        RefreshHUD();
    }

    void LateUpdate()
    {
        if (followCamera == null) return;
        Vector3 desired = transform.position + new Vector3(0, 11, -16);
        var terrain = Terrain.activeTerrain;
        if (terrain != null)
            desired.y = Mathf.Max(desired.y, terrain.SampleHeight(desired) + terrain.transform.position.y + 3);
        followCamera.transform.position = Vector3.SmoothDamp(followCamera.transform.position, desired, ref cameraVelocity, .18f);
        followCamera.transform.LookAt(transform.position + Vector3.up * .5f);
    }
}
