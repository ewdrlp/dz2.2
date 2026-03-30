using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal class PlacedEvent : IJournalEntry
    {
        public char Shelf {  get; set; }
        public int Slot { get; set; }
        public string ProductName { get; set; }
        public DateTime Timestamp { get; set; }
        public PlacedEvent (char shelf, int slot, string productName, DateTime timestamp)
        {
            Shelf = shelf;
            Slot = slot;
            ProductName = productName;
            Timestamp = timestamp;
        }
        public string ToLogLine()
        {
            return $"{Shelf}|{Slot}|{ProductName}|{Timestamp:o}";
        }
        public string ToScreenLine()
        {
            return $"Размещение | полка {Shelf} | слот {Slot} | товар «{ProductName}»";
        }
        public static PlacedEvent FromLogLine(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length != 4)
                throw new ArgumentException($"Некорректная строка лога: {line}");

            char shelf = parts[0][0];
            int slot = int.Parse(parts[1]);
            string productName = parts[2];
            DateTime timestamp = DateTime.Parse(parts[3]);

            return new PlacedEvent(shelf, slot, productName, timestamp);
        }
    }
}
