using System;
using System.Collections.Generic;
using System.Linq;

namespace Exam02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Random rnd = new Random();
            while (true)
            {
                bool[] lights = new bool[5];
                InitializeLights(lights, rnd);
                int turn = 0;
                Console.WriteLine("Game Start");
                while (true)
                {
                    DisplayLights(lights);
                    Console.Write($"(Turn {turn + 1})\nPlease select a light to toggle: ");
                    string input = Console.ReadLine()?.Trim().ToUpper();

                    if (input == "EXIT") {
                        Console.WriteLine("----------------------------------");
                        Console.WriteLine("Exiting game...");
                        return;
                    } else if (input == "RESTART") {
                        Console.WriteLine("----------------------------------");
                        Console.WriteLine("Restarting game...");
                        break;
                    } else if (input.Length == 1 && input[0] >= 'A' && input[0] <= 'E') {
                        int idx = input[0] - 'A';
                        ToggleLight(lights, idx);
                        turn++;
                    } else {
                        Console.WriteLine("Invalid input!");
                        continue;
                    }
                    if (lights.All(x => x)) {
                        DisplayLights(lights);
                        Console.WriteLine($"Congratulations! You won the game in {turn} moves.");
                        Console.Write("Do you want to play again? : ");
                        string restart = Console.ReadLine()?.Trim().ToLower();
                        if (restart == "yes") {
                            Console.WriteLine("----------------------------------");
                            break; 
                        } else {
                            Console.WriteLine("----------------------------------");
                            Console.WriteLine("Exiting game...");
                            return;
                        }
                    }
                    Console.WriteLine("----------------------------------");
                }
            }
        }

        static void InitializeLights(bool[] lights, Random rnd) {
            int first, second;
            do
            {
                first = rnd.Next(0, 5);
                second = rnd.Next(0, 5);
            } while (Math.Abs(first - second) < 2);

            lights[first] = true;
            lights[second] = true;
        }

        static void DisplayLights(bool[] lights) {
            for (int i = 0; i < lights.Length; i++) {
                Console.Write(lights[i] ? "[ / ] " : "[   ] ");
            }
            Console.WriteLine();
            Console.WriteLine("  A     B     C     D     E");
        }
        
        static void ToggleLight(bool[] lights, int index) {
            lights[index] = !lights[index];
            if (index - 1 >= 0) {
                lights[index - 1] = !lights[index - 1];
            }  
            if (index + 1 < lights.Length) {
                lights[index + 1] = !lights[index + 1];
            } 
        }
    }
}
