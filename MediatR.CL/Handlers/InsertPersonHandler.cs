using MediatR.CL.Command;
using MediatR.CL.DataAccess;
using MediatR.CL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediatR.CL.Handlers
{
    public class InsertPersonHandler(IDataAccess dataAccess) : IRequestHandler<InsertPersonCommand, PersonModel>
    {
        private readonly IDataAccess _dataAccess = dataAccess;
        public Task<PersonModel> Handle(InsertPersonCommand request, CancellationToken cancellationToken)
        {
            return Task.FromResult(_dataAccess.InserPerson(request.person));
        }
    }
}
