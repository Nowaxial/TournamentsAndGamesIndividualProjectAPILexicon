using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

using Tournament.Core.Entities;

namespace Tournament.Data.Data
{
    public static class SeedData
    {
        private static readonly Random Random = new();

        public static async Task Initialize(TournamentContext context)
        {
            await context.Database.MigrateAsync();

            if (!context.TournamentDetails.Any())
            {
                var tournaments = new[]
                {
                    CreateCupTournament("Stockholms Cup 2025", 2025, 2),
                    CreateLeagueTournament("Allsvenskan Mini 2025", 2025, 3),
                    CreateKnockoutTournament("Ungdomscupen 2025", 2025, 4),
                    CreateFriendlyMatchesTournament("Vintermatchserien", 2025, 1),
                    CreateChampionshipTournament("Nationella Mästerskapet", 2025, 5),
                };

                if (!tournaments.All(ValidateTournamentGames))
                {
                    throw new InvalidOperationException("Invalid games for one or more tournaments");
                }

                context.TournamentDetails.AddRange(tournaments);
                await context.SaveChangesAsync();
            }
        }

        // --- Turneringstyper ---
        private static TournamentDetails CreateCupTournament(string title, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);

            return new TournamentDetails
            {
                Title = title,
                StartDate = startDate,
                Games = GenerateCupGames(startDate)
            };
        }

        private static TournamentDetails CreateLeagueTournament(string title, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);

            return new TournamentDetails
            {
                Title = title,
                StartDate = startDate,
                Games = GenerateLeagueGames(startDate)
            };
        }

        private static TournamentDetails CreateKnockoutTournament(string title, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);

            return new TournamentDetails
            {
                Title = title,
                StartDate = startDate,
                Games = GenerateKnockoutGames(startDate)
            };
        }

        private static TournamentDetails CreateFriendlyMatchesTournament(string title, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);

            return new TournamentDetails
            {
                Title = title,
                StartDate = startDate,
                Games = GenerateFriendlyGames(startDate)
            };
        }

        private static TournamentDetails CreateChampionshipTournament(string title, int year, int month)
        {
            var startDate = new DateTime(year, month, 1);

            return new TournamentDetails
            {
                Title = title,
                StartDate = startDate,
                Games = GenerateChampionshipGames(startDate)
            };
        }

        // --- Matchgeneratorer ---
        private static List<Game> GenerateCupGames(DateTime start)
        {
            var endDate = start.AddMonths(3);

            return new List<Game>
            {
                new() { Title = "Gruppspel Omgång 1", Time = start.AddDays(7) },
                new() { Title = "Gruppspel Omgång 2", Time = start.AddDays(14) },
                new() { Title = "Kvartsfinal", Time = start.AddDays(28) },
                new() { Title = "Semifinal", Time = start.AddDays(35) },
                new() { Title = "Final", Time = start.AddDays(42) }
            }.TakeWhile(g => g.Time <= endDate).ToList();
        }

        private static List<Game> GenerateLeagueGames(DateTime start)
        {
            var endDate = start.AddMonths(3);
            var games = new List<Game>();

            for (int i = 1; i <= 6; i++)
            {
                var gameDate = start.AddDays(i * 7 + Random.Next(-2, 3));
                if (gameDate <= endDate)
                {
                    games.Add(new Game
                    {
                        Title = $"Ligaspel Omgång {i}",
                        Time = gameDate
                    });
                }
            }

            return games;
        }

        private static List<Game> GenerateKnockoutGames(DateTime start)
        {
            var endDate = start.AddMonths(3);

            return new List<Game>
            {
                new() { Title = "Åttondelsfinal", Time = start.AddDays(5) },
                new() { Title = "Kvartsfinal", Time = start.AddDays(12) },
                new() { Title = "Semifinal", Time = start.AddDays(19) },
                new() { Title = "Final", Time = start.AddDays(26) }
            }.TakeWhile(g => g.Time <= endDate).ToList();
        }

        private static List<Game> GenerateFriendlyGames(DateTime start)
        {
            var endDate = start.AddMonths(3);
            var games = new List<Game>();

            for (int i = 1; i <= 5; i++)
            {
                var gameDate = start.AddDays(i * 4 + Random.Next(-1, 2));
                if (gameDate <= endDate)
                {
                    games.Add(new Game
                    {
                        Title = $"Vänspel #{i}",
                        Time = gameDate
                    });
                }
            }

            return games;
        }

        private static List<Game> GenerateChampionshipGames(DateTime start)
        {
            var endDate = start.AddMonths(3);

            return new List<Game>
            {
                new() { Title = "Inledande Gruppspel", Time = start.AddDays(5) },
                new() { Title = "Mellanrunda", Time = start.AddDays(20) },
                new() { Title = "Semifinaler", Time = start.AddDays(35) },
                new() { Title = "Bronsmatch", Time = start.AddDays(40) },
                new() { Title = "Final", Time = start.AddDays(42) }
            }.TakeWhile(g => g.Time <= endDate).ToList();
        }

        // --- Validering ---
        private static bool ValidateTournamentGames(TournamentDetails tournament)
        {
            var endDate = tournament.StartDate.AddMonths(3);
            var gameTimes = tournament.Games?.Select(g => g.Time).ToList();
            return AreGameTimesValid(tournament.StartDate, endDate, gameTimes!);
        }

        private static bool AreGameTimesValid(DateTime startDate, DateTime endDate, List<DateTime> gameTimes)
        {
            return gameTimes.All(gt => gt >= startDate && gt <= endDate) &&
                   gameTimes.Distinct().Count() == gameTimes.Count;
        }
    }
}