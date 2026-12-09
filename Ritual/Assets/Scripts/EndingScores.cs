using System;
using System.Collections.Generic;
using UnityEngine;
using Yarn.Unity;

public static class EndingScores
{
    [Serializable]
    private class Choice
    {
        public string id;
        public int endingOne;
        public int endingTwo;
    }

    [Serializable]
    private class SaveData
    {
        public List<Choice> choices = new List<Choice>();
    }

    private static SaveData data = new SaveData();
    private static int lastDecisiveEnding = 1;

    public static int EndingOnePoints
    {
        get;
        private set;
    }
    public static int EndingTwoPoints
    {
        get;
        private set;
    }

    [YarnCommand("ending_choice")]
    public static void RecordChoice(string id, int endingOne, int endingTwo)
    {
        if (string.IsNullOrEmpty(id) || endingOne < 0 || endingTwo < 0 || endingOne + endingTwo != 2)
        {
            throw new ArgumentException("Ending choices need an ID and two points split between the endings.");
        }

        if (HasChoice(id))
        {
            return;
        }

        data.choices.Add(new Choice { id = id, endingOne = endingOne, endingTwo = endingTwo });
        EndingOnePoints += endingOne;
        EndingTwoPoints += endingTwo;
        if (endingOne > endingTwo)
        {
            lastDecisiveEnding = 1;
        }
        else if (endingTwo > endingOne)
        {
            lastDecisiveEnding = 2;
        }
    }

    public static bool HasChoice(string id)
    {
        foreach (Choice choice in data.choices)
        {
            if (choice.id == id)
            {
                return true;
            }
        }

        return false;
    }

    public static int GetEnding()
    {
        if (EndingOnePoints > EndingTwoPoints)
        {
            return 1;
        }

        if (EndingTwoPoints > EndingOnePoints)
        {
            return 2;
        }

        return lastDecisiveEnding;
    }

    public static void Reset()
    {
        data = new SaveData();
        EndingOnePoints = 0;
        EndingTwoPoints = 0;
        lastDecisiveEnding = 1;
    }

    public static string Serialize()
    {
        return JsonUtility.ToJson(data);
    }

    public static void Restore(string json)
    {
        Reset();
        if (string.IsNullOrEmpty(json))
        {
            return;
        }

        SaveData saved = JsonUtility.FromJson<SaveData>(json);
        if (saved == null || saved.choices == null)
        {
            return;
        }

        foreach (Choice choice in saved.choices)
        {
            RecordChoice(choice.id, choice.endingOne, choice.endingTwo);
        }
    }
}
