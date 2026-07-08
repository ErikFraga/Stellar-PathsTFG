using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections.Generic; // OBLIGATORIO: Para poder usar Listas de Unity

public class PlanetaMundoInteractuable : MonoBehaviour
{
	[HideInInspector] public GameObject ranuraUIOrigen;

	[Header("Referencias de Feedback Visual")]
	public GameObject prefabFantasmaVisual;

	[Header("Ajustes Físicos (Mismo que UI)")]
	public float radioDeColision = 5f;

	private Camera camaraPrincipal;
	private Vector2 posicionInicialDrag;
	private bool posicionMundoValida;

	private GameObject fantasmaActual;
	private SpriteRenderer rendererFantasma;

	private SpriteRenderer[] todosLosRenderers;
	private Collider2D[] todosLosColliders;

	void Start()
	{
		camaraPrincipal = Camera.main;
	}

	void OnMouseDown()
	{
		posicionInicialDrag = transform.position;

		todosLosRenderers = GetComponentsInChildren<SpriteRenderer>();
		todosLosColliders = GetComponentsInChildren<Collider2D>();

		foreach (SpriteRenderer sr in todosLosRenderers) sr.enabled = false;
		foreach (Collider2D col in todosLosColliders) col.enabled = false;

		Vector3 mousePosMundo = camaraPrincipal.ScreenToWorldPoint(Input.mousePosition);
		mousePosMundo.z = transform.position.z;
		fantasmaActual = Instantiate(prefabFantasmaVisual, mousePosMundo, Quaternion.identity);
		rendererFantasma = fantasmaActual.GetComponent<SpriteRenderer>();
	}

	void OnMouseDrag()
	{
		if (fantasmaActual == null) return;

		Vector3 mousePosMundo = camaraPrincipal.ScreenToWorldPoint(Input.mousePosition);
		mousePosMundo.z = transform.position.z;
		fantasmaActual.transform.position = mousePosMundo;

		posicionMundoValida = GestorColocacionPlanetas.Instancia.EsPosicionValida(mousePosMundo, radioDeColision);

		if (posicionMundoValida)
		{
			rendererFantasma.color = new Color(0f, 1f, 0f, 0.5f);
		}
		else
		{
			rendererFantasma.color = new Color(1f, 0f, 0f, 0.5f);
		}
	}

	void OnMouseUp()
	{
		if (fantasmaActual == null) return;

		Vector2 posicionFinalDrag = fantasmaActual.transform.position;
		Destroy(fantasmaActual);

		foreach (SpriteRenderer sr in todosLosRenderers) sr.enabled = true;
		foreach (Collider2D col in todosLosColliders) col.enabled = true;

		// CAMBIO CLAVE: Ahora usamos nuestra nueva función selectiva
		if (EstaSobreElInventario())
		{
			DevolverAlInventario();
			return;
		}

		if (posicionMundoValida)
		{
			transform.position = posicionFinalDrag;
		}
		else
		{
			transform.position = posicionInicialDrag;
		}
	}

	// NUEVA FUNCIÓN: Escanea exactamente qué elementos de la UI están bajo el ratón
	private bool EstaSobreElInventario()
	{
		// Si ni siquiera está tocando la UI, devolvemos false directamente
		if (!EventSystem.current.IsPointerOverGameObject()) return false;

		// Creamos un puntero virtual en la posición actual del ratón
		PointerEventData pointerData = new PointerEventData(EventSystem.current);
		pointerData.position = Input.mousePosition;

		// Creamos una lista para almacenar todo lo que el ratón esté atravesando en la UI
		List<RaycastResult> resultadosUI = new List<RaycastResult>();

		// Lanzamos el raycast a la interfaz
		EventSystem.current.RaycastAll(pointerData, resultadosUI);

		// Analizamos cada objeto de interfaz que ha tocado el ratón
		foreach (RaycastResult resultado in resultadosUI)
		{
			// Comprobamos si el objeto se llama 'PanelInventario', contiene la palabra 'Slot' o es la ranura original
			if (resultado.gameObject.name.Contains("Inventario") ||
				resultado.gameObject.name.Contains("Slot") ||
				resultado.gameObject == ranuraUIOrigen)
			{
				return true; // Confirmamos que el jugador quería soltarlo en el inventario
			}
		}

		// Si ha tocado la UI (como el botón de pausa) pero ninguno era el inventario, devolvemos false
		return false;
	}

	void DevolverAlInventario()
	{
		if (ranuraUIOrigen != null)
		{
			ranuraUIOrigen.SetActive(true);
		}

		Destroy(gameObject);
	}
}