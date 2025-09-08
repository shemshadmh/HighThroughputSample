using HighThroughputSample.Application.CommandsAndQueries.PageViews.Commands;
using HighThroughputSample.Application.CommandsAndQueries.PageViews.Queries;
using HighThroughputSample.Application.Dtos.PageViews;
using HighThroughputSample.Shared.Abstractions.Commands;
using HighThroughputSample.Shared.Abstractions.Queries;
using Microsoft.AspNetCore.Mvc;

namespace HighThroughputSample.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PageViewsController : BaseController
    {
        private readonly ICommandDispatcher _commandDispatcher;
        private readonly IQueryDispatcher _queryDispatcher;

        public PageViewsController(ICommandDispatcher commandDispatcher, IQueryDispatcher queryDispatcher)
        {
            _commandDispatcher = commandDispatcher;
            _queryDispatcher = queryDispatcher;
        }

        [HttpGet("{PageViewUrl}")]
        public async Task<ActionResult<PageViewDto>> Get([FromRoute] GetPageViewQuery query)
        {
            var result = await _queryDispatcher.QueryAsync(query);
            return OkOrNotFound(result);
        }

        [HttpPost]
        public async Task<IActionResult> Post([FromBody] AddPageViewCommand command)
        {
            await _commandDispatcher.DispatchAsync(command);
            return CreatedAtAction(nameof(Get), new { id = command.Id }, null);
        }
    }
}
