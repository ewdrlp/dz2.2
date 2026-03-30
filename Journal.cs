using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal class Journal<T> where T : IJournalEntry
    {
        private List<T> _entries = new List<T>();
        public IReadOnlyList<T> Entries => _entries;
        public void Add(T entry)
        {
            _entries.Add(entry);
        }
        public void SaveToFile(string path)
        {
            var lines = new List<string>();
            foreach (var entry in _entries)
            {
                lines.Add(entry.ToLogLine());
            }
            File.WriteAllLines(path, lines, Encoding.UTF8);
        }
        public void Clear()
        {
            _entries.Clear();
        }
        public void LoadFromFile(string path, Func<string, T> factory)
        {
            if (!File.Exists(path))
                return;

            _entries.Clear();
            string[] lines = File.ReadAllLines(path, Encoding.UTF8);

            foreach (string line in lines)
            {
                if (string.IsNullOrWhiteSpace(line))
                    continue;

                try
                {
                    T entry = factory(line);
                    _entries.Add(entry);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Ошибка при загрузке строки: {line}");
                    Console.WriteLine($"Ошибка: {ex.Message}");
                }
            }
        }
    }
}
