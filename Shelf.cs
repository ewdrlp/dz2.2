using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace дз2._2
{
    internal class Shelf
    {
        private string[] _slots;
        public char Name { get; set; }
        public int Size { get; set; }

        public Shelf(char name, int size)
        {
            Name = name;
            Size = size;
            _slots = new string[size];
            for (int i = 0; i < size; i++)
            {
                _slots[i] = null;
            }
        }
        public string GetProduct(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= Size)
                throw new ArgumentOutOfRangeException(nameof(slotIndex));
            return _slots[slotIndex];
        }
        public bool PlaceProduct(int slotIndex, string productName)
        {
            if (slotIndex < 0 || slotIndex >= Size)
                throw new ArgumentOutOfRangeException(nameof(slotIndex));

            if (_slots[slotIndex] != null)
                return false;

            _slots[slotIndex] = productName;
            return true;
        }
        public string TakeProduct(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= Size)
                throw new ArgumentOutOfRangeException(nameof(slotIndex));

            string product = _slots[slotIndex];
            if (product == null)
                return null;

            _slots[slotIndex] = null;
            return product;
        }
        public bool IsSlotEmpty(int slotIndex)
        {
            if (slotIndex < 0 || slotIndex >= Size)
                throw new ArgumentOutOfRangeException(nameof(slotIndex));
            return _slots[slotIndex] == null;
        }
        public void Display()
        {
            Console.Write($"Полка {Name}: ");
            for (int i = 0; i < Size; i++)
            {
                string display = _slots[i] ?? "пусто";
                Console.Write($"[{i + 1}] {display}  ");
            }
            Console.WriteLine();
        }
        public void RestoreFromPlacedEvent(PlacedEvent placedEvent)
        {
            if (placedEvent.Shelf != Name)
                return;

            int slotIndex = placedEvent.Slot - 1;
            if (slotIndex >= 0 && slotIndex < Size)
            {
                _slots[slotIndex] = placedEvent.ProductName;
            }
        }
        public void Clear()
        {
            for (int i = 0; i < Size; i++)
            {
                _slots[i] = null;
            }
        }
    }
}
