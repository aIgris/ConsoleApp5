
using System;
using System.Collections;
using System.Collections.Generic;

namespace LibraryManager
{
    public class BookNode
    {
        public Book Data { get; set; }
        public BookNode Next { get; set; }
        public BookNode Previous { get; set; }

        public BookNode(Book data)
        {
            Data = data;
            Next = null;
            Previous = null;
        }
    }

    public class BookLinkedList : IEnumerable<Book>
    {
        private BookNode _head;
        private BookNode _tail;
        private int _count;

        public DateTime InitDate { get; private set; }
        public int Count => _count;

        public BookLinkedList()
        {
            _head = null;
            _tail = null;
            _count = 0;
            InitDate = DateTime.Now;
        }

        public void Add(Book book)
        {
            var newNode = new BookNode(book);

            if (_head == null)
            {
                _head = newNode;
                _tail = newNode;
            }
            else
            {
                _tail.Next = newNode;
                newNode.Previous = _tail;
                _tail = newNode;
            }

            _count++;
        }

        public void InsertSorted(Book book)
        {
            var newNode = new BookNode(book);

            if (_head == null || book.CompareTo(_head.Data) < 0)
            {
                newNode.Next = _head;
                if (_head != null)
                    _head.Previous = newNode;
                _head = newNode;
                if (_tail == null)
                    _tail = newNode;
            }
            else
            {
                var current = _head;
                while (current.Next != null && current.Next.Data.CompareTo(book) < 0)
                {
                    current = current.Next;
                }

                newNode.Next = current.Next;
                newNode.Previous = current;

                if (current.Next != null)
                    current.Next.Previous = newNode;
                else
                    _tail = newNode;

                current.Next = newNode;
            }

            _count++;
        }

        public BookNode FindById(int id)
        {
            var current = _head;
            while (current != null)
            {
                if (current.Data.Id == id)
                    return current;
                current = current.Next;
            }
            return null;
        }

        public bool RemoveById(int id)
        {
            var node = FindById(id);
            if (node == null)
                return false;

            if (node.Previous != null)
                node.Previous.Next = node.Next;
            else
                _head = node.Next;

            if (node.Next != null)
                node.Next.Previous = node.Previous;
            else
                _tail = node.Previous;

            _count--;
            return true;
        }

        public void Clear()
        {
            _head = null;
            _tail = null;
            _count = 0;
        }

        public IEnumerator<Book> GetEnumerator()
        {
            var current = _head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }

        public List<Book> ToList()
        {
            var list = new List<Book>();
            foreach (var book in this)
            {
                list.Add(book);
            }
            return list;
        }
    }
}

