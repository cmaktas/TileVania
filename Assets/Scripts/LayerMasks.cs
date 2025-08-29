using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Projedeki layer mask'leri enum ile yönetmeyi sağlayan yardımcı sınıf.
/// Performans ve type-safety için kullanılabilir.
/// </summary>
public static class LayerMasks
{
    public enum Layer
    {
        Ground,
        Ladder,
        Player,
        Enemy,
        Spikes,
        Water,
        Background,
        Mushroom,
        Coin
        // Gerekirse buraya başka layer'lar da eklenebilir
    }

    private static readonly Dictionary<Layer, int> _layerIndices = new()
    {
        { Layer.Ground, LayerMask.NameToLayer("Ground") },
        { Layer.Ladder, LayerMask.NameToLayer("Ladder") },
        { Layer.Player, LayerMask.NameToLayer("Player") },
        { Layer.Enemy, LayerMask.NameToLayer("Enemy") },
        { Layer.Spikes, LayerMask.NameToLayer("Spikes") },
        { Layer.Water, LayerMask.NameToLayer("Water") },
        { Layer.Background, LayerMask.NameToLayer("Background") },
        { Layer.Mushroom, LayerMask.NameToLayer("Mushroom") },
        { Layer.Coin, LayerMask.NameToLayer("Coin") }
    };

    private static readonly Dictionary<Layer, LayerMask> _layerMasks = new()
    {
        { Layer.Ground, LayerMask.GetMask("Ground") },
        { Layer.Ladder, LayerMask.GetMask("Ladder") },
        { Layer.Player, LayerMask.GetMask("Player") },
        { Layer.Enemy, LayerMask.GetMask("Enemy") },
        { Layer.Spikes, LayerMask.GetMask("Spikes") },
        { Layer.Water, LayerMask.GetMask("Water") },
        { Layer.Background, LayerMask.GetMask("Background") },
        { Layer.Mushroom, LayerMask.GetMask("Mushroom") },
        { Layer.Coin, LayerMask.GetMask("Coin") }
    };

    public static int GetLayerIndex(Layer layer)
    {
        return _layerIndices[layer];
    }

    public static LayerMask GetMask(Layer layer)
    {
        return _layerMasks[layer];
    }

    // Bu, hatalı yazımları önlemek için çok kritik:
    [RuntimeInitializeOnLoadMethod]
    private static void ValidateLayers()
    {
        foreach (var pair in _layerIndices)
        {
            if (pair.Value == -1)
            {
                Debug.LogError($"Layer not found in Unity settings: {pair.Key}");
            }
        }
    }

}
