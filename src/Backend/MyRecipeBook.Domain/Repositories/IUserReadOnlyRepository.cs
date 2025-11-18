namespace MyRecipeBook.Domain.Repositories
{
    public interface IUserReadOnlyRepository
    {
        public Task<bool> ExistsActiveUserWithEmail(string email);
    }
}
