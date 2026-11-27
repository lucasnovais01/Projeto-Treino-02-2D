using System.Collections.Generic;
using UnityEngine;

// Guarda as 5 melhores pontuações no computador (PlayerPrefs),
// então elas continuam lá mesmo depois de fechar o jogo.
public static class HighScores
{
    public const int MaxEntries = 5;

    // Cada posição vira uma "gaveta" com nome próprio: HighScore_0 (1º lugar) ... HighScore_4 (5º).
    private const string KeyPrefix = "HighScore_";

    // Lê a lista salva, do maior para o menor.
    public static List<int> Load()
    {
        var scores = new List<int>();

        for (int i = 0; i < MaxEntries; i++)
        {
            string key = KeyPrefix + i;
            if (PlayerPrefs.HasKey(key))
            {
                scores.Add(PlayerPrefs.GetInt(key));
            }
        }

        return scores;
    }

    // Tenta colocar uma pontuação no Top 5.
    // Devolve a posição conquistada (0 = 1º lugar) ou -1 se não entrou.
    public static int Add(int score)
    {
        if (score <= 0) return -1;

        List<int> scores = Load();
        scores.Add(score);
        scores.Sort((a, b) => b.CompareTo(a)); // do maior para o menor

        if (scores.Count > MaxEntries)
        {
            scores.RemoveRange(MaxEntries, scores.Count - MaxEntries);
        }

        for (int i = 0; i < scores.Count; i++)
        {
            PlayerPrefs.SetInt(KeyPrefix + i, scores[i]);
        }
        PlayerPrefs.Save();

        return scores.IndexOf(score);
    }
}
