using System;

namespace OP7;

class Program
{
    static void Main()
    {
        Console.WriteLine();

        DoubleLinkedList list = new DoubleLinkedList();

        list.Add(27);
        list.Add(54);
        list.Add(0);
        list.Add(20);
        list.Add(-5);
        list.Add(-43);
        list.Add(23);
        PrintList(list, "початковий");

        int i = 3;
        Console.WriteLine($"\n{list[i]} - елемент з індексом {i}\n");

        list.RemoveAt(i = 0);
        PrintList(list, $"видалив елемент з індексом {i}");
        list.RemoveAt(i = 2);
        PrintList(list, $"видалив елемент з індексом {i}");

        long divisor = 5;
        long firstInput = list.GetFirstMultipleOf(divisor);
        Console.WriteLine($"\n{firstInput} - перше входження елементу кратного {divisor}\n");

        Console.WriteLine($"{list.GetSumOfEvenPos()} - сума елементів, розташованих на парних позицях\n");

        long value = -2;
        PrintList(list.GetElementsGreaterThan(value), $"елементи, значення яких більше за {value}");

        Console.WriteLine("\nСтворення нового списку\n");
        list = new DoubleLinkedList();
        PrintList(list);
        Console.WriteLine();

        list.Add(14);
        list.Add(9);
        list.Add(3);
        list.Add(2);
        PrintList(list);

        list.RemoveBiggerThanAvg();
        PrintList(list, "після видалення елементів більших за середнє значення");

        Console.WriteLine();
    }

    static void PrintList(DoubleLinkedList list, string comment = "")
    {
        if (list.Count == 0)
        {
            Console.WriteLine("Список порожній");
            return;
        }

        if (comment != "") comment = $" ({comment})";
        Console.Write($"Список{comment}:\n");
        foreach (long item in list)
        {
            Console.Write($"{item} -> ");
        }
        Console.WriteLine("null");
    }
}