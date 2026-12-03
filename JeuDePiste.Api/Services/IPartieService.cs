namespace JeuDePiste.Api.Services
{
    public interface IPartieService
    {
        Task<int?> DemarrerPartieAsync(int aventureId);
        
    }
}
