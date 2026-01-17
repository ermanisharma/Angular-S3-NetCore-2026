using Core.Application.Abstractions;
using Core.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Hosting;
using Presentation.API.Models;
using System.ComponentModel.DataAnnotations;

namespace Presentation.API.Controllers
{
    [ApiController]
    [Route("api/s3")]
    public class S3Controller : ControllerBase
    {
        private readonly S3QueryService _service;
        private readonly IFileStorageService _storage;
        private readonly IConfiguration _config;
        private readonly ILogger<S3Controller> _logger;
        private readonly IWebHostEnvironment _environment;
        readonly string bucketName;

        public S3Controller(S3QueryService service, IFileStorageService fileStorage, IConfiguration config, ILogger<S3Controller> logger, IWebHostEnvironment environment)
        {
            _service = service;
            _storage = fileStorage;
            _config = config;
            _logger = logger;
            _environment = environment;
            bucketName = _config["S3Config:BucketName"] ?? string.Empty;
        }
        [HttpGet("content")]
        //[ResponseCache(Duration = 300, VaryByQueryKeys = new[] { "key" })]
        public async Task<IActionResult> GetContent([FromQuery, Required, MinLength(1)] string? key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return BadRequest(new ErrorResponse 
                { 
                    Error = "Key parameter is required", 
                    StatusCode = 400 
                });
            }

            if (string.IsNullOrWhiteSpace(bucketName))
            {
                _logger.LogError("Bucket name is not configured");
                return StatusCode(500, new ErrorResponse 
                { 
                    Error = "Server configuration error", 
                    StatusCode = 500 
                });
            }

            _logger.LogInformation("GET /api/s3/content - Key: {Key}", key);
            try
            {
                var content = await _service.GetObjectContentAsync(bucketName, key);
                _logger.LogInformation("Successfully returned content for Key: {Key}", key);
                return Ok(content);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to get content for Key: {Key}", key);
                return StatusCode(500, new ErrorResponse 
                { 
                    Error = "An error occurred while retrieving content", 
                    Details = _environment.IsDevelopment() ? ex.Message : null,
                    StatusCode = 500 
                });
            }
        }

        //[HttpGet("buckets")]
        //public async Task<IActionResult> GetBuckets()
        //{
        //    var buckets = await _service.ListBucketsAsync();
        //    return Ok(buckets);
        //}

        //[HttpGet("{bucket}/objects")]
        //public async Task<IActionResult> GetObjects(string bucket)
        //{
        //    var objects = await _service.ListObjectsAsync(bucket);
        //    return Ok(objects);
        //}

        //[HttpGet("{bucket}/object")]
        //public async Task<IActionResult> GetObject([FromQuery] string key)
        //{
        //    var content = await _service.GetObjectContentAsync(bucketName, key);
        //    return Ok(content);
        //}
         
        // Most efficient way to stream the file to the client rather downlowd the file 
        
        [HttpGet("download")]
        public async Task<IActionResult> DownloadFile([FromQuery, Required, MinLength(1)] string? key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return BadRequest(new ErrorResponse 
                { 
                    Error = "Key parameter is required", 
                    StatusCode = 400 
                });
            }

            if (string.IsNullOrWhiteSpace(bucketName))
            {
                _logger.LogError("Bucket name is not configured");
                return StatusCode(500, new ErrorResponse 
                { 
                    Error = "Server configuration error", 
                    StatusCode = 500 
                });
            }

            _logger.LogInformation("GET /api/s3/download - Key: {Key}", key);
            try
            {
                var stream = await _storage.GetFileStreamAsync(key);
                _logger.LogInformation("Successfully streaming file for Key: {Key}", key);
                return File(stream, "application/octet-stream", key);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to download file for Key: {Key}", key);
                return StatusCode(500, new ErrorResponse 
                { 
                    Error = "An error occurred while downloading the file", 
                    Details = _environment.IsDevelopment() ? ex.Message : null,
                    StatusCode = 500 
                });
            }
        }

        [HttpGet("secure-link")]
        public IActionResult GetSecureLink([FromQuery, Required, MinLength(1)] string? key)
        {
            if (string.IsNullOrWhiteSpace(key))
            {
                return BadRequest(new ErrorResponse 
                { 
                    Error = "Key parameter is required", 
                    StatusCode = 400 
                });
            }

            if (string.IsNullOrWhiteSpace(bucketName))
            {
                _logger.LogError("Bucket name is not configured");
                return StatusCode(500, new ErrorResponse 
                { 
                    Error = "Server configuration error", 
                    StatusCode = 500 
                });
            }

            _logger.LogInformation("GET /api/s3/secure-link - Key: {Key}", key);
            try
            {
                var url = _service.GetPresignedUrl(bucketName, key);
                _logger.LogInformation("Successfully generated secure link for Key: {Key}", key);
                return Ok(new PresignedUrlResponse { Url = url });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to generate secure link for Key: {Key}", key);
                return StatusCode(500, new ErrorResponse 
                { 
                    Error = "An error occurred while generating secure link", 
                    Details = _environment.IsDevelopment() ? ex.Message : null,
                    StatusCode = 500 
                });
            }
        }
    }
}
