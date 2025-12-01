using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MyFirstAspNetCoreWebApi.Models;
using System;

namespace MyFirstAspNetCoreWebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ShopContext _context;
        public ProductsController(ShopContext context)
        {
            _context = context;
            _context.Database.EnsureCreated();
        }

        //ActionResult is a return type in ASP.NET Core that lets your controller send different kinds of responses,
        //like data or error messages.
        [HttpGet]
        public async Task< ActionResult>  GetAllProducts()
        {
            // Method implementation goes here
            return Ok(await _context.Products.ToArrayAsync());
        }

        //An asynchronous action lets the controller run tasks without waiting, so the app stays fast and responsive.
        [HttpGet("{Id}")]
        public async Task<ActionResult> GetProduct(int Id)
        {
            var product = await _context.Products.FindAsync(Id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }
        [HttpGet("Available")]
        public async Task<ActionResult<IEnumerable<Product>>> GetAvailableProducts()
        {
           
            return await _context.Products.Where(p => p.IsAvailable).ToArrayAsync();
        }

        [HttpPost]
        public async Task<ActionResult> PostProduct(Product product)
        {
            if(!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }
            _context.Products.Add(product);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetProduct), new { Id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> PutProduct(int id,Product product)
        {
            if(id != product.Id)
            {
                return BadRequest();
            }
            _context.Entry(product).State = EntityState.Modified;
            try
            {
                await _context.SaveChangesAsync();
            }
            catch(DbUpdateConcurrencyException)
            {
                if (!_context.Products.Any(p => p.Id == id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> DeleteProduct([FromRoute]int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
