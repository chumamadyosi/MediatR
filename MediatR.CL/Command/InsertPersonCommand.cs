using MediatR.CL.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MediatR.CL.Command
{
    public record InsertPersonCommand(PersonModel person) : IRequest<PersonModel>;
}
