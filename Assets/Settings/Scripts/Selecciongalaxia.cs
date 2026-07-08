using UnityEngine;
using UnityEngine.SceneManagement; // OBLIGATORIO para cambiar de escena

public class SelectorGalaxias : MonoBehaviour
{
	// Esta función es pública y acepta un número entero como argumento
	public void CargarEscenaGalaxia(int numeroGalaxia)
	{
		// Construimos el nombre exacto de la escena combinando el texto fijo con el número
		// Ejemplo: "Menú galaxia " + 1 -> "Menú galaxia 1"
		string nombreEscena = "Menú galaxia " + numeroGalaxia;

		Debug.Log("Cargando: " + nombreEscena);

		// Cargamos la escena resultante
		SceneManager.LoadScene(nombreEscena);
	}
}