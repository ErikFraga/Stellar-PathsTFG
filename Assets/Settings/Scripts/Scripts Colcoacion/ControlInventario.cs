using UnityEngine;
using System.Collections; // OBLIGATORIO: Nos permite usar Corrutinas para el movimiento suave

public class ControladorInventario : MonoBehaviour
{
	[Header("Referencias")]
	public RectTransform panelRect; // ¡Ojo! Aquí pedimos un RectTransform, no un GameObject

	[Header("Ajustes de Altura (Posición Y)")]
	public float posYAbierto = -160f;    // Pon aquí el número de cuando está desplegado
	public float posYCerrado = -260f; // Pon aquí el número de cuando está escondido
	public float velocidadDeslizamiento = 10f; // A mayor número, más rápido sube y baja

	private bool estaAbierto = false;

	void Start()
	{
		// Forzamos a que empiece cerrado al cargar el nivel
		estaAbierto = false;
		Vector2 posicionInicial = panelRect.anchoredPosition;
		posicionInicial.y = posYCerrado;
		panelRect.anchoredPosition = posicionInicial;
	}

	public void AlternarMenu()
	{
		// Invertimos el estado (si estaba cerrado pasa a abierto, y viceversa)
		estaAbierto = !estaAbierto;

		// Detenemos cualquier movimiento anterior por si el jugador hace doble clic rápido
		StopAllCoroutines();

		// Lanzamos la animación matemática hacia el nuevo destino
		float destinoY = estaAbierto ? posYAbierto : posYCerrado;
		StartCoroutine(DeslizarPanel(destinoY));
	}

	// Esta función se ejecuta poco a poco frame a frame para crear el movimiento suave
	IEnumerator DeslizarPanel(float destinoY)
	{
		// Mientras el panel no haya llegado a su destino...
		while (Mathf.Abs(panelRect.anchoredPosition.y - destinoY) > 0.1f)
		{
			Vector2 posicionActual = panelRect.anchoredPosition;

			// Lerp calcula una transición suave entre el punto actual y el destino
			posicionActual.y = Mathf.Lerp(posicionActual.y, destinoY, Time.deltaTime * velocidadDeslizamiento);

			panelRect.anchoredPosition = posicionActual;

			// Esperamos al siguiente frame para seguir moviéndolo
			yield return null;
		}

		// Una vez termina, lo anclamos exactamente en el número final para evitar decimales
		Vector2 posicionFinal = panelRect.anchoredPosition;
		posicionFinal.y = destinoY;
		panelRect.anchoredPosition = posicionFinal;
	}
}