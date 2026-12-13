namespace Projekt.Services.Korepetytor;
using Projekt.Models;

public interface IKorepetytorService
{
    Task<bool> AddDateAsync(int tutorId, TerminDostepnosci date);
    Task<bool> RemoveDateAsync(int tutorId, TerminDostepnosci date);
}