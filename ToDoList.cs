using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo02
{
    internal class ToDoList
    {
        private string[] _tasks;
        private int _count = 0;

        public ToDoList(int capacity)
        {
            _tasks = new string[capacity];
        }
        public int Count => _count;
        public string? this[int index]
        {
            get
            {
                if (index >= 0 && index < _tasks.Length)//cheak first
                    return _tasks[index];
                return null; 
            }
            set
            {
                if (index >= 0 && index < _tasks.Length)
                {
                    if (_tasks[index] == null) //cheak first
                        _count++;
                    _tasks[index] = value!; // set 
                }
            }
        }
    }
}

