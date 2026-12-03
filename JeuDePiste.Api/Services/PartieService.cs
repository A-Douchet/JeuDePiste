using JeuDePiste.Api.Data;
using JeuDePiste.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace JeuDePiste.Api.Services
{
    public class PartieService : IPartieService
    {
        private readonly ApplicationDbContext _dbContext;

        public PartieService (ApplicationDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        public async Task<int?> DemarrerPartieAsync(int aventureId)
        {
            if (!await _dbContext.Aventures.AnyAsync(a => a.Id == aventureId))
            {
                return null;
            }

            Partie nouvellePartie = new Partie
            {
                AventureId = aventureId,
            };

            _dbContext.Parties.Add(nouvellePartie);
            await _dbContext.SaveChangesAsync();

            return nouvellePartie.Id;
        }
    }
}
