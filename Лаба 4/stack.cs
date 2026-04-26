using System.Security.Cryptography;

namespace ConsoleApp3
{
    public class Node
    {
        public int P;
        public int N;      
        public Node Next;  

        public Node(int p, int n)
        {
            P = p;
            N = n;
            Next = null;
        }
    }

    public class StackList
    {
        private Node head;

        public StackList()
        {
            head = null;
        }

        // Добавление узла в начало (вершину стека)
        public void AddNode(int p, int n)
        {
            Node newNode = new Node(p, n);
            
            if (head == null)
            {
                head = newNode;
            }
            else
            {
                newNode.Next = head;
                head = newNode;
            }
        }

        //Получение первого узла
        public Node GetNode()
        {
            return head;
        }

        //Удаление узла из начала (вершины стека)
        public void RemoveNode()
        {
            if (head == null)
            {
                Console.WriteLine("Стек пуст, удаление невозможно!");
            } 
            else
            {
                head = head.Next;    
            }
        }

        // Вывод стека
        public void PrintStack()
        {
            if (head == null)
            {
                Console.WriteLine("{}");
            }

            else if (head != null && head.Next == null)
            {
                Console.WriteLine("Вершина {" + head.P + "x^" + head.N + "} дно");
            }

            else
            {
                Node current = head;
                Console.Write("Вершина {");
                while (current.Next != null)
                {
                    Console.Write(current.P + "x^" + current.N + " | ");
                    current = current.Next;
                }
                Console.Write(current.P + "x^" + current.N);
                Console.Write("} Дно");
                Console.WriteLine();
            }
        }

        // Очистка стека
        public void Clear()
        {
            head = null;
        }

        // Проверка стека на пустоту
        public void Check()
        {
            if (head != null)
                Console.WriteLine("Стек не пустой");
            else 
                Console.WriteLine("Стек пустой");
        }
    }
}