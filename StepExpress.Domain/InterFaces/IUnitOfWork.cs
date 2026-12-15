namespace StepExpress.Domain.Interfaces
{
	public interface IUnitOfWork
	{
		Task SaveChangesAsync();
	}
}
