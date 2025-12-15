using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Reflection;
using System.Reflection.Metadata;
using WebApplication2.Data;
using WebApplication2.Filter;

namespace WebApplication2.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationsDbcontext dbcontext;
        private readonly ILogger<ProductsController> _logger;
      
        public ProductsController(ApplicationsDbcontext dbcontext,
            ILogger<ProductsController> logger)
        {
            this.dbcontext = dbcontext;
            this._logger = logger;

        }


        [HttpPost]
        [Route("createproduct")]
        public ActionResult<int> createproduct(Product product)
        {
          
            //product.Id = 1;
            dbcontext.Set<Product>().Add(product);
            dbcontext.SaveChanges();
            return product.Id;

        }

        [HttpPost]
        [Route("")]
        public ActionResult<Product> Createbyqurystring([FromQuery] Product _product, [FromQuery] Product _product1)
        {

            //نجيب كل البيانات عن البراماتر
            //MethodInfo method = typeof(ProductsController).GetMethod("Createbyqurystring");

            //// Get the parameters
            //ParameterInfo[] parameters = method.GetParameters();

            //// Get the number of parameters
            //int parameterCount = parameters.Length;

            //for (int i = 0; i < parameterCount; i++)
            //{
            //    Console.WriteLine($"Parameter '{parameters[i].Name}': Type: {parameters[i].ParameterType.Name}");



            dbcontext.Set<Product>().Add(_product);
            dbcontext.SaveChanges();
            //}

            return Ok(_product);

        }

        [HttpPut]
        [Route("")]
        public ActionResult<string> UpdateProducts(int id)
        {
            var product = dbcontext.Set<Product>().Find(id);
            if (product != null)

            {
                product.Name = "mohamed";
                dbcontext.Set<Product>().Update(product);

                dbcontext.SaveChanges();
                return product.Sku;
            }
            else
            {
                return NotFound();

            }
        }


        [HttpDelete]
        [Route("")]
        public ActionResult Deleteproduct(int id)
        {
            var product = dbcontext.Set<Product>().Find(id);
            if (product != null)

            {
                dbcontext.Set<Product>().Remove(product);
                dbcontext.SaveChanges();
                return Ok(id);
            }
            else
            {
                return NotFound();

            }

        }


        [HttpGet]
        [Route("{id}")]
        public ActionResult<Product> Modelbinding([FromRoute(Name = "id")] int key)
        {


            var product = dbcontext.Set<Product>().Find(key);

            return product == null ? NotFound() : Ok(product);
        }


        [HttpGet]
        [Route("Getproductbyid")]
        [Senstivityfilter]
        public ActionResult<Product> Getproductbyid(int id)
        {

            _logger.LogDebug("product  rrrrrrrrrrrrrrrrrrrrrrrrrrrrr #{id}", id);
            var product = dbcontext.Set<Product>().Find(id);
            if (product == null)
                _logger.LogWarning("rrrrrrrrrrrrrrrr was not found #{id}, {y}", id, DateTime.Now);
            return product == null ? NotFound() : Ok(product);
        }


        [HttpGet]
        [Route("")]
        public ActionResult<IEnumerable<Product>> Getproduct()
        {  
            var product = dbcontext.Set<Product>().ToList();
            return Ok(product);
        }


        [HttpGet]
        [Route("getasync")]
        public async Task getasync()
        {
           var x= process();
            var y = process2();
           await process();
            await process2();
            await Task.WhenAll(process(), process2());
            await Task.WhenAny(process(), process2());
            var y2 = x.ContinueWith(async t => await process2());
            var t=x.Status;
            Console.WriteLine("test11");
            Console.WriteLine("test12");
            Console.WriteLine("test13");
            return;
        }





        [Route("process")]
        private async Task<int> process()
        {

            for (int i = 7; i < 12; i++)
            {
           
                Console.WriteLine(i);
            }
            return 100;
        }
        [Route("process2")]
        private async Task<int> process2()
        {
            for (int i= 0; i < 5; i++) 
            {   await Task.Delay(5000);
                Console.WriteLine(i);
            }
              
            return 200;
        } 
    }
}
