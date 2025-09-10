using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Unatkozom1 {
    internal class Program {
        static void Main(string[] args) {
            //Console.WriteLine(RandomAnimal());
            //Console.WriteLine(SzamKategoria(1400));
            Console.WriteLine(string.Join(", ", Fibonacci(7)));
            //SzoElemzo("Jó a Piton");
            //MiniLotto();
        }

        static string RandomAnimal() {
            List<string> animals = new List<string>() { "kutya", "macska", "papagáj", "hal", "hörcsög" };
            Random r = new Random();
            string n = Convert.ToString(r.Next(10, 1000));

            if (n.Length == 2) n = "0" + n;

            int zeroCount = 0;

            foreach (char c in n) {
                if (c == '0') zeroCount++;
            }

            return animals[zeroCount];
        }

        static string SzamKategoria(int n) {
            if (n == 0) return "Nulla";
            else if (1 <= n && n <= 9) return "Egyjegyű pozitív";
            else if (10 <= n && n <= 99) return "Kétjegyű";
            else if (100 <= n) return "Háromjegyű vagy nagyobb";
            else return "Negatív szám";
        }

        static List<int> Fibonacci(int n) {
            List<int> fib = new List<int>() { 2, 1 };

            fib.AddRange(Enumerable.Range(2, n - 2)
                .Select(i => fib[i - 1] + fib[i - 2]));

            return fib;
        }

        static void SzoElemzo(string s) {
            List<char> maganhangzok = new List<char>() { 'a', 'e', 'i', 'o', 'u', 'á', 'é', 'í', 'ó', 'ö', 'ő', 'ú', 'ü', 'ű' };

            int mh = 0;
            int ms = 0;
            IEnumerable<char> letters = s.ToLower().Where(c => c != ' ');

            mh += letters.Count(c => maganhangzok.Contains(c));
            ms += letters.Count(c => !maganhangzok.Contains(c));


            Console.WriteLine($"A megadott szóban {mh} magánhangzó és {ms} mássalhangzó van.");
        }

        static void MiniLotto() {
            List<int> numbers = new List<int>();
            List<int> guess = new List<int>();
            int correct = 0;
            Random r = new Random();

            for (int i = 0; i < 5; i++) {
                numbers.Add(r.Next(1, 21));
            }

            guess.AddRange(Enumerable.Range(0, 5).Select(_ => Convert.ToInt32(Console.ReadLine())));

            correct += guess.Count(g => numbers.Contains(g));

            Console.WriteLine($"Nyerő: {correct}");
        }
    }
}
