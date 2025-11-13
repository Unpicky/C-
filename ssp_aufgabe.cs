
using System;

namespace SchereSteinPapier
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Willkommen zu Schere-Stein-Papier!");

            int bestOf;
            while (true)
            {
                Console.Write("Wähle Anzahl der Runden (Best of X, muss ungerade sein): ");
                if (int.TryParse(Console.ReadLine(), out bestOf) && bestOf > 0 && bestOf % 2 == 1)
                    break;
                Console.WriteLine("Ungültige Eingabe. Bitte gib eine ungerade Zahl größer als 0 ein.");
            }

            int playerWins = 0;
            int computerWins = 0;
            int draws = 0;
            string[] options = { "Schere", "Stein", "Papier" };
            Random rnd = new Random();

            for (int round = 1; round <= bestOf; round++)
            {
                Console.WriteLine($"Runde {round} von {bestOf}");
                Console.WriteLine("Wähle: 1 = Schere, 2 = Stein, 3 = Papier");
                int playerChoice;
                while (!int.TryParse(Console.ReadLine(), out playerChoice) || playerChoice < 1 || playerChoice > 3)
                {
                    Console.WriteLine("Ungültige Eingabe. Bitte 1, 2 oder 3 eingeben.");
                }

                int computerChoice = rnd.Next(1, 4);
                Console.WriteLine($"Du wählst: {options[playerChoice - 1]}");
                Console.WriteLine($"Computer wählt: {options[computerChoice - 1]}");

                if (playerChoice == computerChoice)
                {
                    Console.WriteLine("Unentschieden!");
                    draws++;
                }
                else if ((playerChoice == 1 && computerChoice == 3) ||
                         (playerChoice == 2 && computerChoice == 1) ||
                         (playerChoice == 3 && computerChoice == 2))
                {
                    Console.WriteLine("Du gewinnst diese Runde!");
                    playerWins++;
                }
                else
                {
                    Console.WriteLine("Computer gewinnt diese Runde!");
                    computerWins++;
                }

                // Check if someone already won majority
                if (playerWins > bestOf / 2 || computerWins > bestOf / 2)
                    break;
            }

            Console.WriteLine("\n--- Spielstatistik ---");
            Console.WriteLine($"Deine Siege: {playerWins}");
            Console.WriteLine($"Computer-Siege: {computerWins}");
            Console.WriteLine($"Unentschieden: {draws}");

            if (playerWins > computerWins)
                Console.WriteLine("Du bist der Gewinner!");
            else if (computerWins > playerWins)
                Console.WriteLine("Der Computer gewinnt!");
            else
                Console.WriteLine("Unentschieden!");

            Console.WriteLine("Danke fürs Spielen!");
        }
    }
}
