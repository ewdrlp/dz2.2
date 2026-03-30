using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal class MovedEvent : IJournalEntry
    {
        public char SourceShelf { get; set; }
        public int SourceSlot { get; set; }
        public char DestShelf { get; set; }
        public int DestSlot { get; set; }
        public string ProductName { get; set; }
        public DateTime Timestamp { get; set; }
        public MovedEvent (char sourceShelf, int sourceSlot, char destShelf, int destSlot, string productName, DateTime timestamp)
        {
            SourceShelf = sourceShelf;
            SourceSlot = sourceSlot;
            DestShelf = destShelf;
            DestSlot = destSlot;
            ProductName = productName;
            Timestamp = timestamp;

        }
        public string ToLogLine()
        {
            return $"{SourceShelf}|{SourceSlot}|{DestShelf}|{DestSlot}|{ProductName}|{Timestamp:o}";
        }

        public string ToScreenLine()
        {
            return $"Перенос | с {SourceShelf}:{SourceSlot} на {DestShelf}:{DestSlot} | товар «{ProductName}»";
        }
        public static MovedEvent FromLogLine(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length != 6)
                throw new ArgumentException($"Некорректная строка лога: {line}");

            char sourceShelf = parts[0][0];
            int sourceSlot = int.Parse(parts[1]);
            char destShelf = parts[2][0];
            int destSlot = int.Parse(parts[3]);
            string productName = parts[4];
            DateTime timestamp = DateTime.Parse(parts[5]);

            return new MovedEvent(sourceShelf, sourceSlot, destShelf, destSlot, productName, timestamp);
        }
    }
}
