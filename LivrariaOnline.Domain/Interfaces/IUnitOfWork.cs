namespace LivrariaOnline.Domain.Interfaces;

public interface IUnitOfWork
{
    Task CommitAsync();
}
