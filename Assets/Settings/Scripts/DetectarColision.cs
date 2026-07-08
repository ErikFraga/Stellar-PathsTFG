using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SistemaColisiones : MonoBehaviour
{
	[Header("Efectos Visuales")]
	public GameObject prefabExplosion;

	void OnCollisionEnter2D(Collision2D colision)
	{
		// Le pasamos "false" porque esto es un choque físico puro
		ProcesarImpacto(colision.gameObject, false);
	}

	void OnTriggerEnter2D(Collider2D otroCollider)
	{
		// Le pasamos "true" porque hemos atravesado una zona holográfica/invisible
		ProcesarImpacto(otroCollider.gameObject, true);
	}

	void ProcesarImpacto(GameObject objetoGolpeado, bool esTrigger)
	{
		// CASO 1: VICTORIA - Si chocamos contra la nave enemiga
		if (objetoGolpeado.CompareTag("Enemigo"))
		{
			GetComponent<ControlLanzamiento>().haChocado = true;

			if (prefabExplosion != null)
			{
				GameObject explosionGenerada = Instantiate(prefabExplosion, objetoGolpeado.transform.position, Quaternion.identity);
				Destroy(explosionGenerada, 0.25f);
			}

			Destroy(objetoGolpeado); // Destruimos al enemigo

			// NUEVO: Apagamos el cohete en vez de destruirlo e iniciamos el salto de nivel
			ApagarCohete();
			StartCoroutine(PasarSiguienteNivelConDelay());
		}

		// CASO 2: FALLO - Si chocamos contra un meteorito O contra el PLANETA
		else if (objetoGolpeado.CompareTag("Meteorito") || (objetoGolpeado.CompareTag("Planeta") && esTrigger == false))
		{
			GetComponent<ControlLanzamiento>().haChocado = true;

			if (prefabExplosion != null)
			{
				GameObject explosionGenerada = Instantiate(prefabExplosion, transform.position, Quaternion.identity);
				Destroy(explosionGenerada, 0.25f);
			}

			StartCoroutine(ReiniciarConDelay());
			ApagarCohete();
		}
	}

	// Corrutina original para cuando fallas (Recarga la escena actual)
	IEnumerator ReiniciarConDelay()
	{
		yield return new WaitForSeconds(1f);
		SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
	}

	// NUEVA CORRUTINA: Gestiona el paso del nivel 1 al 7 y luego al menú
	IEnumerator PasarSiguienteNivelConDelay()
	{
		yield return new WaitForSeconds(1.5f); // Tiempo para disfrutar de la explosión

		string nombreEscenaActual = SceneManager.GetActiveScene().name;
		string numeroTexto = nombreEscenaActual.Replace("Lvl ", "");

		if (int.TryParse(numeroTexto, out int numeroActual))
		{
			if (numeroActual < 7)
			{
				int siguienteNivel = numeroActual + 1;
				SceneManager.LoadScene("Lvl " + siguienteNivel);
			}
			else
			{
				// Si completas el Lvl 7, vuelves al menú principal
				SceneManager.LoadScene("Menú seleccion");
			}
		}
		else
		{
			Debug.LogError("Cuidado: El nombre de la escena no es 'Lvl x'.");
		}
	}

	void ApagarCohete()
	{
		if (GetComponent<SpriteRenderer>() != null)
			GetComponent<SpriteRenderer>().enabled = false;

		if (GetComponent<Rigidbody2D>() != null)
			GetComponent<Rigidbody2D>().simulated = false;

		if (GetComponent<LineRenderer>() != null)
			GetComponent<LineRenderer>().enabled = false;
	}
}