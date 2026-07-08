using UnityEngine;
using UnityEngine.SceneManagement;

public class GestorPausa : MonoBehaviour
{
	[Header("Referencias")]
	public GameObject panelMenuPausa; // Arrastra aquí el MenuPausaPanel

	void Start()
	{
		// Nos aseguramos de que el panel esté apagado y el tiempo corra normal al empezar
		panelMenuPausa.SetActive(false);
		Time.timeScale = 1f;
	}

	// Se llama al pulsar el botón "||"
	public void PausarJuego()
	{
		panelMenuPausa.SetActive(true); // Encendemos el panel
		Time.timeScale = 0f;            // Congelamos el tiempo (las físicas de los planetas y el cohete se paran)
	}

	// Se llama al pulsar el botón de "Reanudar"
	public void ReanudarJuego()
	{
		panelMenuPausa.SetActive(false); // Apagamos el panel
		Time.timeScale = 1f;             // Descongelamos el tiempo
	}

	// Se llama al pulsar el botón de "Salir al Menú"
	public void VolverAlMenuPrincipal()
	{
		Time.timeScale = 1f; // ¡CRÍTICO! Hay que descongelar el tiempo antes de cambiar de escena

		// Carga la escena de tu menú (asegúrate de que el índice 0 sea tu Menú Principal en Build Settings)
		// También puedes poner el nombre exacto de la escena entre comillas, ej: SceneManager.LoadScene("MenuPrincipal");
		SceneManager.LoadScene(0);
	}
}