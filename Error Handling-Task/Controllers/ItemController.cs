using Error_Handling_Task.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Error_Handling_Task.Controllers
{
    [Route("api/items")]
    [ApiController]
    public class ItemController : ControllerBase
    {
        private static List<Items> items = new List<Items>()
        { 
        
            new Items{Id=1,Title="Book",Description="dot net book"},
            new Items{Id=2,Title="Pen",Description="blue pen"}
        
        };

        [HttpGet]

        public IActionResult GetAll()
        {
            return Ok(items);
        }

        [HttpGet("{id}")]

        public IActionResult GetThisItem(int id)
        {
            var curent = items.FirstOrDefault(x => x.Id == id);
            if (curent == null)
            {
                return NotFound("curntly item not found");
            }
            return Ok(curent);
        }

        [HttpPost]

        public IActionResult AddItem(Items item)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            try
            {
                item.Id = items.Max(x => x.Id) + 1;
                items.Add(item);
                return CreatedAtAction(nameof(GetThisItem),
                    new { id = item.Id },
                    item);
            }
            catch (Exception)
            {
                return StatusCode(500, "somthing wrong");
            }
        }
        [HttpPut("{id}")]


        public IActionResult UpdateItem(int id,Items item)
        {

            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);

            }
            try
            {
                var curentItem = items.FirstOrDefault(x => x.Id == id);
                if (curentItem == null)
                {
                    return NotFound("not found");
                }

                curentItem.Title = item.Title;
                curentItem.Description = item.Description;

                return Ok("Updated");

            }
            catch (Exception)
            {
                return StatusCode(500, "server error");
            }

        }


    }
}
