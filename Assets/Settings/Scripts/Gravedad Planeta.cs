using UnityEngine;

public class GravedadPlaneta : MonoBehaviour
{
	[Header("Ajustes de Gravedad")]
	public float fuerzaAtraccion = 5f;

	// Esta función actúa mientras un objeto esté dentro del círculo grande (Trigger)
	void OnTriggerStay2D(Collider2D otro)
	{
		// Solo atraemos al objeto que tenga la etiqueta "Player"
		if (otro.CompareTag("Player"))
		{
			// Calculamos hacia dónde está el centro del planeta
			Vector2 direccionAlCentro = (transform.position - otro.transform.position).normalized;

			// Cogemos las físicas del cohete y tiramos de él hacia nosotros
			Rigidbody2D rbCohete = otro.GetComponent<Rigidbody2D>();
			if (rbCohete != null)
			{
				rbCohete.AddForce(direccionAlCentro * fuerzaAtraccion, ForceMode2D.Force);
			}
		}
	}
}