using System.Security.Cryptography;

namespace ConsoleApp4
{
    public class Node
    {
        public int Value;     
        public Node Next;     
        public Node Prev;

        public Node(int value)
        {
            Value = value;
            Next = null;
        }
    }

    public class DeckList
    {
        private Node head;  
        private Node tail;  

        public DeckList()
        {
            head = null;
            tail = null;
        }

        // Добавление в начало
        public void AddNodeFirst(int data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                newNode.Next = head;
                head.Prev = newNode;
                head = newNode;
            }
        }

        // Добавление в конец
        public void AddBack(int data)
        {
            Node newNode = new Node(data);

            if (head == null)
            {
                head = newNode;
                tail = newNode;
            }
            else
            {
                tail.Next = newNode;
                newNode.Prev = tail;
                tail = newNode;
            }
        }

        // Удаление из начала
        public void RemoveNodeStart()
        {
            if (head == null) return;

            if (head == tail)
            {
                head = null;
                tail = null;
            }
            else
            {
                head = head.Next;
                head.Prev = null;
            }
        }

        // Удаление из конца
        public void RemoveNodeLast()
        {
            if (head == null) return;

            if (head == tail)
            {
                head = null;
                tail = null;
            }
            else
            {
                tail = tail.Prev;
                tail.Next = null;
            }
        }

        // Получение первого элемента
        public int GetFirstNode()
        {
            if (head == null)
                throw new InvalidOperationException("Дек пуст");
            return head.Value;
        }

        // Проверка на пустоту (true = не пуст)
        public bool CheckEmpty()
        {
            return head != null;
        }

        // Очистка
        public void Clear()
        {
            head = null;
            tail = null;
        }

        // Вывод дека
        public void PrintDeck()
        {
            Node current = head;

            if (current != null) {
                while (current != null)
                {
                    Console.Write("[");
                    Console.Write(current.Value);

                    current = current.Next;

                    if (current != null) {
                        Console.Write(" -> ");
                        Console.Write(current.Value);
                        Console.Write("] - ");
                    } else
                    {
                        Console.Write("]");
                    }
                }
                Console.WriteLine();
                Console.WriteLine();
            }

            else Console.WriteLine("[]");
        }
        
    }
}