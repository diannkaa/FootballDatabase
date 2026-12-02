using CsvHelper;
using FootballDatabase.Data;
using FootballDatabase.Data.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace FootballDatabase.Services.Import
{
    public class FootballDataImporter
    {
        private readonly FootballDbContext _context;

        private const int BatchSize = 1000;

        public FootballDataImporter(FootballDbContext context)
        {
            _context = context;
        }

        public async Task ImportTeamsAsync(string resultsPath)
        {
            var teamNames = new HashSet<string>();

            using (var reader = new StreamReader(resultsPath))
            using (var csv = CsvReader.Create(reader))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    string homeTeam = record.home_team;
                    string awayTeam = record.away_team;

                    teamNames.Add(homeTeam);
                    teamNames.Add(awayTeam);
                }
            }

            var existingTeams = await _context.Teams.Select(t => t.Name).ToListAsync();

            var newTeams = teamNames.Except(existingTeams).Select(name => new Team { Name = name }).ToList();

            if (newTeams.Count > 0)
            {
                await _context.Teams.AddRangeAsync(newTeams);
                await _context.SaveChangesAsync();
            }
        }
        public async Task ImportTournamentsAsync(string resultsPath)
        {
            var tournamentNames = new HashSet<string>();

            using (var reader = new StreamReader(resultsPath))
            using (var csv = CsvReader.Create(reader))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    string tournament = record.tournament;

                    tournamentNames.Add(tournament);
                }
            }

            var existingTournaments = await _context.Tournaments.Select(t => t.Name).ToListAsync();

            var newTournaments = tournamentNames.Except(existingTournaments).Select(name => new Tournament { Name = name }).ToList();

            if (newTournaments.Count > 0)
            {
                await _context.Tournaments.AddRangeAsync(newTournaments);
                await _context.SaveChangesAsync();
            }
        }
        public async Task ImportLocationsAsync(string resultsPath)
        {
            var locations = new HashSet<(string City, string Country)>();

            using (var reader = new StreamReader(resultsPath))
            using (var csv = CsvReader.Create(reader))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    string city = record.city;
                    string country = record.country;

                    locations.Add((city, country));
                }
            }

            var existingLocations = await _context.Locations.Select(l => new { l.City, l.Country }).ToListAsync();

            var newLocations = locations.Where(location => !existingLocations.Any(existing => existing.City == location.City && existing.Country == location.Country)).Select(location => new Location
                {
                    City = location.City,
                    Country = location.Country
                })
                .ToList();

            if (newLocations.Count > 0)
            {
                await _context.Locations.AddRangeAsync(newLocations);
                await _context.SaveChangesAsync();
            }
        }


        public async Task ImportMatchesAsync(string resultsPath)
        {
            var teams = await _context.Teams.ToDictionaryAsync(t => t.Name, t => t.Id);

            var tournaments = await _context.Tournaments.ToDictionaryAsync(t => t.Name, t => t.Id);

            var locations = await _context.Locations.ToDictionaryAsync(l => (l.City, l.Country), l => l.Id);

            var existingMatches = await _context.Matches.Select(m => new
                {
                    m.Date,
                    m.HomeTeamId,
                    m.AwayTeamId,
                    m.HomeScore,
                    m.AwayScore,
                    m.TournamentId,
                    m.LocationId,
                    m.Neutral
                })
                .ToListAsync();

            var existingKeys = existingMatches.Select(m => (
                    m.Date,
                    m.HomeTeamId,
                    m.AwayTeamId,
                    m.HomeScore,
                    m.AwayScore,
                    m.TournamentId,
                    m.LocationId,
                    m.Neutral))
                .ToHashSet();

            var newMatches = new List<Match>();

            int totalRows = 0;
            int importedRows = 0;
            int duplicateRows = 0;
            int rejectedRows = 0;

            using (var reader = new StreamReader(resultsPath))
            using (var csv = CsvReader.Create(reader))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    totalRows++;

                    string homeName = record.home_team;
                    string awayName = record.away_team;
                    string tournamentName = record.tournament;
                    string city = record.city;
                    string country = record.country;

                    if (!teams.TryGetValue(homeName, out int homeTeamId) || !teams.TryGetValue(awayName, out int awayTeamId) || !tournaments.TryGetValue(tournamentName, out int tournamentId) || !locations.TryGetValue((city, country), out int locationId))
                    {
                        rejectedRows++;
                        continue;
                    }

                    if (!DateTime.TryParse((string)record.date, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        rejectedRows++;
                        continue;
                    }

                    if (!int.TryParse((string)record.home_score, out int homeScore) || !int.TryParse((string)record.away_score, out int awayScore) || homeScore < 0 || awayScore < 0)
                    {
                        rejectedRows++;
                        continue;
                    }

                    if (!bool.TryParse((string)record.neutral, out bool neutral))
                    {
                        rejectedRows++;
                        continue;
                    }

                    var key = (date, homeTeamId, awayTeamId, homeScore, awayScore, tournamentId, locationId, neutral);

                    if (!existingKeys.Add(key))
                    {
                        duplicateRows++;
                        continue;
                    }

                    newMatches.Add(new Match
                    {
                        Date = date,
                        HomeTeamId = homeTeamId,
                        AwayTeamId = awayTeamId,
                        HomeScore = homeScore,
                        AwayScore = awayScore,
                        TournamentId = tournamentId,
                        LocationId = locationId,
                        Neutral = neutral
                    });

                    if (newMatches.Count >= BatchSize)
                    {
                        int batchCount = newMatches.Count;

                        await _context.Matches.AddRangeAsync(newMatches);
                        await _context.SaveChangesAsync();

                        importedRows += batchCount;
                        newMatches.Clear();
                    }
                }
            }

            if (newMatches.Count > 0)
            {
                int batchCount = newMatches.Count;

                await _context.Matches.AddRangeAsync(newMatches);
                await _context.SaveChangesAsync();

                importedRows += batchCount;
            }
        }


        public async Task<string> ImportGoalsAsync(string goalsPath)
        {
            var teams = await _context.Teams.ToDictionaryAsync(t => t.Name, t => t.Id);

            var matches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .ToListAsync();

            var matchLookup = matches
                .GroupBy(m => (m.Date.Date, m.HomeTeam.Name, m.AwayTeam.Name))
                .Where(g => g.Count() == 1)
                .ToDictionary(g => g.Key, g => g.First().Id);

            var existingGoals = await _context.Goals.Select(g => new
                {
                    g.MatchId,
                    g.TeamId,
                    g.Scorer,
                    g.Minute,
                    g.OwnGoal,
                    g.Penalty
                })
                .ToListAsync();

            var existingKeys = existingGoals.Select(g => (
                    g.MatchId,
                    g.TeamId,
                    g.Scorer,
                    g.Minute,
                    g.OwnGoal,
                    g.Penalty))
                .ToHashSet();

            var sourceKeys = new HashSet<(int MatchId, int TeamId, string? Scorer, int? Minute, bool OwnGoal, bool Penalty)>();

            var newGoals = new List<Goal>();

            int totalRows = 0;
            int importedRows = 0;
            int duplicateRows = 0;
            int rejectedRows = 0;
            int missingMatches = 0;
            int missingTeams = 0;
            int invalidDates = 0;
            int invalidMinutes = 0;
            int invalidBooleans = 0;

            using (var reader = new StreamReader(goalsPath))
            using (var csv = CsvReader.Create(reader))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    totalRows++;

                    if (!DateTime.TryParse((string)record.date, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        invalidDates++;
                        rejectedRows++;
                        continue;
                    }

                    string homeTeam = record.home_team;
                    string awayTeam = record.away_team;
                    string teamName = record.team;

                    var matchKey = (date.Date, homeTeam, awayTeam);

                    if (!matchLookup.TryGetValue(matchKey, out int matchId))
                    {
                        missingMatches++;
                        rejectedRows++;
                        continue;
                    }

                    if (!teams.TryGetValue(teamName, out int teamId))
                    {
                        missingTeams++;
                        rejectedRows++;
                        continue;
                    }

                    string scorerValue = record.scorer;
                    string? scorer = string.IsNullOrWhiteSpace(scorerValue) ? null : scorerValue;

                    string minuteValue = record.minute;
                    int? minute = null;

                    if (!string.IsNullOrWhiteSpace(minuteValue) && !string.Equals(minuteValue, "NA", StringComparison.OrdinalIgnoreCase))
                    {
                        if (!int.TryParse(minuteValue, out int parsedMinute) || parsedMinute < 0)
                        {
                            invalidMinutes++;
                            rejectedRows++;
                            continue;
                        }

                        minute = parsedMinute;
                    }

                    if (!bool.TryParse((string)record.own_goal, out bool ownGoal) || !bool.TryParse((string)record.penalty, out bool penalty))
                    {
                        invalidBooleans++;
                        rejectedRows++;
                        continue;
                    }

                    var key = (matchId, teamId, scorer, minute, ownGoal, penalty);

                    if (!sourceKeys.Add(key))
                    {
                        duplicateRows++;
                        continue;
                    }

                    if (!existingKeys.Add(key))
                    {
                        duplicateRows++;
                        continue;
                    }

                    newGoals.Add(new Goal
                    {
                        MatchId = matchId,
                        TeamId = teamId,
                        Scorer = scorer,
                        Minute = minute,
                        OwnGoal = ownGoal,
                        Penalty = penalty
                    });

                    if (newGoals.Count >= BatchSize)
                    {
                        int batchCount = newGoals.Count;

                        await _context.Goals.AddRangeAsync(newGoals);
                        await _context.SaveChangesAsync();

                        importedRows += batchCount;
                        newGoals.Clear();
                    }
                }
            }

            if (newGoals.Count > 0)
            {
                int batchCount = newGoals.Count;

                await _context.Goals.AddRangeAsync(newGoals);
                await _context.SaveChangesAsync();

                importedRows += batchCount;
            }

            return
                $"Усього рядків CSV: {totalRows}\n" +
                $"Імпортовано під час цього запуску: {importedRows}\n" +
                $"Повторних записів: {duplicateRows}\n" +
                $"Відхилено: {rejectedRows}\n" +
                $"Не знайдено матчів: {missingMatches}\n" +
                $"Не знайдено команд: {missingTeams}\n" +
                $"Некоректних дат: {invalidDates}\n" +
                $"Некоректних хвилин: {invalidMinutes}\n" +
                $"Некоректних логічних значень: {invalidBooleans}";
        }


        public async Task ImportShootoutsAsync(string shootoutsPath)
        {
            var teams = await _context.Teams.ToDictionaryAsync(t => t.Name, t => t.Id);

            var matches = await _context.Matches
                .Include(m => m.HomeTeam)
                .Include(m => m.AwayTeam)
                .ToListAsync();

            var matchLookup = matches
                .GroupBy(m => (m.Date.Date, m.HomeTeam.Name, m.AwayTeam.Name))
                .Where(g => g.Count() == 1)
                .ToDictionary(g => g.Key, g => g.First().Id);

            var existingShootouts = (await _context.Shootouts
                .Select(s => s.MatchId)
                .ToListAsync())
                .ToHashSet();

            var newShootouts = new List<Shootout>();

            int totalRows = 0;
            int importedRows = 0;
            int duplicateRows = 0;
            int rejectedRows = 0;
            int invalidDates = 0;
            int missingMatches = 0;
            int missingWinners = 0;
            int missingFirstShooters = 0;

            using (var reader = new StreamReader(shootoutsPath))
            using (var csv = CsvReader.Create(reader))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    totalRows++;

                    if (!DateTime.TryParse((string)record.date, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
                    {
                        invalidDates++;
                        rejectedRows++;
                        continue;
                    }

                    string homeTeam = record.home_team;
                    string awayTeam = record.away_team;
                    string winner = record.winner;

                    var matchKey = (date.Date, homeTeam, awayTeam);

                    if (!matchLookup.TryGetValue(matchKey, out int matchId))
                    {
                        missingMatches++;
                        rejectedRows++;
                        continue;
                    }

                    if (existingShootouts.Contains(matchId))
                    {
                        duplicateRows++;
                        continue;
                    }

                    if (!teams.TryGetValue(winner, out int winnerId))
                    {
                        missingWinners++;
                        rejectedRows++;
                        continue;
                    }

                    string firstShooterName = record.first_shooter;
                    int? firstShooterId = null;

                    if (!string.IsNullOrWhiteSpace(firstShooterName))
                    {
                        if (!teams.TryGetValue(firstShooterName, out int shooterId))
                        {
                            missingFirstShooters++;
                            rejectedRows++;
                            continue;
                        }

                        firstShooterId = shooterId;
                    }

                    var match = matches.First(m => m.Id == matchId);

                    if (winnerId != match.HomeTeamId && winnerId != match.AwayTeamId)
                    {
                        missingWinners++;
                        rejectedRows++;
                        continue;
                    }

                    if (firstShooterId.HasValue && firstShooterId.Value != match.HomeTeamId && firstShooterId.Value != match.AwayTeamId)
                    {
                        missingFirstShooters++;
                        rejectedRows++;
                        continue;
                    }

                    newShootouts.Add(new Shootout
                    {
                        MatchId = matchId,
                        WinnerTeamId = winnerId,
                        FirstShooterId = firstShooterId
                    });

                    existingShootouts.Add(matchId);

                    if (newShootouts.Count >= BatchSize)
                    {
                        int batchCount = newShootouts.Count;

                        await _context.Shootouts.AddRangeAsync(newShootouts);
                        await _context.SaveChangesAsync();

                        importedRows += batchCount;
                        newShootouts.Clear();
                    }
                }
            }

            if (newShootouts.Count > 0)
            {
                int batchCount = newShootouts.Count;

                await _context.Shootouts.AddRangeAsync(newShootouts);
                await _context.SaveChangesAsync();

                importedRows += batchCount;
            }

            System.Diagnostics.Debug.WriteLine(
                $"Усього рядків CSV: {totalRows}\n" +
                $"Імпортовано: {importedRows}\n" +
                $"Повторних записів: {duplicateRows}\n" +
                $"Відхилено: {rejectedRows}\n" +
                $"Некоректних дат: {invalidDates}\n" +
                $"Не знайдено матчів: {missingMatches}\n" +
                $"Не знайдено переможців: {missingWinners}\n" +
                $"Не знайдено перших виконавців: {missingFirstShooters}");
        }


        public async Task ImportFormerNamesAsync(string formerNamesPath)
        {
            var teams = await _context.Teams.ToDictionaryAsync(t => t.Name, t => t.Id);

            var existingFormerNames = await _context.FormerNames
                .Select(f => new
                {
                    f.TeamId,
                    f.Former,
                    f.StartDate,
                    f.EndDate
                })
                .ToListAsync();

            var existingKeys = existingFormerNames
                .Select(f => (f.TeamId, f.Former, f.StartDate, f.EndDate))
                .ToHashSet();

            var newFormerNames = new List<FormerName>();

            int totalRows = 0;
            int importedRows = 0;
            int duplicateRows = 0;
            int rejectedRows = 0;
            int missingTeams = 0;
            int missingFormerNames = 0;
            int invalidStartDates = 0;
            int invalidEndDates = 0;

            using (var reader = new StreamReader(formerNamesPath))
            using (var csv = CsvReader.Create(reader))
            {
                var records = csv.GetRecords<dynamic>();

                foreach (var record in records)
                {
                    totalRows++;

                    string currentName = record.current;
                    string formerName = record.former;

                    if (string.IsNullOrWhiteSpace(currentName) ||
                        !teams.TryGetValue(currentName, out int teamId))
                    {
                        missingTeams++;
                        rejectedRows++;
                        continue;
                    }

                    if (string.IsNullOrWhiteSpace(formerName))
                    {
                        missingFormerNames++;
                        rejectedRows++;
                        continue;
                    }

                    string startDateValue = record.start_date;
                    DateTime? startDate = null;

                    if (!string.IsNullOrWhiteSpace(startDateValue))
                    {
                        if (!DateTime.TryParse(startDateValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedStart))
                        {
                            invalidStartDates++;
                            rejectedRows++;
                            continue;
                        }

                        startDate = parsedStart;
                    }

                    string endDateValue = record.end_date;
                    DateTime? endDate = null;

                    if (!string.IsNullOrWhiteSpace(endDateValue))
                    {
                        if (!DateTime.TryParse(endDateValue, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime parsedEnd))
                        {
                            invalidEndDates++;
                            rejectedRows++;
                            continue;
                        }

                        endDate = parsedEnd;
                    }

                    var key = (teamId, formerName, startDate, endDate);

                    if (!existingKeys.Add(key))
                    {
                        duplicateRows++;
                        continue;
                    }

                    newFormerNames.Add(new FormerName
                    {
                        TeamId = teamId,
                        Former = formerName,
                        StartDate = startDate,
                        EndDate = endDate
                    });

                    if (newFormerNames.Count >= BatchSize)
                    {
                        int batchCount = newFormerNames.Count;

                        await _context.FormerNames.AddRangeAsync(newFormerNames);
                        await _context.SaveChangesAsync();

                        importedRows += batchCount;
                        newFormerNames.Clear();
                    }
                }
            }

            if (newFormerNames.Count > 0)
            {
                int batchCount = newFormerNames.Count;

                await _context.FormerNames.AddRangeAsync(newFormerNames);
                await _context.SaveChangesAsync();

                importedRows += batchCount;
            }
        }

        public async Task<string> ImportAllAsync(string resultsPath, string goalsPath, string shootoutsPath, string formerNamesPath)
        {
            await ImportTeamsAsync(resultsPath);
            await ImportTournamentsAsync(resultsPath);
            await ImportLocationsAsync(resultsPath);
            await ImportMatchesAsync(resultsPath);

            string goalsResult = await ImportGoalsAsync(goalsPath);

            await ImportShootoutsAsync(shootoutsPath);
            await ImportFormerNamesAsync(formerNamesPath);

            return goalsResult;
        }
    }
}
