using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Clase encargada de almacenar el modelo de datos y la información individual de cada pokemon
// Se aplica conceptos de POO al encapsular las propiedades del objeto.

public class PokemonData : MonoBehaviour
{
    [Header("Información de la Pokédex")]
    [Tooltip("Nobre oficial del Pokémon")]
    public string pokemonName;

    [Tooltip("Tipo o elemento del Pokémon")]
    public string pokemonType;

    [TextArea(3, 5)]
    [Tooltip("Descripción breve que se mostrará en la interfaz grafica")]
    public string pokemonDescription;

    [Header("Efectos de audio")]
    [Tooltip("Clip de sonido con el grito caracteristico del pokemon")]
    public AudioClip pokemonCry;

}
