using System.Security.Cryptography;

namespace ConsoleApp2
{
    public class Node
    {
        public string Value;      // Значение
        public Node Next;     // Ссылка

        public Node(string value)
        {
            Value = value;
            Next = null;
        }
    }

    public class QueueList
    {
        private Node head;

        public QueueList()
        {
            head = null;
        }

        public void AddNode(string data)
        {
            // Добавление узла в конец
            Node newNode = new Node(data);
            
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                Node current = head;
                while (current.Next != null)
                {
                    current = current.Next;
                }
                current.Next = newNode;
            }
        }

        public void RemoveNode()
        {
            // Удаление узла из начала
            if (head == null)
            {
                Console.WriteLine("Очередь пуста, удаление невозможно!");
            } 
            else
            {
                head = head.Next;    
            }
        }

        public string getNode()
        {
            // Получение первого элемента очереди
            if (head == null) return "None";
            else return head.Value;
        }

        public int getLen()
        {
            // Получение длинны            
            if (head == null)
            {
                return 0;
            }
            else
            {
                Node current = head;
                int len = 1;
                while (current.Next != null)
                {
                    current = current.Next;
                    len += 1;
                }
                return len;
            }
        }

        public void BuildFromArray(string[] data)
        {
            foreach (string word in data)
            {
                AddNode(word);
            }
        } 

        public void PrintQueue()
        {
            // Вывод очереди
            if (head == null)
            {
                Console.WriteLine("{}");
            }

            else if (head != null && head.Next == null)
            {
                Console.WriteLine("Начало {" + head.Value + "} конец");
            }

            else
            {
                Node current = head;
                Console.Write("Начало {");
                while (current.Next != null)
                {
                    Console.Write(current.Value + " - ");
                    current = current.Next;
                }
                Console.Write(current.Value);
                Console.Write("} Конец");
                Console.WriteLine();
            }
        }

        public void Clear()
        {
            // Очистка очереди
            head = null;
        }

        public void Check()
        {
            // Проверка очереди на пустоту
            if (head != null)
                Console.WriteLine("Очередь не пустая");
            else 
                Console.WriteLine("Очередь пустая");
        }
    }
}