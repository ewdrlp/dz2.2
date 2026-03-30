using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal class Programo
    {
        private const int SLOT_SIZE = 5;

        private static Journal<PlacedEvent> _placedJournal = new Journal<PlacedEvent>();
        private static Journal<TakenEvent> _takenJournal = new Journal<TakenEvent>();
        private static Journal<MovedEvent> _movedJournal = new Journal<MovedEvent>();
        private static Journal<FailedAttemptEvent> _failedJournal = new Journal<FailedAttemptEvent>();
        private static ShelfManager _shelfManager;

        static void Main(string[] args)
        {
            _shelfManager = new ShelfManager(SLOT_SIZE);
            LoadJournals();
            _shelfManager.RestoreFromJournal(_placedJournal);
            _shelfManager.DisplayShelves();
            bool exit = false;
            while (!exit)
            {
                int choice = ConsoleHelp.ShowMenuAndGetChoice();
                Console.WriteLine();

                switch (choice)
                {
                    case 1:
                        PlaceProduct();
                        break;
                    case 2:
                        TakeProduct();
                        break;
                    case 3:
                        MoveProduct();
                        break;
                    case 4:
                        ShowJournals();
                        break;
                    case 5:
                        exit = true;
                        break;
                }

                if (!exit)
                {
                    _shelfManager.DisplayShelves();
                }
            }
            SaveJournals();
        }
        static void LoadJournals()
        {
            _placedJournal.LoadFromFile("placed.log", PlacedEvent.FromLogLine);
            _takenJournal.LoadFromFile("taken.log", TakenEvent.FromLogLine);
            _movedJournal.LoadFromFile("moved.log", MovedEvent.FromLogLine);
            _failedJournal.LoadFromFile("failed.log", FailedAttemptEvent.FromLogLine);

            Console.WriteLine($"Загружено размещений: {_placedJournal.Entries.Count}");
            Console.WriteLine($"Загружено изъятий: {_takenJournal.Entries.Count}");
            Console.WriteLine($"Загружено перемещений: {_movedJournal.Entries.Count}");
            Console.WriteLine($"Загружено неудачных попыток: {_failedJournal.Entries.Count}");
            Console.WriteLine();
        }
        static void SaveJournals()
        {
            _placedJournal.SaveToFile("placed.log");
            _takenJournal.SaveToFile("taken.log");
            _movedJournal.SaveToFile("moved.log");
            _failedJournal.SaveToFile("failed.log");
        }
        static void PlaceProduct()
        {
            char shelf = ConsoleHelp.GetShelf("Полка (A или B): ");
            int slot = ConsoleHelp.GetIntInRange($"Номер слота (1-{SLOT_SIZE}): ", 1, SLOT_SIZE);
            string productName = ConsoleHelp.GetNonEmptyString("Название товара: ");

            var result = _shelfManager.TryPlace(shelf, slot, productName);

            if (result.success)
            {
                var placedEvent = new PlacedEvent(shelf, slot, productName, DateTime.Now);
                _placedJournal.Add(placedEvent);
            }
            else
            {
                Console.WriteLine($"Нельзя положить: {result.error}");
                var failedEvent = new FailedAttemptEvent(
                    "Положить", shelf, slot, result.error, DateTime.Now);
                _failedJournal.Add(failedEvent);
            }
        }
        static void TakeProduct()
        {
            char shelf = ConsoleHelp.GetShelf("Полка (A или B): ");
            int slot = ConsoleHelp.GetIntInRange($"Номер слота (1-{SLOT_SIZE}): ", 1, SLOT_SIZE);

            var result = _shelfManager.TryTake(shelf, slot);

            if (result.success)
            {
                var takenEvent = new TakenEvent(shelf, slot, result.product, DateTime.Now);
                _takenJournal.Add(takenEvent);
                Console.WriteLine($"Забран товар: {result.product}");
            }
            else
            {
                Console.WriteLine($"Нельзя забрать: {result.error}");
                var failedEvent = new FailedAttemptEvent(
                    "Забрать", shelf, slot, result.error, DateTime.Now);
                _failedJournal.Add(failedEvent);
            }
        }
        static void MoveProduct()
        {
            char sourceShelf = ConsoleHelp.GetShelf("Полка-источник (A или B): ");
            int sourceSlot = ConsoleHelp.GetIntInRange($"Слот-источник (1-{SLOT_SIZE}): ", 1, SLOT_SIZE);
            char destShelf = ConsoleHelp.GetShelf("Полка-назначение (A или B): ");
            int destSlot = ConsoleHelp.GetIntInRange($"Слот-назначение (1-{SLOT_SIZE}): ", 1, SLOT_SIZE);

            var result = _shelfManager.TryMove(sourceShelf, sourceSlot, destShelf, destSlot);

            if (result.success)
            {
                var movedEvent = new MovedEvent(
                    sourceShelf, sourceSlot, destShelf, destSlot, result.product, DateTime.Now);
                _movedJournal.Add(movedEvent);
                Console.WriteLine($"Перемещен товар: {result.product}");
            }
            else
            {
                Console.WriteLine($"Нельзя переместить: {result.error}");
                var failedEvent = new FailedAttemptEvent(
                    "Перенести", null, null, result.error, DateTime.Now);
                _failedJournal.Add(failedEvent);
            }
        }
        static void ShowJournals()
        {
            Console.WriteLine("\n Размещения");
            if (_placedJournal.Entries.Count == 0)
                Console.WriteLine("(пусто)");
            else
            {
                foreach (var entry in _placedJournal.Entries)
                    Console.WriteLine(entry.ToScreenLine());
            }

            Console.WriteLine("\n Изъятия");
            if (_takenJournal.Entries.Count == 0)
                Console.WriteLine("(пусто)");
            else
            {
                foreach (var entry in _takenJournal.Entries)
                    Console.WriteLine(entry.ToScreenLine());
            }
            Console.WriteLine("\n Переносы");
            if (_movedJournal.Entries.Count == 0)
                Console.WriteLine("(пусто)");
            else
            {
                foreach (var entry in _movedJournal.Entries)
                    Console.WriteLine(entry.ToScreenLine());
            }

            Console.WriteLine("\n Неуспешные попытки");
            if (_failedJournal.Entries.Count == 0)
                Console.WriteLine("(пусто)");
            else
            {
                foreach (var entry in _failedJournal.Entries)
                    Console.WriteLine(entry.ToScreenLine());
            }

            Console.WriteLine();
        }
    }
}
