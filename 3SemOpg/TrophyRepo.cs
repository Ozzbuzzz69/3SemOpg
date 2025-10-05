using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _3SemOpg
{
    public class TrophyRepo
    {
        private readonly List<Trophy> _trophies = new();
        private int _nextId = 1;

        public TrophyRepo()
        {
            /*Add(new Trophy { Competition = "Champions League", Year = 2020 });
            Add(new Trophy { Competition = "World Cup", Year = 2018 });
            Add(new Trophy { Competition = "Euro Cup", Year = 2016 });
            Add(new Trophy { Competition = "Copa America", Year = 2019 });
            Add(new Trophy { Competition = "Nations League", Year = 2021 });*/
        }
       

        public Trophy? GetById(int id)
        {
            return _trophies.Find(t => t.Id == id);
        }

        public Trophy Add(Trophy trophy)
        {
            trophy.Id = _nextId++;
            _trophies.Add(trophy);
            return trophy;
        }

        public Trophy? Remove(int id)
        {
         Trophy? trophy = GetById(id);
            if (trophy == null) return null;
            _trophies.Remove(trophy);
            return trophy;
        }

        public Trophy? Update(int id, Trophy trophy)
        {
            
            Trophy? existingTrophy = GetById(id);
            if (existingTrophy == null) return null;

            existingTrophy.Competition = trophy.Competition;
            existingTrophy.Year = trophy.Year;

            return existingTrophy;
        }

        public IEnumerable<Trophy> Get(int? year = null, string? competition = null, string? orderBy = null)
        {
            IEnumerable<Trophy> result = new List<Trophy>(_trophies);

            if (year != null)
            {
                result = result.Where(t => t.Year == year);
            }
            if (competition != null)
            {
                result = result.Where(t => t.Competition.ToLower().Contains(competition.ToLower()));
            }
            if (orderBy != null)
            { 
                orderBy = orderBy.ToLower();
                switch (orderBy)
                {
                    case "competition_asc":
                        result = result.OrderBy(t => t.Competition);
                        break;
                    case "competition_desc":
                        result = result.OrderByDescending(t => t.Competition);
                        break;
                    case "year":
                        result = result.OrderBy(t => t.Year);
                        break;
                    case "year_asc":
                        result = result.OrderBy(t => t.Year);
                        break;

                    case "year_desc":
                        result = result.OrderByDescending(t => t.Year);
                        break;
                    default:
                        break;
                }
            }
            return result;
        }
    }
}