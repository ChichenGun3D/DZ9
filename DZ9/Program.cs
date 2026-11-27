using System;
using System.Collections.Generic;

namespace BigRaceApp
{
    public abstract class Game
    {
        public abstract string Name { get; }
        public abstract void Play();
    }

    public class Beach : Game
    {
        public override string Name => "Пляж";
        public override void Play() => Console.WriteLine("  Игра 'Пляж': бегаем по песку и строим замки.");
    }

    public class TugOfWar : Game
    {
        public override string Name => "Мышеловка";
        public override void Play() => Console.WriteLine("  Игра 'Мышеловка': тянем канат.");
    }

    public class Sea : Game
    {
        public override string Name => "Море";
        public override void Play() => Console.WriteLine("  Игра 'Море': плаваем на скорость.");
    }

    public class Fishing : Game
    {
        public override string Name => "Рыбалка";
        public override void Play() => Console.WriteLine("  Игра 'Рыбалка': ловим рыбу удочкой.");
    }

    public class Postmen : Game
    {
        public override string Name => "Почтальоны";
        public override void Play() => Console.WriteLine("  Игра 'Почтальоны': разносим письма по адресам.");
    }

    public class Hill : Game
    {
        public override string Name => "Горка";
        public override void Play() => Console.WriteLine("  Игра 'Горка': катаемся с горы на санках.");
    }

    public class MyCustomGame : Game
    {
        public override string Name => "Своя игра";
        public override void Play() => Console.WriteLine("  Игра 'Своя игра': прыгаем через скакалку.");
    }

    public class Team
    {
        public string Country { get; }
        public List<Game> Games { get; }

        public Team(string country, List<Game> games)
        {
            Country = country;
            Games = games;
        }

        public void ShowInfo()
        {
            Console.WriteLine($"Команда: {Country} (игроков: 15)");
            Console.WriteLine("  Испытания:");
            for (int i = 0; i < Games.Count; i++)
            {
                Console.WriteLine($"   {i + 1}. {Games[i].Name}");
            }
            Console.WriteLine();
        }
    }


    public class BigRace
    {
        protected List<Team> teams = new List<Team>();
        protected List<Game> games = new List<Game>();

        public void AddGame(Game game)
        {
            games.Add(game);
        }

        public void AddTeam(string country)
        {
            teams.Add(new Team(country, new List<Game>(games)));
        }

        public void StartRace()
        {
            Console.WriteLine("=== БОЛЬШИЕ ГОНКИ НАЧИНАЮТСЯ! ===\n");

            foreach (var team in teams)
            {
                Console.WriteLine($"--- Команда {team.Country} на старте ---");
                for (int i = 0; i < team.Games.Count; i++)
                {
                    Console.WriteLine($"Этап {i + 1} из {team.Games.Count}:");
                    team.Games[i].Play();
                }
                Console.WriteLine();
            }

            Console.WriteLine("=== ГОНКА ЗАВЕРШЕНА! ===");
            Console.WriteLine("\nИтоговый список команд и их игр:");
            foreach (var team in teams)
            {
                team.ShowInfo();
            }
        }
    }

    public class Program
    {
        public static void Main()
        {
            BigRace race = new BigRace();

            race.AddGame(new Beach());
            race.AddGame(new TugOfWar());
            race.AddGame(new Sea());
            race.AddGame(new Fishing());
            race.AddGame(new Postmen());
            race.AddGame(new Hill());
            race.AddGame(new MyCustomGame());

            race.AddTeam("Россия");
            race.AddTeam("Франция");
            race.AddTeam("Китай");
            race.AddTeam("Казахстан");

            race.StartRace();
        }
    }
}