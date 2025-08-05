using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PokemonSpawner 
{
    private Pokemon _pokemonPrefab;
    private GameObject _obstaclePrefab;
    private Vector2 _distanceInit = new Vector2(0f, 20f);
    
    private Dictionary<MapCellType, PokemonType> _pokemonTypeMap;
    public Dictionary<MapCellType, PokemonType> PokemonTypeMap => _pokemonTypeMap;

    public void CreateObstacleAt(int x, int y, Transform parentTransform, GridManager gridManager)
    {
        if (_obstaclePrefab == null)
        {
            Debug.LogError("[PokemonSpawner] Obstacle Prefab is not assigned.");
            return;
        }

        Vector3 worldPosition = gridManager.GetWorldPositionCenter(x, y);
        UnityEngine.Object.Instantiate(_obstaclePrefab, worldPosition, Quaternion.identity, parentTransform);
    }

    public Pokemon CreatePokemonAt(int x, int y, PokemonType type, Transform parentTransform, GridManager gridManager, float timeDelay = 0f)
    {
        if (_pokemonPrefab == null)
        {
            Debug.LogError("[PokemonSpawner] Pokemon Prefab is not assigned.");
            return null;
        }
        Vector3 worldPosition = gridManager.GetWorldPositionCenter(x, y);
        Pokemon pokemon = UnityEngine.Object.Instantiate(_pokemonPrefab, worldPosition, Quaternion.identity, parentTransform);
        
        pokemon.SetPosition(pokemon.GetPosition() + _distanceInit);
        pokemon.EffectShow(timeDelay, worldPosition, 0.5f);
        pokemon.OnInit(type);
        // gridManager.SetPokemonAt(new Vector2Int(x, y), pokemon);
        return pokemon;
    }
    
    public void Initialize(PokemonType[] pokemonTypes)
    {
        if (_pokemonTypeMap == null)
        {
            _pokemonTypeMap = new Dictionary<MapCellType, PokemonType>();
        }
        else
        {
            _pokemonTypeMap.Clear(); // Clear existing mappings if re-initializing
        }
        foreach (var type in pokemonTypes)
        {
            if (Enum.TryParse(type.typeId, out MapCellType mapCellType))
            {
                if (!_pokemonTypeMap.ContainsKey(mapCellType))
                {
                    _pokemonTypeMap[mapCellType] = type;
                }
                else
                {
                    Debug.LogWarning($"Duplicate Pokemon ID '{type.typeId}' found");
                }
            }
            else
            {
                Debug.LogWarning($"Invalid typeId for '{type.typeName}'");
            }
        }
    }

    public void SetPrefabs(Pokemon pokemonPrefab, GameObject obstaclePrefab)
    {
        _pokemonPrefab = pokemonPrefab;
        _obstaclePrefab = obstaclePrefab;
    }
    
    public void SetPokemonSprite(Pokemon pokemon, PokemonType type)
    {
        if (pokemon == null)
        {
            Debug.LogError("[PokemonSpawner] Active Pokemon is null.");
            return;
        }
        if (type == null)
        {
            Debug.LogError("[PokemonSpawner] PokemonType is null.");
            return;
        }
        pokemon.OnInit(type);
    }
}