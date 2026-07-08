using UnityEngine;
using UnityEngine.SceneManagement;

public class ControlLanzamiento : MonoBehaviour
{
	[Header("Referencias")]
	public Transform puntoDisparo;
	public LineRenderer lineaTrayectoria;
	public Rigidbody2D rb;
	public Animator animador;
	public RotacionPlanetaFija scriptRotacion;

	[Header("Ajustes")]
	public float longitudLinea = 5f;
	public float fuerzaDespegue = 10f;
	private bool haDespegado = false;

	[Header("Ajustes de Rotación")]
	[Tooltip("Si el cohete vuela torcido, cambia esto. Prueba: -90, 90 o 180")]
	public float desfaseRotacion = -90f;

	[HideInInspector] public bool haChocado = false;

	// NUEVAS VARIABLES ESTÁTICAS: Solo guardamos la posición y el nivel
	private static Vector3 posicionGuardada;
	private static bool hayPosicionGuardada = false;
	private static int nivelDePosicion = -1;
	

	// NUEVO: El "cable" para conectar el otro script a mano

	void Start()
	{
		// Configuramos la línea para que solo use 2 puntos (inicio y fin)
		lineaTrayectoria.positionCount = 2;

		int nivelActual = SceneManager.GetActiveScene().buildIndex;

		// Recuperamos la posición SOLO si estamos reiniciando el mismo nivel
		if (hayPosicionGuardada && nivelDePosicion == nivelActual)
		{
			transform.position = posicionGuardada;
			// ¡FANTASMA ELIMINADO! Ya no modificamos la rotación aquí.
		}
	}

	void Update()
	{
		// Mientras no hayamos despegado, actualizamos la posición de la línea
		if (!haDespegado)
		{
			DibujarLinea();
		}
		else
		{
			// Si ya estamos volando, orientamos el morro del cohete
			AlinearConVelocidad();
		}
	}

	void DibujarLinea()
	{
		lineaTrayectoria.enabled = true;
		Vector3 inicio = puntoDisparo.position;
		Vector3 fin = puntoDisparo.position + (puntoDisparo.up * longitudLinea);
		inicio.z = 0f;
		fin.z = 0f;
		lineaTrayectoria.SetPosition(0, inicio);
		lineaTrayectoria.SetPosition(1, fin);
	}

	// Esta función se llama desde tu botón del Canvas
	public void Despegar()
	{
		haDespegado = true;

		// 1. Guardamos la posición exacta y el nivel
		posicionGuardada = transform.position;
		hayPosicionGuardada = true;
		nivelDePosicion = SceneManager.GetActiveScene().buildIndex;

		// 2. Le damos un "toque" al otro script para que guarde sus ángulos limpios
		// Usamos el "cable" que hemos creado arriba para evitar el NullReferenceException
		if (scriptRotacion != null)
		{
			scriptRotacion.GuardarMemoriaGiro();
		}
		else
		{
			Debug.LogError("¡OJO! Se te ha olvidado arrastrar el script de rotación al hueco del Inspector");
		}

		// 3. Apagamos la línea guía visual
		lineaTrayectoria.enabled = false;

		// 4. Desenganchamos el cohete del planeta o base
		transform.SetParent(null);

		// 5. Le aplicamos la fuerza física para que salga volando
		rb.AddForce(puntoDisparo.up * fuerzaDespegue, ForceMode2D.Impulse);

		// 6. Reproducimos la animación
		animador.Play("Animacion cohete");
	}

	void AlinearConVelocidad()
	{
		if (rb != null && rb.linearVelocity.sqrMagnitude > 0.1f)
		{
			float angulo = Mathf.Atan2(rb.linearVelocity.y, rb.linearVelocity.x) * Mathf.Rad2Deg;
			transform.rotation = Quaternion.Euler(0, 0, angulo + desfaseRotacion);
		}
	}

	void OnBecameInvisible()
	{
		if (haDespegado && !haChocado)
		{
			SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
		}
	}
}