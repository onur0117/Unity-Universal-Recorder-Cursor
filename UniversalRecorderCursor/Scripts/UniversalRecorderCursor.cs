using UnityEngine;
using UnityEngine.UI;

#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

[RequireComponent(typeof(Canvas))]
public class UniversalRecorderCursor : MonoBehaviour
{
	/* Github : https://github.com/onur0117 */

	public static UniversalRecorderCursor Instance { get; private set; }

	[Header("General Settings")]
	[SerializeField] private bool persistAcrossScenes = true;

	[Header("Cursor Settings")]
	[SerializeField] private Image cursorImage;
	[SerializeField] private bool hideOriginalCursor = true;

	[Header("Click Animation")]
	[SerializeField, Range(0.1f, 1f)]
	private float clickScale = 0.8f;

	[SerializeField, Min(0.1f)]
	private float animationSpeed = 25f;

	[Header("Click Ripple")]
	[SerializeField] private bool enableRipple = true;
	[SerializeField] private Color rippleColor = Color.white;
	[SerializeField] private float rippleStartSize = 40f;
	[SerializeField] private float rippleEndSize = 130f;
	[SerializeField] private float rippleDuration = 0.35f;

	private RectTransform canvasRect;
	private RectTransform cursorRect;
	private Vector3 originalScale;

	private Image rippleImage;
	private RectTransform rippleRect;
	private Texture2D rippleTexture;
	private Sprite rippleSprite;

	private float rippleTimer;
	private bool ripplePlaying;

	private bool previousCursorVisibility;
	private bool cursorStateSaved;
	private bool initialized;

	private void Awake()
	{
		// Prevent duplicate instances
		if (Instance != null && Instance != this)
		{
			gameObject.SetActive(false);
			Destroy(gameObject);
			return;
		}

		// Validate cursor reference
		if (cursorImage == null)
		{
			Debug.LogError(
				"UniversalRecorderCursor: Cursor Image is not assigned."
			);

			enabled = false;
			return;
		}

		Instance = this;

		// Keep the cursor alive between scenes
		if (persistAcrossScenes)
		{
			if (transform.parent == null)
			{
				DontDestroyOnLoad(gameObject);
			}
			else
			{
				Debug.LogWarning(
					"UniversalRecorderCursor must be a root GameObject " +
					"to persist across scenes."
				);
			}
		}

		// Configure canvas
		Canvas canvas = GetComponent<Canvas>();

		canvas.renderMode = RenderMode.ScreenSpaceOverlay;
		canvas.sortingOrder = 32767;

		// Disable UI raycasts
		GraphicRaycaster raycaster = GetComponent<GraphicRaycaster>();

		if (raycaster != null)
			raycaster.enabled = false;

		// Initialize cursor
		canvasRect = GetComponent<RectTransform>();
		cursorRect = cursorImage.rectTransform;
		originalScale = cursorRect.localScale;

		cursorImage.raycastTarget = false;

		// Create click ripple
		CreateRipple();

		// Keep cursor above ripple
		cursorRect.SetAsLastSibling();

		initialized = true;
	}

	private void OnEnable()
	{
		if (!initialized)
			return;

		cursorImage.enabled = true;

		// Save original cursor state
		if (hideOriginalCursor)
		{
			previousCursorVisibility = Cursor.visible;
			cursorStateSaved = true;

			Cursor.visible = false;
		}
	}

	private void LateUpdate()
	{
		if (!initialized)
			return;

		UpdateRipple();

		if (!ReadMouse(
			out Vector2 position,
			out bool pressed,
			out bool clicked))
		{
			return;
		}

		// Update cursor position
		if (RectTransformUtility
			.ScreenPointToLocalPointInRectangle(
				canvasRect,
				position,
				null,
				out Vector2 localPoint))
		{
			cursorRect.localPosition = localPoint;

			if (clicked && enableRipple)
			{
				PlayRipple(localPoint);
			}
		}

		// Smooth click animation
		Vector3 targetScale = pressed
			? originalScale * clickScale
			: originalScale;

		float t = 1f - Mathf.Exp(
			-animationSpeed * Time.unscaledDeltaTime
		);

		cursorRect.localScale = Vector3.Lerp(
			cursorRect.localScale,
			targetScale,
			t
		);
	}

	private bool ReadMouse(
		out Vector2 position,
		out bool pressed,
		out bool clicked)
	{
#if ENABLE_INPUT_SYSTEM

		if (Mouse.current != null)
		{
			position = Mouse.current.position.ReadValue();
			pressed = Mouse.current.leftButton.isPressed;
			clicked = Mouse.current.leftButton.wasPressedThisFrame;

			return true;
		}

#endif

#if ENABLE_LEGACY_INPUT_MANAGER

		position = Input.mousePosition;
		pressed = Input.GetMouseButton(0);
		clicked = Input.GetMouseButtonDown(0);

		return true;

#else

        position = Vector2.zero;
        pressed = false;
        clicked = false;

        return false;

#endif
	}

	private void CreateRipple()
	{
		GameObject obj = new GameObject(
			"ClickRipple",
			typeof(RectTransform),
			typeof(Image)
		);

		obj.transform.SetParent(transform, false);

		rippleImage = obj.GetComponent<Image>();
		rippleRect = obj.GetComponent<RectTransform>();

		rippleRect.anchorMin = new Vector2(0.5f, 0.5f);
		rippleRect.anchorMax = new Vector2(0.5f, 0.5f);
		rippleRect.pivot = new Vector2(0.5f, 0.5f);

		rippleImage.raycastTarget = false;
		rippleImage.sprite = GenerateRingSprite();

		obj.SetActive(false);
	}

	private Sprite GenerateRingSprite()
	{
		const int size = 128;

		rippleTexture = new Texture2D(
			size,
			size,
			TextureFormat.RGBA32,
			false
		);

		rippleTexture.filterMode = FilterMode.Bilinear;
		rippleTexture.wrapMode = TextureWrapMode.Clamp;

		Color32[] pixels = new Color32[size * size];

		Vector2 center = new Vector2(63.5f, 63.5f);

		for (int y = 0; y < size; y++)
		{
			for (int x = 0; x < size; x++)
			{
				float distance = Vector2.Distance(
					new Vector2(x, y),
					center
				);

				float alpha = Mathf.Clamp01(
					3.5f - Mathf.Abs(distance - 52f)
				);

				pixels[y * size + x] = new Color32(
					255,
					255,
					255,
					(byte)(alpha * 255)
				);
			}
		}

		rippleTexture.SetPixels32(pixels);
		rippleTexture.Apply();

		rippleSprite = Sprite.Create(
			rippleTexture,
			new Rect(0, 0, size, size),
			new Vector2(0.5f, 0.5f)
		);

		return rippleSprite;
	}

	private void PlayRipple(Vector2 position)
	{
		rippleRect.localPosition = position;

		rippleRect.sizeDelta =
			Vector2.one * rippleStartSize;

		rippleImage.color = rippleColor;
		rippleImage.gameObject.SetActive(true);

		rippleTimer = 0f;
		ripplePlaying = true;
	}

	private void UpdateRipple()
	{
		if (!ripplePlaying)
			return;

		rippleTimer += Time.unscaledDeltaTime;

		float t = Mathf.Clamp01(
			rippleTimer / Mathf.Max(0.01f, rippleDuration)
		);

		// Ease Out Quad
		float eased = 1f - Mathf.Pow(1f - t, 2f);

		float size = Mathf.Lerp(
			rippleStartSize,
			rippleEndSize,
			eased
		);

		rippleRect.sizeDelta = Vector2.one * size;

		Color color = rippleColor;
		color.a *= 1f - t;

		rippleImage.color = color;

		if (t >= 1f)
		{
			ripplePlaying = false;
			rippleImage.gameObject.SetActive(false);
		}
	}

	private void OnDisable()
	{
		// Restore original mouse cursor
		if (cursorStateSaved)
		{
			Cursor.visible = previousCursorVisibility;
			cursorStateSaved = false;
		}

		if (!initialized)
			return;

		// Reset cursor
		cursorRect.localScale = originalScale;
		cursorImage.enabled = false;

		// Stop ripple animation
		ripplePlaying = false;

		if (rippleImage != null)
			rippleImage.gameObject.SetActive(false);
	}

	private void OnDestroy()
	{
		// Clear singleton reference
		if (Instance == this)
			Instance = null;

		// Clean up runtime generated assets
		if (rippleImage != null)
			Destroy(rippleImage.gameObject);

		if (rippleSprite != null)
			Destroy(rippleSprite);

		if (rippleTexture != null)
			Destroy(rippleTexture);
	}
}