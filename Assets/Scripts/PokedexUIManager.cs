using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controla la visualización, actualización y ocultamiento de la interfaz gráfica de la Pokédex.
/// Versión blindada contra referencias vacías para pruebas de desarrollo.
/// </summary>
public class PokedexUIManager : MonoBehaviour
{
    public static PokedexUIManager Instance { get; private set; }

    [Header("Componentes de la Interfaz")]
    [Tooltip("Panel principal que contiene los elementos visuales de la Pokédex")]
    public GameObject pokedexPanel;

    [Tooltip("Componente de texto para el nombre del Pokémon")]
    public TMPro.TextMeshProUGUI nameText;

    [Tooltip("Componente de texto para el tipo elemental")]
    public TMPro.TextMeshProUGUI typeText;

    [Tooltip("Componente de texto para la descripción biográfica")]
    public TMPro.TextMeshProUGUI descriptionText;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        // Ejecutamos la ocultación de forma segura verificando si el panel existe
        if (pokedexPanel != null)
        {
            OcultarPokedex();
        }
    }

    public void MostrarPokedex(string nombre, string tipo, string descripcion)
    {
        if (nameText != null) nameText.text = nombre;
        if (typeText != null) typeText.text = tipo;
        if (descriptionText != null) descriptionText.text = descripcion;
        
        // Activamos de forma segura
        if (pokedexPanel != null)
        {
            pokedexPanel.SetActive(true);
        }
        else
        {
            Debug.LogWarning($"[Pokédex Alerta] Datos recibidos en el Editor: {nombre} ({tipo}). El panel visual no está asignado aún.");
        }
    }

    public void OcultarPokedex()
    {
        if (pokedexPanel != null)
        {
            pokedexPanel.SetActive(false);
        }
    }
}