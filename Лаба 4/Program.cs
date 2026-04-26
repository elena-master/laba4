//4.1.3 Пусть дан текстовый файл А. Перепишите его содержимое в файл В, удалив при этом слова,длина которых меньше заданной.
//4.2.12 Вычислять значение многочлена P(x) в точке x .
//4.3.3 То же, что и предыдущая задача. Дополнительно организовать разделение исходного дека на
//два, один из которых содержит отрицательные числа, а другой – положительные.


using System;
using ConsoleApp2;
using ConsoleApp3;
using ConsoleApp4;

namespace ConsoleApp1
{
    class Program
    {
        // Обработка ввода чисел меню
        static int get_choice(string message) {
            int number = -1;
            bool flag = false;
            while (!flag) {
                Console.Write(message);
                string data = Console.ReadLine();
                try {
                    number = int.Parse(data);
                    if (number >= 0 && number <= 8)
                        flag = true;
                    else
                        Console.WriteLine("Введите число из меню!");
                } 
                catch {
                    Console.WriteLine("Введено не число!");
                }
            }
            return number;
        }

        // Обработка ввода чисел
        static int get_number(string message) {
            int number = -1;
            bool flag = false;
            while (!flag) {
                Console.Write(message);
                string data = Console.ReadLine();
                try {
                    number = int.Parse(data);
                    flag = true; 
                } 
                catch {
                    Console.WriteLine("Введено не число!");
                }
            }
            return number;
        }

        // Часть 1
        static void generate_file(QueueList list, int len)
        {
            FileInfo fileInfo = new FileInfo("A.txt");
            
            string fileText = File.ReadAllText(fileInfo.FullName);
            string[] fileTextSplit = fileText.Split(' ');

            // Собираем очередь из массива
            list.BuildFromArray(fileTextSplit);
            list.PrintQueue();
            int list_len = list.getLen();

            // Собираем новый файл
            for (int i = 0; i < list_len; i ++)
            {
                string word = list.getNode();
                Console.WriteLine(word);
                if (word != "None" && word.Length >= len)
                {
                    File.AppendAllText("B.txt", word + " ");
                }
                list.RemoveNode();
            }
            Console.WriteLine("Слова записаны в файл B.txt");
        }



        // Генерация списика из файла или ввода текста
        static void checkFile(QueueList list, int len)
        {   
            if (File.Exists("A.txt"))
            {
                if (File.Exists("B.txt"))
                {
                    FileInfo fileInfo = new FileInfo("A.txt");     
                    if (fileInfo.Length == 0)
                    {
                        Console.WriteLine("Файл A пуст, Добавьте слова");
                    }  
                    else
                    {
                        generate_file(list, len);
                    }
                }
                else
                {
                   Console.WriteLine("Файл B не существует"); 
                }
            }
            else
            {
                Console.WriteLine("Файл A не существует");
            }
        }


        // Задание для стека
        static double calculatePX(StackList stack, int x)
        {
            if (stack.GetNode() == null)
            {
                Console.WriteLine("Стек пуст! Сначала добавьте элементы.");
                return 0;
            }

            double total_summ = 0;

            var tempList = new System.Collections.Generic.List<(int P, int N)>();

            while (stack.GetNode() != null)
            {
                var node = stack.GetNode();
                tempList.Add((node.P, node.N));
                stack.RemoveNode();
            }

            foreach (var item in tempList)
            {
                total_summ += item.P * Math.Pow(x, item.N);
            }

            for (int i = tempList.Count - 1; i >= 0; i--)
            {
                stack.AddNode(tempList[i].P, tempList[i].N);
            }

            return total_summ;
        }


        static void generateNewDecks(DeckList deck)
        {
            // Создание двух новых деков, один с отрицательными числами, другой с положительными
            DeckList belongZeroDeck = new DeckList(); 
            DeckList MoreZeroDeck = new DeckList(); 

            if (deck.CheckEmpty() == false)
            {
                Console.WriteLine("Дек пуст, добавьте элементы!");
            } 
            else
            {
                bool flag = false;
                while (!flag)
                {
                    bool check_deck = deck.CheckEmpty();
                    if (check_deck == false)
                        flag = true;
                    else
                    {
                        int elem = deck.GetFirstNode();
                        if (elem > 0)
                            MoreZeroDeck.AddNodeFirst(elem);
                        else 
                            belongZeroDeck.AddNodeFirst(elem);

                        deck.RemoveNodeStart();
                    }
                }    
                Console.WriteLine("Дек для чисел больше нуля");
                MoreZeroDeck.PrintDeck();
                Console.WriteLine("Дек для чисел меньше нуля");
                belongZeroDeck.PrintDeck();
            }
        }


        static void Main(string[] args)
        {   
            // Часть 1 очередь   
            Console.WriteLine("Часть 1, очередь");
            int len = get_number("Введите минимальную длинну слова для добавления, меньшие будут удаляться");
            QueueList list = new QueueList();
            checkFile(list, len);

            // Часть 2 стек
            Console.WriteLine("Часть 2, стек");
            bool flag = false; 
            string text = @"Выберите действие
            1) Добавить элемент в стек
            2) Удалить элемент из стека
            3) Вывести стек
            4) Очистить стек
            5) Выполнить задание
            0) Выйти";

            StackList stack = new StackList();


            while (!flag)
            {
                int choice = get_choice(text);
                if (choice == 1)
                {
                    int p = get_number("Введите число p для добавления");
                    int n = get_number("Введите число n для добавления");
                    stack.AddNode(p, n);
                }
                else if (choice == 2) stack.RemoveNode();
                else if (choice == 3) stack.PrintStack();
                else if (choice == 4) stack.Clear();
                else if (choice == 5)
                {
                    int x = get_number("Введите число x");
                    double totalSumm = calculatePX(stack, x);
                    Console.WriteLine("P(" + x + ") = " + totalSumm);
                }
                else flag = true;

            }

            // Часть 3 Дек
            Console.WriteLine("Часть 3, Дек");
            flag = false; 
            text = @"Выберите действие
            1) Добавить элемент в начало
            2) Добавить элемент в конец
            3) Удалить элемент из начала
            4) Удалить эдемент из конца
            5) Проверить дек на пустоту
            6) Вывести стек
            7) Очистить стек
            8) Выполнить задание
            0) Выйти";

            DeckList deck = new DeckList();


            while (!flag)
            {
                int choice = get_choice(text);
                if (choice == 1)
                {
                    int n = get_number("Введите число для добавления в начало");
                    deck.AddNodeFirst(n);
                }
                else if (choice == 2) {
                    int n = get_number("Введите число для добавления в конец");
                    deck.AddBack(n);
                }
                else if (choice == 3) deck.RemoveNodeStart();
                else if (choice == 4) deck.RemoveNodeLast();
                else if (choice == 5)
                {
                    bool check_deck = deck.CheckEmpty();
                    if (!check_deck) Console.WriteLine("Дек пуст");
                    else Console.WriteLine("Дек не пуст");
                }
                else if (choice == 6) deck.PrintDeck();
                else if (choice == 7) deck.Clear();
                else if (choice == 8) generateNewDecks(deck);
                else flag = true;

            }
        }
    }
}