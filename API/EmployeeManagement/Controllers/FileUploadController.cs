using Data.Models.Dto;
using Data.Models.Entities;
using EmployeeManagement.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.EntityFrameworkCore;
using System;

namespace EmployeeManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FileUploadController : ControllerBase
    {


        private readonly HRDbContext _hRDbContext;

        private static IWebHostEnvironment _webHostEnvironment;

        public FileUploadController(IWebHostEnvironment webHostEnvironment, HRDbContext hRDbContext)
        {
            _webHostEnvironment = webHostEnvironment;

            _hRDbContext = hRDbContext;
        }

        [HttpPost]
        public async Task<string> Upload([FromForm] Documents obj)
        {
            if (obj.files.Length > 0)
            {
                try
                {
                    obj.datecreated = DateTime.Now;
                    var result = await _hRDbContext.documents.AddAsync(obj);
                    await _hRDbContext.SaveChangesAsync();

                    // Ensure the Documents directory exists
                    string documentsPath = Path.Combine(_webHostEnvironment.WebRootPath, "Documents");
                    if (!Directory.Exists(documentsPath))
                    {
                        Directory.CreateDirectory(documentsPath);
                    }

                    // Generate a unique file name using GUID and preserve the file extension
                    string fileExtension = Path.GetExtension(obj.files.FileName);
                    string newFileName = Guid.NewGuid().ToString() + fileExtension;
                    string fullPath = Path.Combine(documentsPath, newFileName);

                    // Save the file
                    using (FileStream fileStream = System.IO.File.Create(fullPath))
                    {
                        await obj.files.CopyToAsync(fileStream);
                        await fileStream.FlushAsync();
                    }

                    // Update the file path in the database object
                    obj.filepath = newFileName;
                    await _hRDbContext.SaveChangesAsync();

                    return "\\Documents\\" + newFileName;
                }
                catch (Exception ex)
                {
                    return ex.ToString();
                }

            }
            else
            {
                return "Upload Failed";
            }
        }


        [HttpGet("{id:int}")]

        public async Task<ActionResult<IEnumerable<Documents>>> GetDocument(int id)
        {
            try
            {
                var docs = await _hRDbContext.documents.Where(d => d.EmployeeId == id).ToListAsync();



                if (docs == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(docs);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }

        [HttpPost]
        [Route("download/{id}")]

        public async Task<ActionResult> download(int id)
        {
            var provider = new FileExtensionContentTypeProvider();



            var document = await _hRDbContext.documents.FindAsync(id);

            if (document == null)

                return NotFound();

            var file = Path.Combine(_webHostEnvironment.WebRootPath + "\\Documents\\" + document.filepath);

            // string contentType;

            if (provider.TryGetContentType(file, out var contentType))
            {
                contentType = "application/octet-stream";
            }
            else
            {
                return NotFound();
            }

            byte[] fileBytes;

            if (System.IO.File.Exists(file))
            {
                fileBytes = System.IO.File.ReadAllBytes(file);
            }
            else
            {
                return NotFound();
            }

            return File(fileBytes, contentType, document.filepath);
        }

        [HttpGet("listFileTypes")]

        public async Task<ActionResult<IEnumerable<FileType>>> GetFileTypes()
        {
            try
            {
                var files = await _hRDbContext.fileType.OrderBy(file => file.name).ToListAsync();



                if (files == null)
                {
                    return NotFound();
                }
                else
                {
                    return Ok(files);
                }

            }
            catch (Exception)
            {

                throw;
            }

        }


    }
}
