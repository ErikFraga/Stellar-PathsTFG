using UnityEngine;
using UnityEngine.SceneManagement; // ¡Línea crucial para poder cambiar de escena!

public class MenuManager : MonoBehaviour
{
	// Función para el botón de Play (Menú selección)
	public void CargarSeleccionNivel()
	{
		// Cambiado al nombre exacto de tu nueva escena
		SceneManager.LoadScene("Menú seleccion");
	}

	// Función para el botón de Opciones
	public void CargarOpciones()
	{
		SceneManager.LoadScene("Opciones");
	}

	// Tu función de Salir que ya funciona
	public void SalirJuego()
	{
		Debug.Log("El botón funciona. Saliendo del juego...");
#if UNITY_EDITOR
		UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
	}
}