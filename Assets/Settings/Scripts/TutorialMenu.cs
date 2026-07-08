using UnityEngine;
using TMPro;
using UnityEngine.SceneManagement; // NUEVO: Necesario para saber en qué nivel estamos

public class GestorTutorial : MonoBehaviour
{
	[Header("Referencias de la Pantalla")]
	public GameObject panelTutorial;
	public TextMeshProUGUI componenteTexto;

	[Header("Guion del Nivel")]
	[TextArea(4, 10)]
	public string mensajeDelPersonaje;

	private bool tutorialActivo = false;

	// NUEVO: La memoria estática. Empieza en -1 para que el primer nivel siempre funcione.
	private static int ultimoNivelVisto = -1;

	void Start()
	{
		// Preguntamos a Unity en qué nivel estamos ahora mismo
		int nivelActual = SceneManager.GetActiveScene().buildIndex;

		// Si el nivel guardado es IGUAL al actual, es que acabamos de morir y recargar
		if (ultimoNivelVisto == nivelActual)
		{
			// Apagamos el panel y nos aseguramos de que el tiempo corra normal
			panelTutorial.SetActive(false);
			tutorialActivo = false;
			Time.timeScale = 1f;
		}
		else // Si es DIFERENTE, es que venimos del Menú Principal o del nivel anterior
		{
			// 1. Inyectamos tu guion
			componenteTexto.text = mensajeDelPersonaje;

			// 2. Activamos la pausa y mostramos la pantalla
			panelTutorial.SetActive(true);
			Time.timeScale = 0f;
			tutorialActivo = true;

			// 3. ACTUALIZAMOS LA MEMORIA: Guardamos que ya hemos visto este tutorial
			ultimoNivelVisto = nivelActual;
		}
	}

	void Update()
	{
		// Comprobamos si el panel está activo Y el jugador hace clic
		if (tutorialActivo && Input.GetMouseButtonDown(0))
		{
			CerrarTutorial();
		}
	}

	void CerrarTutorial()
	{
		panelTutorial.SetActive(false);
		Time.timeScale = 1f;
		tutorialActivo = false;
	}
}