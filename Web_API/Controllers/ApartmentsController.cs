using BLL;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace Web_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ApartmentsController : ControllerBase
    {
  
        private ApartmentBL bl = new ApartmentBL();
        [HttpGet]
        public ActionResult<List<ApartmentDto>> GetAll()
        {
            try
            {
                return Ok(bl.GetAll());
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpGet("{id}")]
        public ActionResult<ApartmentDto> GetById(int id)
        {
            try
            {
                ApartmentDto? apartment = bl.GetById(id);
                if (apartment == null)
                    return NotFound();
                return Ok(apartment);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPost]
        public ActionResult<ApartmentDto> Add([FromBody] ApartmentDto apartment)
        {
            try
            {
                var created = bl.Add(apartment);
                if (created == null)
                    return BadRequest("City is required");
                return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpPut("{id}")]
        public IActionResult Update(int id, [FromBody] ApartmentDto apartment)
        {
            if (id != apartment.Id)
                return BadRequest("The id in the URL does not match the id in the body");
            try
            {
                if (!bl.Update(apartment))
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                if (!bl.Delete(id))
                    return NotFound();
                return NoContent();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
