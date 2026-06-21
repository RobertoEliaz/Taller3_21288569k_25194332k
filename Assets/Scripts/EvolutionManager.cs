using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Controla el ciclo de activacion y desactivacion de la jerarquia de las evoluaciones de un ImageTarget
public class EvolutionManager : MonoBehaviour
{
    [Header("Evoluciones")]
    [Tooltip("Arreglo indexado con los modelos 3D en orden cronologico")]
    public GameObject[] evoluciones;

    // Indice que indicara la evolucion del pokemon
    private int indiceActual = 0;

    private void start()
    {
        InicializarCadena();
    }

    // Garantiza que al iniciar el escaneo solo del pokemon base este visible en la escena inicial 
    public void InicializarCadena()
    {
        indiceActual = 0;
        for (int i=0 ; i < evoluciones.Length ; i++)
        {
            if (evoluciones[i] != null)
            {
                evoluciones[i].SetActive(i==0);   
            }
        }
    }

    // Retorna el componente de datos del pokemon que se encontro visible
    public PokemonData ObtenerPokemonActual()
    {
        if (evoluciones[indiceActual] != null)
        {
            return evoluciones[indiceActual].GetComponent<PokemonData>();
        }
        return null;
    }

    // Nos permitira avanzar en la linea evolutiva del pokemon segun la direccion del deslizamiento
    public void CambiarEvolucion(bool haciaDerecha)
    {
        // Desactivamos el modelo que estaba visible
        evoluciones[indiceActual].SetActive(false);

        if (haciaDerecha)
        {
            // Avanza a la siguiente evolución en bucle cíclico
            indiceActual = (indiceActual + 1) % evoluciones.Length;
        }
        else
        {
            // Retrocede a la evolución anterior de forma segura
            indiceActual--;
            if (indiceActual < 0)
            {
                indiceActual = evoluciones.Length - 1;
            }
        }

        // Activamos el nuevo modelo de la evolución correspondiente
        evoluciones[indiceActual].SetActive(true);
        
        // Si la Pokédex estaba abierta, refrescamos la información de inmediato de forma dinámica
        PokemonData nuevoPokemon = ObtenerPokemonActual();
        if (nuevoPokemon != null && PokedexUIManager.Instance != null && PokedexUIManager.Instance.pokedexPanel.activeSelf)
        {
            PokedexUIManager.Instance.MostrarPokedex(nuevoPokemon.pokemonName, nuevoPokemon.pokemonType, nuevoPokemon.pokemonDescription);
        }
    }


}   
