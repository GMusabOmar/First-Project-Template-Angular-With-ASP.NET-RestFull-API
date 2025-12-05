using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using workSpace.DataLayer;
using workSpace.Module;

namespace workSpace.Controllers
{
    [Route("api/AngularForAPI")]
    [ApiController]
    public class AngularForAPIController : ControllerBase
    {
        [HttpGet("GetAllData")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public ActionResult<IEnumerable<clsModule>> GetAllData()
        {
            var GetListData = clsDataLayer.GetAllData();
            if (GetListData != null)
                return Ok(GetListData);
            else
                return BadRequest("Not Found Data From API");
        }
    }
}
