namespace YourProject.Interfaces
{
    public interface IBaseService<T>
    {
        List<T> GetAll();

        T GetById(int id);

        void Delete(int id);

        List<T> Search(Func<T, bool> predicate);
    }
}
