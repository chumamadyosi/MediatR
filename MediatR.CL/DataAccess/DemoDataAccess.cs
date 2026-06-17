using MediatR.CL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediatR.CL.DataAccess
{
    public class DemoDataAccess : IDataAccess
    {
        private List<PersonModel> people = new();
        public DemoDataAccess()
        {
            people.Add(new PersonModel { Id = 1, FirstName = "Chuma", LastName = "Madyosi" });
            people.Add(new PersonModel { Id = 1, FirstName = "Petrat", LastName = "Sue" });
        }

        public PersonModel GetById(int id)
        {
            return people.FirstOrDefault(x => x.Id == id)!;
        }

        public List<PersonModel> GetPeople()
        {
            return people;
        }
        public PersonModel InserPerson(PersonModel person)
        {
            person.Id = people.Max(x => x.Id);
            people.Add((PersonModel)person);
            return person;
        }

    }

}
