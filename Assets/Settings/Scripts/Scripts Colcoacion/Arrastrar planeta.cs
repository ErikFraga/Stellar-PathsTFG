using UnityEngine;
using UnityEngine.EventSystems;

public class DragPlanetaUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
	[Header("Referencias de Prefabs")]
	public GameObject prefabPlanetaReal;
	public GameObject prefabFantasmaVisual;

	[Header("Ajustes Físicos")]
	public float radioDeColision = 5f; // Asegúrate de volver a poner aquí el número que te funcionaba

	private GameObject fantasmaActual;
	private SpriteRenderer rendererFantasma;
	private Camera camaraPrincipal;
	private bool posicionMundoValida;

	void Start()
	{
		camaraPrincipal = Camera.main;
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		Vector2 posicionRatonMundo = camaraPrincipal.ScreenToWorldPoint(eventData.position);
		fantasmaActual = Instantiate(prefabFantasmaVisual, posicionRatonMundo, Quaternion.identity);
		rendererFantasma = fantasmaActual.GetComponent<SpriteRenderer>();
	}

	public void OnDrag(PointerEventData eventData)
	{
		if (fantasmaActual == null) return;

		Vector2 posicionRatonMundo = camaraPrincipal.ScreenToWorldPoint(eventData.position);
		fantasmaActual.transform.position = posicionRatonMundo;

		posicionMundoValida = GestorColocacionPlanetas.Instancia.EsPosicionValida(posicionRatonMundo, radioDeColision);

		if (posicionMundoValida)
		{
			rendererFantasma.color = new Color(0f, 1f, 0f, 0.5f);
		}
		else
		{
			rendererFantasma.color = new Color(1f, 0f, 0f, 0.5f);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (fantasmaActual == null) return;

		Vector2 posicionFinal = fantasmaActual.transform.position;
		Destroy(fantasmaActual);

		if (EventSystem.current.IsPointerOverGameObject()) return;
		if (!posicionMundoValida) return;

		// AQUÍ ESTÁ EL CAMBIO CLAVE: Le pasamos 'gameObject' al final
		GestorColocacionPlanetas.Instancia.ColocarPlanetaDefinitivo(prefabPlanetaReal, posicionFinal, gameObject);

		gameObject.SetActive(false);
	}
}