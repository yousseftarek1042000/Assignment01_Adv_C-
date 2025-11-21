using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment01_Adv_C_
{
  
        public class FixedSizeList<T>
        {
            private T[] items;       
            private int count = 0;   

            
            public FixedSizeList(int capacity)
            {
                if (capacity <= 0)
                    throw new ArgumentException("Capacity must be greater than zero.");

                items = new T[capacity];
            }

            
            public void Add(T item)
            {
                if (count >= items.Length)
                    throw new InvalidOperationException("Cannot add more elements: The list is full.");

                items[count] = item;
                count++;
            }

            
            public T Get(int index)
            {
                if (index < 0 || index >= count)
                    throw new IndexOutOfRangeException("Invalid index: Out of range.");

                return items[index];
            }

            
            public int Count => count;

            
            public int Capacity => items.Length;
        }
    
}
