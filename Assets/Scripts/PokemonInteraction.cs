using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Gestiona la detección de interacciones tactilares en los dispositivos moviles mediante el Raycast
// Detecta componentes de tipo PokemonData y actica sus respuestas fisicas.
/// <summary>
/// Núcleo del sistema de interacción táctil. Procesa toques únicos (Raycast) y deslizamientos (Swipes) en pantalla.
/// </summary>
public class PokemonInteraction : MonoBehaviour
{
    private Camera mainCamera;
    private AudioSource audioSource;

    // Variables de control analítico para el Swipe móvil
    private Vector2 posicionInicialTouch;
    private Vector2 posicionFinalTouch;
    private float umbralMinimoSwipe = 50f; // Distancia mínima en píxeles para validar un deslizamiento

    [Header("Configuración del Rastreo")]
    [Tooltip("Capa física opcional si se desea optimizar la colisión del Raycast")]
    public LayerMask capaPokemon;

    private void Start()
    {
        mainCamera = Camera.main;
        audioSource = GetComponent<AudioSource>();
        if (audioSource == null)
        {
            audioSource = gameObject.AddComponent<AudioSource>();
        }
    }

    private void Update()
    {
        // gestiona el entorno del movil 
        if (Input.touchCount > 0)
        {
            Touch toque = Input.GetTouch(0);

            switch (toque.phase)
            {
                case TouchPhase.Began:
                    posicionInicialTouch = toque.position;
                    break;

                case TouchPhase.Ended:
                    posicionFinalTouch = toque.position;
                    AnalizarEntradaTactil(toque);
                    break;
            }
        }

        // para el testing en el PC declaramos las teclas A y D
        #if UNITY_EDITOR
        if (Input.GetMouseButtonDown(0))
        {
            ProcesarToqueRaycast(Input.mousePosition);
        }

        // Detecta la tecla D para avanzar evolución
        if (Input.GetKeyDown(KeyCode.D))
        {
            NotificarCambioEvolucion(true);
        }
        
        // Detecta la tecla A para retroceder evolución
        if (Input.GetKeyDown(KeyCode.A))
        {
            NotificarCambioEvolucion(false);
        }
        #endif
    }

    /// <summary>
    /// Clasifica matemáticamente si el movimiento del usuario constituyó un toque simple o un swipe horizontal.
    /// </summary>
    private void AnalizarEntradaTactil(Touch toque)
    {
        float magnitudHorizontal = posicionFinalTouch.x - posicionInicialTouch.x;
        float magnitudVertical = posicionFinalTouch.y - posicionInicialTouch.y;

        // Evaluamos si el movimiento fue predominantemente horizontal y superó el umbral
        if (Mathf.Abs(magnitudHorizontal) > Mathf.Abs(magnitudVertical) && Mathf.Abs(magnitudHorizontal) > umbralMinimoSwipe)
        {
            // Determina la dirección del Swipe
            bool esHaciaDerecha = magnitudHorizontal > 0;
            NotificarCambioEvolucion(esHaciaDerecha);
        }
        else
        {
            // Si el dedo apenas se desplazó, se procesa como un toque simple en la posición inicial
            ProcesarToqueRaycast(posicionInicialTouch);
        }
    }

    /// <summary>
    /// Lanza un rayo tridimensional enfocado en extraer los datos del Pokémon e invocar la interfaz.
    /// </summary>
    private void ProcesarToqueRaycast(Vector2 posicionPantalla)
    {
        Ray rayo = mainCamera.ScreenPointToRay(posicionPantalla);
        RaycastHit hit;

        if (Physics.Raycast(rayo, out hit))
        {
            PokemonData pokemon = hit.collider.GetComponent<PokemonData>();

            if (pokemon != null)
            {
                // Reproduce el grito del Pokémon detectado
                if (pokemon.pokemonCry != null && audioSource != null)
                {
                    audioSource.PlayOneShot(pokemon.pokemonCry);
                }

                // Inyecta dinámicamente los datos en la interfaz gráfica y la despliega
                if (PokedexUIManager.Instance != null)
                {
                    PokedexUIManager.Instance.MostrarPokedex(pokemon.pokemonName, pokemon.pokemonType, pokemon.pokemonDescription);
                }
            }
        }
    }

    /// <summary>
    /// Busca los gestores de evolución activos de los ImageTargets actualmente visibles para aplicar la transición.
    /// </summary>
    private void NotificarCambioEvolucion(bool esHaciaDerecha)
    {
        // Buscamos los gestores de evolución en la escena
        EvolutionManager[] gestores = FindObjectsOfType<EvolutionManager>();

        foreach (EvolutionManager gestor in gestores)
        {
            if (gestor != null)
            {
                // Extraemos el componente de Vuforia que controla el tracking real de la carta
                Vuforia.ImageTargetBehaviour targetBehaviour = gestor.transform.parent.GetComponent<Vuforia.ImageTargetBehaviour>();
                
                // VALIDACIÓN DE PRECISIÓN MILITAR: Solo cambiamos si la cámara web está mirando la carta física en este instante
                if (targetBehaviour != null && targetBehaviour.TargetStatus.Status == Vuforia.Status.TRACKED)
                {
                    gestor.CambiarEvolucion(esHaciaDerecha);
                    Debug.Log($"[Pokédex Transición Exitosa] Evolución rotada en la carta visible: {gestor.transform.parent.name}");
                }
            }
        }
    }
}