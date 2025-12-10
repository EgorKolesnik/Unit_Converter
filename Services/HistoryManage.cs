using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace Unit_Converter
{
    public class HistoryItem
    {
        public string Category { get; set; }
        public string Value { get; set; }
        public string FromUnit { get; set; }
        public string Result { get; set; }
        public string ToUnit { get; set; }
    }

    public class HistoryManager
    {
        private const string HistoryFilePath = "history.json";
        private const int MaxHistoryItems = 10;
        private List<HistoryItem> history;

        public HistoryManager()
        {
            history = new List<HistoryItem>();
        }

        public List<HistoryItem> GetHistory()
        {
            return history;
        }

        public void AddItem(string category, string value, string fromUnit, string result, string toUnit)
        {
            var item = new HistoryItem
            {
                Category = category,
                Value = value,
                FromUnit = fromUnit,
                Result = result,
                ToUnit = toUnit
            };

            history.Insert(0, item);

            if (history.Count > MaxHistoryItems)
            {
                history.RemoveAt(MaxHistoryItems);
            }
        }

        public void Clear()
        {
            history.Clear();
        }

        public void Save()
        {
            try
            {
                string json = JsonConvert.SerializeObject(history, Formatting.Indented);
                File.WriteAllText(HistoryFilePath, json);
            }
            catch (Exception)
            {
                throw;
            }
        }

        public void Load()
        {
            try
            {
                if (File.Exists(HistoryFilePath))
                {
                    string json = File.ReadAllText(HistoryFilePath);
                    var loadedHistory = JsonConvert.DeserializeObject<List<HistoryItem>>(json);
                    if (loadedHistory != null)
                    {
                        history = loadedHistory;
                        if (history.Count > MaxHistoryItems)
                        {
                            history = history.GetRange(0, MaxHistoryItems);
                        }
                    }
                }
            }
            catch (Exception)
            {
                history = new List<HistoryItem>();
                throw;
            }
        }
    }
}
