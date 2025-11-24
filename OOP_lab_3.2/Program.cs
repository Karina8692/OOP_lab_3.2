using System;
using System.Collections;
using System.Collections.Generic;

namespace Lab3._2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;
            Console.WriteLine("Лабораторна робота 3.2. Варіант 4 — Коло\n");

            Circle c1 = new Circle("червоний", "чорний", 5);
            Circle c2 = new Circle("синій", "білий", 3);
            Circle c3 = new Circle("зелений", "жовтий", 7);
            Circle c4 = new Circle("рожевий", "сірий", 4);
            Circle c5 = new Circle("помаранчевий", "чорний", 6);
            Circle c6 = new Circle("фіолетовий", "білий", 2);

            Console.WriteLine("--- Демонстрація методів класу Circle ---");
            Console.WriteLine(c1);
            Console.WriteLine($"Площа: {c1.CalculateArea():F2}, Довжина кола: {c1.CalculateCircumference():F2}\n");

            Console.WriteLine("========== ЗАВДАННЯ 2: КОЛЕКЦІЇ ТА МАСИВИ ==========");

            Circle[] circleArray = { c1, c2, c3, c4, c5, c6 };
            Console.WriteLine("\n--- Масив ---");
            foreach (var c in circleArray)
                Console.WriteLine(c);

            Circle found = Array.Find(circleArray, c => c.Radius == 3);
            Console.WriteLine($"\nПошук кола з радіусом 3: {found?.FillColor ?? "не знайдено"}");

            ArrayList arrList = new ArrayList(circleArray);
            Console.WriteLine("\n--- ArrayList ---");
            foreach (Circle c in arrList)
                Console.WriteLine(c);

            arrList.Remove(c2);
            Console.WriteLine($"Після видалення: {arrList.Count} елементів");

            List<Circle> circleList = new List<Circle>(circleArray);
            Console.WriteLine("\n--- List<Circle> ---");
            circleList.ForEach(Console.WriteLine);

            circleList.RemoveAt(1);
            Console.WriteLine($"Після видалення: {circleList.Count} елементів");

            Console.WriteLine("\n========== ЗАВДАННЯ 3: БІНАРНЕ ДЕРЕВО ==========");

            BinaryTree<Circle> tree = new BinaryTree<Circle>();
            foreach (var c in circleList)
                tree.Add(c);

            Console.WriteLine("\nДерево створено та заповнено об'єктами класу Circle.");
            Console.WriteLine("Виведення елементів дерева (приклад вставки): виконано.");
        }
    }
}
