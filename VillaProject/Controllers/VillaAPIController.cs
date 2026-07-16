using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using VillaProject.Models;

namespace VillaProject.Controllers
{
    [Route("api/VillaAPI")]
    [ApiController]
    public class VillaAPIController : ControllerBase
    {
       public static List<Villa> villas = new List<Villa>
        {
            new Villa{Id = 1, Name = "Pool View" },
            new Villa{Id = 2, Name = "Beach View" }
        };

        private readonly ILogger<VillaAPIController> _logger;

        public VillaAPIController(ILogger<VillaAPIController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public ActionResult<IEnumerable<Villa>> GetVillas()
        {
            _logger.LogInformation("Getting all villas");
            return Ok(villas);
        }

        [HttpGet("id")]
        public ActionResult<Villa> GetVilla(int id)
        {
            _logger.LogInformation($"Getting villa with id: {id}");
            if (id==0){return BadRequest(); }
            var villa=villas.FirstOrDefault(v => v.Id == id);
            if(villa == null)
            {
                return NotFound();
            }
            return Ok(villa);

        }

        [HttpPost]
        public ActionResult<Villa> CreateVilla([FromBody] Villa villa)
        {
            if (villa == null)
            {
                return BadRequest();
            }

            villa.Id = villas.Max(v => v.Id) + 1;
            villas.Add(villa);
            
            return Ok(villas);
        }

        [HttpDelete("id")]
        public IActionResult DeleteVilla(int id)
        {
            if(id==0)
            {
                return BadRequest();
            }

            var villa = villas.FirstOrDefault(u => u.Id == id);
            if(villa==null)
            {
                return NotFound();
            }
            //Delete the villa
            villas.Remove(villa);

            return NoContent();//You can return Ok response as well.
        }

        [HttpPut]
        public IActionResult UpdateVilla(int id, [FromBody]Villa v)
        {
            if(v == null || id !=v.Id)
            {
                return BadRequest();
            }

            var villaToUpdate = villas.FirstOrDefault(u => u.Id == id);
            villaToUpdate.Name = v.Name;

            return NoContent();
        }

       
    }
}
