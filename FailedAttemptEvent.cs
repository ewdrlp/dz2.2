using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal class FailedAttemptEvent : IJournalEntry
    {
        public string OperationType { get; set; }
        public char? Shelf {  get; set; }
        public int? Slot { get; set; }
        public string Reason { get; set; }
        public DateTime Timestamp { get; set; }
        public FailedAttemptEvent(string operationType, char? shelf, int? slot, string reason, DateTime timestamp)
        {
            OperationType = operationType;
            Shelf = shelf;
            Slot = slot;
            Reason = reason;
            Timestamp = timestamp;
        }
        public string ToLogLine()
        {
            string shelfStr = Shelf.HasValue ? Shelf.Value.ToString() : "";
            string slotStr = Slot.HasValue ? Slot.Value.ToString() : "";
            return $"{OperationType}|{shelfStr}|{slotStr}|{Reason}|{Timestamp:o}";
        }
        public string ToScreenLine()
        {
            string location = "";
            if (Shelf.HasValue && Slot.HasValue)
                location = $" | полка {Shelf.Value} слот {Slot.Value}";
            else if (Shelf.HasValue)
                location = $" | полка {Shelf.Value}";

            return $"Неудача | {OperationType}{location} | причина: {Reason}";
        }

        public static FailedAttemptEvent FromLogLine(string line)
        {
            string[] parts = line.Split('|');
            if (parts.Length != 5)
                throw new ArgumentException($"Некорректная строка лога: {line}");

            string operationType = parts[0];
            char? shelf = string.IsNullOrEmpty(parts[1]) ? (char?)null : parts[1][0];
            int? slot = string.IsNullOrEmpty(parts[2]) ? (int?)null : int.Parse(parts[2]);
            string reason = parts[3];
            DateTime timestamp = DateTime.Parse(parts[4]);

            return new FailedAttemptEvent(operationType, shelf, slot, reason, timestamp);
        }
    }
}
