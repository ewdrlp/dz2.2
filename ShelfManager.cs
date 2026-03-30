using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal class ShelfManager
    {
        private Shelf _shelfA;
        private Shelf _shelfB;
        private int _slotSize;

        public ShelfManager(int slotSize)
        {
            _slotSize = slotSize;
            _shelfA = new Shelf('A', slotSize);
            _shelfB = new Shelf('B', slotSize);
        }
        public void DisplayShelves()
        {
            _shelfA.Display();
            _shelfB.Display();
            Console.WriteLine();
        }
        private Shelf GetShelf(char shelfName)
        {
            return shelfName == 'A' ? _shelfA : _shelfB;
        }
        public (bool success, string error) TryPlace(char shelfName, int slotNumber, string productName)
        {
            if (slotNumber < 1 || slotNumber > _slotSize)
                return (false, "неверный номер слота");
            Shelf shelf = GetShelf(shelfName);
            int slotIndex = slotNumber - 1;
            if (!shelf.IsSlotEmpty(slotIndex))
                return (false, "слот занят");
            shelf.PlaceProduct(slotIndex, productName);
            return (true, null);
        }
        public (bool success, string product, string error) TryTake(char shelfName, int slotNumber)
        {
            if (slotNumber < 1 || slotNumber > _slotSize)
                return (false, null, "неверный номер слота");
            Shelf shelf = GetShelf(shelfName);
            int slotIndex = slotNumber - 1;
            if (shelf.IsSlotEmpty(slotIndex))
                return (false, null, "слот пуст");
            string product = shelf.TakeProduct(slotIndex);
            return (true, product, null);
        }
        public (bool success, string product, string error) TryMove(
           char sourceShelf, int sourceSlot,
           char destShelf, int destSlot)
        {
            if (sourceSlot < 1 || sourceSlot > _slotSize)
                return (false, null, "неверный номер слота источника");
            if (destSlot < 1 || destSlot > _slotSize)
                return (false, null, "неверный номер слота назначения");
            Shelf source = GetShelf(sourceShelf);
            Shelf dest = GetShelf(destShelf);
            int sourceIndex = sourceSlot - 1;
            int destIndex = destSlot - 1;
            if (source.IsSlotEmpty(sourceIndex))
                return (false, null, "слот источника пуст");
            if (!dest.IsSlotEmpty(destIndex))
                return (false, null, "слот назначения занят");
            string product = source.TakeProduct(sourceIndex);
            dest.PlaceProduct(destIndex, product);
            return (true, product, null);
        }
        public void RestoreFromJournal(Journal<PlacedEvent> placedJournal)
        {
            _shelfA.Clear();
            _shelfB.Clear();
            foreach (var placedEvent in placedJournal.Entries)
            {
                if (placedEvent.Shelf == 'A')
                    _shelfA.RestoreFromPlacedEvent(placedEvent);
                else if (placedEvent.Shelf == 'B')
                    _shelfB.RestoreFromPlacedEvent(placedEvent);
            }
        }
    }
}
