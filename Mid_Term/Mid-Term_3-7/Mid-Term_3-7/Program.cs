using System;
using System.Collections.Generic;

namespace Mid_Term_3_7
{
    class Program {
        static void Main(string[] args)
        {
            Dictionary<int, Character> inventory = new Dictionary<int, Character>();
            Character c1 = new Character(1, "Knight", 100, 30);
            Character c2 = new Character(2, "Goblin", 50, 10);

            inventory.Add(1, c1);
            inventory.Add(2, c2);

            int input = int.Parse(Console.ReadLine());

            int count = 0;
            foreach (var entry in inventory)
            {
                if (entry.Key == input)
                {
                    Console.WriteLine(entry.Value.Name);
                    break;
                }
                count++;
            }
            if (count == 2) Console.WriteLine("Khong tim thay nhan vat");

            Character first = new Character();
            Console.WriteLine(first.getInfo());
            Console.WriteLine(c1.getInfo());

            c1.attack(c2);
            Console.WriteLine(c2.getInfo());
            c1.attack(c2);
            Console.WriteLine(c2.getInfo());
        }
    }
}
