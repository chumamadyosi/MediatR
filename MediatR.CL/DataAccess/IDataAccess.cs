using MediatR.CL.Models;

namespace MediatR.CL.DataAccess
{
    public interface IDataAccess
    {
        Task<PersonModel> GetById(int id);
        List<PersonModel> GetPeople();
        PersonModel InserPerson(PersonModel person);
    }
}