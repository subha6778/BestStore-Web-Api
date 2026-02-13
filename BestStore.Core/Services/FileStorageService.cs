using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using ServiceContracts;
using ServiceContracts.DTO;


namespace Services
{
    public class FileStorageService: IFileStorageService
    {
        private readonly IWebHostEnvironment _env;

        public FileStorageService(IWebHostEnvironment env)
        {
            _env = env;
        }

        public void DeleteProductImage(string fileName)
        {


            string folder = _env.WebRootPath + "/images/products/";



            string path = Path.Combine(folder, fileName);

            //string path = Path.Combine(_env.WebRootPath, "images/products", fileName);

            if (System.IO.File.Exists(path))
            {
                System.IO.File.Delete(path); // synchronous, safe
            }

        }

        public async Task<string> SaveProductImageAsync(IFormFile file)
        {
            string fileName = DateTime.Now.ToString("yyyyMMddHHmmssfff")
                              + Path.GetExtension(file.FileName);

          //  string folder = Path.Combine(_env.WebRootPath, "images/products");

            string folder = _env.WebRootPath + "/images/products/";



            string path = Path.Combine(folder, fileName);

            using (var stream = new FileStream(path, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return fileName;
        }

    }
}
