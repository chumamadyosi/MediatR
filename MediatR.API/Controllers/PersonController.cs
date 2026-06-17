using MediatR.CL.Command;
using MediatR.CL.DataAccess;
using MediatR.CL.Models;
using MediatR.CL.Query;
using Microsoft.AspNetCore.Mvc;

namespace MediatR.API.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class PersonController : ControllerBase
    {

        private readonly ILogger<PersonController> _logger;
        //private IDataAccess _dataAccess;
       private IMediator _mediator;

        public PersonController(ILogger<PersonController> logger, /*IDataAccess dataAccess*/ IMediator mediator)
        {
            _logger = logger;
            //_dataAccess = dataAccess;
            _mediator = mediator;
        }
        [HttpGet("{id}")]
        public async Task<PersonModel> Get(int id)
        {
            return await _mediator.Send(new GetPersonByIdQuery(id));
        }

        [HttpGet(Name = "GetPeople")]
        public async Task<IEnumerable<PersonModel>> Get()
        {
            // return _dataAccess.GetPeople();
            return await _mediator.Send(new GetPersonListQuery());
        }

        [HttpPost("Insert")]
        public async Task<PersonModel> Post(PersonModel personModel)
        {
            return await _mediator.Send(new InsertPersonCommand(personModel));
            // return _dataAccess.InserPerson(personModel);
        }
    }
}
