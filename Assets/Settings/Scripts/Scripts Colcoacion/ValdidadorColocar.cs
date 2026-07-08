using UnityEngine;

public class GestorColocacionPlanetas : MonoBehaviour
{
	public static GestorColocacionPlanetas Instancia;

	[Header("Ajustes de Validación")]
	public LayerMask capasProhibidas;

	void Awake()
	{
		if (Instancia == null) Instancia = this;
	}

	public bool EsPosicionValida(Vector2 posicionMundo, float radioPlaneta)
	{
		Collider2D colisionDetectada = Physics2D.OverlapCircle(posicionMundo, radioPlaneta, capasProhibidas);

		if (colisionDetectada != null)
		{
			Debug.Log("? Posición inválida. El escáner ha chocado contra: " + colisionDetectada.gameObject.name);
			return false;
		}

		return true;
	}

	// La función actualizada que ahora pide 3 parámetros
	public void ColocarPlanetaDefinitivo(GameObject prefabReal, Vector2 posicionMundo, GameObject ranuraUI)
	{
		GameObject nuevoPlaneta = Instantiate(prefabReal, posicionMundo, Quaternion.identity);

		// Buscamos el nuevo script en el planeta instanciado
		PlanetaMundoInteractuable scriptPlaneta = nuevoPlaneta.GetComponent<PlanetaMundoInteractuable>();
		if (scriptPlaneta != null)
		{
			scriptPlaneta.ranuraUIOrigen = ranuraUI; // Le guardamos su billete de vuelta
		}
	}
}