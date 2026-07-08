using UnityEngine;
using UnityEngine.SceneManagement;

public class NavegacionEscenas : MonoBehaviour
{
	// Esta función pide un texto (string) en lugar de un número
	public void CargarEscenaPorNombre(string nombreDeLaEscena)
	{
		Debug.Log("Viajando a la escena: " + nombreDeLaEscena);
		SceneManager.LoadScene(nombreDeLaEscena);
	}
}
