using MediatR.CL.DataAccess;
using MediatR.CL.Models;
using MediatR.CL.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediatR.CL.Handlers
{
    public class GetPersonByIdHandler : IRequestHandler<GetPersonByIdQuery, PersonModel>
    {
        private readonly IDataAccess _dataAccess;

        public GetPersonByIdHandler(IDataAccess dataAccess)
        {
            _dataAccess = dataAccess;
        }
        async Task<PersonModel> IRequestHandler<GetPersonByIdQuery, PersonModel>.Handle(GetPersonByIdQuery request, CancellationToken cancellationToken)
        {
            return await _dataAccess.GetById(request.Id);
        }
    }
}
