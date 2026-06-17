using MediatR.CL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediatR.CL.Query
{
   public record GetPersonByIdQuery(int Id) : IRequest<PersonModel>;
}
