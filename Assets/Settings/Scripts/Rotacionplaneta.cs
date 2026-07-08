using UnityEngine;
using UnityEngine.SceneManagement;

public class RotacionPlanetaFija : MonoBehaviour
{
	public float velocidadRotacion = 0.5f;
	public float rangoGiroZ = 90f;

	[Header("El Centro Absoluto (¡Ponlo a mano!)")]
	[Tooltip("Hacia dónde mira el cohete por defecto en grados. Ej: Si apunta arriba pon 0, si apunta a la derecha pon -90")]
	public float anguloCentroFijo = 0f;

	// --- Memoria súper simple ---
	private static float anguloGuardado = 0f;
	private static bool hayMemoria = false;
	private static int nivelGuardado = -1;

	private Vector3 ultimaPosicionRaton;
	private bool estaArrastrando = false;
	private float anguloActual; // Nuestro propio ángulo, sin que Unity lo convierta a 350

	void Start()
	{
		int nivelActual = SceneManager.GetActiveScene().buildIndex;

		// 1. Si morimos y recargamos este mismo nivel, recuperamos el ángulo
		if (hayMemoria && nivelGuardado == nivelActual)
		{
			anguloActual = anguloGuardado;
		}
		else
		{
			// 2. Si es partida nueva, empezamos en el centro que pusiste en el Inspector
			anguloActual = anguloCentroFijo;
		}

		// Aplicamos el giro visualmente
		transform.localEulerAngles = new Vector3(0, 0, anguloActual);
	}

	void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			estaArrastrando = true;
			ultimaPosicionRaton = Input.mousePosition;
		}

		if (Input.GetMouseButtonUp(0))
		{
			estaArrastrando = false;
		}

		if (estaArrastrando)
		{
			Vector3 deltaRaton = Input.mousePosition - ultimaPosicionRaton;
			float deltaAngulo = -(deltaRaton.x + deltaRaton.y) * velocidadRotacion;

			anguloActual += deltaAngulo;

			// EL CLAMP INFALIBLE: Siempre se basa en tu número fijo, pase lo que pase
			anguloActual = Mathf.Clamp(anguloActual, anguloCentroFijo - rangoGiroZ, anguloCentroFijo + rangoGiroZ);

			transform.localEulerAngles = new Vector3(0, 0, anguloActual);

			ultimaPosicionRaton = Input.mousePosition;
		}
	}

	// Se llama desde ControlLanzamiento justo al despegar
	public void GuardarMemoriaGiro()
	{
		anguloGuardado = anguloActual;
		hayMemoria = true;
		nivelGuardado = SceneManager.GetActiveScene().buildIndex;
	}
}