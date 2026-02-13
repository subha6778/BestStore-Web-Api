using BestStoreApi.Models;
using BestStoreApi.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServiceContracts;
using ServiceContracts.DTO;

namespace BestStoreApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {

        private readonly IProductService _productService;

        public ProductsController(IProductService productService)
        {
            _productService = productService;
        }


        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            return Ok(_productService.GetCategories());
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(string? search,string? category,int? minPrice,int? maxPrice,
                                              string? sort,string? order,int page = 1)
        {
            var query = new ProductQueryDto
            {
                Search = search,
                Category = category,
                MinPrice = minPrice,
                MaxPrice = maxPrice,
                Sort = sort,
                Order = order,
                Page = page
            };

            var result = await _productService.GetProductsAsync(query);

            return Ok(new
            {
                Products = result.Items,
                result.TotalPages,
                result.PageSize,
                result.Page
            });
        }

        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetProduct(Guid id)
        {
            var product = await _productService.GetProductAsync(id);
            return Ok(product);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProduct([FromForm] ProductRequest request)
        {
            var product = await _productService.CreateAsync(request);
            return Ok(product);
        }

        [HttpPut("{id:guid}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromForm] ProductRequest request)
        {
            var product = await _productService.UpdateAsync(id, request);
            return Ok(product);
        }


        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            await _productService.DeleteAsync(id);
            return Ok();
        }












        /*
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;
        private readonly List<string> listCategories = new List<string>()
        {
            "Phones", "Computers", "Accessories", "Printers", "Cameras", "Other"
        };


        public ProductsController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet("categories")]
        public IActionResult GetCategories()
        {
            return Ok(listCategories);
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts(string? search, string? category,
            int? minPrice, int? maxPrice,
            string? sort, string? order,
            int? page)
        {
            IQueryable<Product> query =  _context.Products;

            // search functionality
            if (search != null)
            {
                query = query.Where(p => p.Name.Contains(search) || p.Description.Contains(search));
            }

            if (category != null)
            {
                query = query.Where(p => p.Category == category);
            }

            if (minPrice != null)
            {
                query = query.Where(p => p.Price >= minPrice);
            }

            if (maxPrice != null)
            {
                query = query.Where(p => p.Price <= maxPrice);
            }

            // sort functionality
            if (sort == null) sort = "productid";
            if (order == null || order != "asc") order = "desc";

            if (sort.ToLower() == "name")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Name);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Name);
                }
            }
            else if (sort.ToLower() == "brand")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Brand);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Brand);
                }
            }
            else if (sort.ToLower() == "category")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Category);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Category);
                }
            }
            else if (sort.ToLower() == "price")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.Price);
                }
                else
                {
                    query = query.OrderByDescending(p => p.Price);
                }
            }
            else if (sort.ToLower() == "date")
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.CreatedAt);
                }
                else
                {
                    query = query.OrderByDescending(p => p.CreatedAt);
                }
            }
            else
            {
                if (order == "asc")
                {
                    query = query.OrderBy(p => p.ProductId);
                }
                else
                {
                    query = query.OrderByDescending(p => p.ProductId);
                }
            }


            // pagination functionality
            if (page == null || page < 1) page = 1;

            int pageSize = 5;
            int totalPages = 0;

            decimal count =  await query.CountAsync();
            totalPages = (int)Math.Ceiling(count / pageSize);

            query = query.Skip((int)(page - 1) * pageSize).Take(pageSize);


            var products = await  query.ToListAsync();
             var productResponse  = products.Select(e=>e.ToProductResponse()).ToList();

            var response = new
            {
                Products = productResponse,
                TotalPages = totalPages,
                PageSize = pageSize,
                Page = page
            };

            return Ok(response);
        }

        [HttpGet("{id:guid}")]
        public  async Task<IActionResult> GetProduct(Guid id)
        {
            //var product = await _context.Products.FindAsync(id);


           //var product = _context.Products
                   //     .FromSqlRaw("EXEC GetProductById @Id={0}", id)
                   //     .AsEnumerable()
                    //    .FirstOrDefault();
             







            var list = await _context.Products
                    .FromSqlRaw("EXEC GetProductById @Id={0}", id)
                     .ToListAsync();


            var product = list.FirstOrDefault();



            if (product == null)
            {
                return NotFound();
            }
            var productResonse=product.ToProductResponse();

            return Ok(productResonse);
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateProduct([FromForm] ProductRequest productRequest)
        {
            if (!listCategories.Contains(productRequest.Category))
            {
                ModelState.AddModelError("Category", "Please select a valid category");
                return BadRequest(ModelState);
            }

            if (productRequest.ImageFile == null)
            {
                ModelState.AddModelError("ImageFile", "The Image File is required");
                return BadRequest(ModelState);
            }

            // save the image on the server
            string imageFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
            imageFileName += Path.GetExtension(productRequest.ImageFile.FileName);

            string imagesFolder = _env.WebRootPath + "/images/products/";

            var filePath = Path.Combine(imagesFolder, imageFileName);

            using (var stream = new FileStream(filePath,FileMode.CreateNew))
            {
                await productRequest.ImageFile.CopyToAsync(stream);
            }


                Product product= productRequest.ToProduct();
               product.ImageFileName = imageFileName;
                    

                _context.Products.Add(product);
                 await _context.SaveChangesAsync();

              ProductResponse productResponse = product.ToProductResponse();

               return Ok(productResponse);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(Guid id, [FromForm] ProductRequest productRequest)
        {

            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            if (!listCategories.Contains(productRequest.Category))
            {
                ModelState.AddModelError("Category", "Please select a valid category");
                return BadRequest(ModelState);
            }

          

            string imageFileName = product.ImageFileName;
            if (productRequest.ImageFile != null)
            {
               
                imageFileName = DateTime.Now.ToString("yyyyMMddHHmmssfff");
                imageFileName += Path.GetExtension(productRequest.ImageFile.FileName);

                string imagesFolder = _env.WebRootPath + "/images/products/";

                string filePath=Path.Combine(imagesFolder, imageFileName);
                using (var stream = new FileStream(filePath,FileMode.CreateNew))
                {
                   await productRequest.ImageFile.CopyToAsync(stream);
                }

                string oldPath = Path.Combine(imagesFolder, product.ImageFileName);

                if (System.IO.File.Exists(oldPath))
                {
                    System.IO.File.Delete(oldPath); // synchronous, safe
                }


            }
            // update the product in the database
            product.Name = productRequest.Name;
            product.Brand = productRequest.Brand;
            product.Category = productRequest.Category;
            product.Price = productRequest.Price;
            product.Description = productRequest.Description ?? "";
            product.ImageFileName = imageFileName;

            await _context.SaveChangesAsync();

            var productResonse=product.ToProductResponse();

            return Ok(productResonse);
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(Guid id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            // delete the image on the server
            string imagesFolder = _env.WebRootPath + "/images/products/";
            string filePatg = Path.Combine(imagesFolder, product.ImageFileName);
            if (System.IO.File.Exists(filePatg))
            {
                System.IO.File.Delete(filePatg);
            }


            // delete the product from the database
            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return Ok();
        }
        */


    }
}