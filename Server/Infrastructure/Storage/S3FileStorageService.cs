using Amazon.S3;
using Core.Application.Abstractions;
using Core.Domain.Entities;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace Infrastructure.Storage
{
    public class S3FileStorageService : IFileStorageService
    {
        private readonly IAmazonS3 _s3;
        private readonly IConfiguration _config;
        private readonly ILogger<S3FileStorageService> _logger;

        public S3FileStorageService(IAmazonS3 s3, IConfiguration config, ILogger<S3FileStorageService> logger)
        {
            _s3 = s3;
            _config = config;
            _logger = logger;
        }

        public async Task<Stream> GetFileStreamAsync(string key)
        {
            _logger.LogInformation("Getting file stream for Key: {Key}", key);
            try
            {
                var response = await _s3.GetObjectAsync(new Amazon.S3.Model.GetObjectRequest
                {
                    BucketName = _config["S3Config:BucketName"],
                    Key = key
                });
                _logger.LogInformation("Successfully retrieved file stream for Key: {Key}", key);
                return response.ResponseStream;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting file stream for Key: {Key}", key);
                throw;
            }
        }

        public async Task<string> GetObjectContentAsync(string bucket, string key)
        {
            _logger.LogInformation("Getting object content - Bucket: {Bucket}, Key: {Key}", bucket, key);
            try
            {
                var response = await _s3.GetObjectAsync(bucket, key);
                using var reader = new StreamReader(response.ResponseStream);
                var content = await reader.ReadToEndAsync();
                _logger.LogInformation("Successfully retrieved object content - Bucket: {Bucket}, Key: {Key}", bucket, key);
                return content;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting object content - Bucket: {Bucket}, Key: {Key}", bucket, key);
                throw;
            }
        }

        public async Task<IReadOnlyList<string>> ListBucketsAsync()
        {
            _logger.LogInformation("Listing S3 buckets");
            try
            {
                var response = await _s3.ListBucketsAsync();
                var buckets = response.Buckets.Select(b => b.BucketName).ToList();
                _logger.LogInformation("Successfully listed {Count} buckets", buckets.Count);
                return buckets;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing S3 buckets");
                throw;
            }
        }

        public async Task<IReadOnlyList<S3ObjectInfo>> ListObjectsAsync(string bucket)
        {
            _logger.LogInformation("Listing objects in bucket: {Bucket}", bucket);
            try
            {
                var response = await _s3.ListObjectsV2Async(new Amazon.S3.Model.ListObjectsV2Request { BucketName = bucket });
                var objects = response.S3Objects.Select(o => new S3ObjectInfo
                {
                    Key = o.Key,
                    Size = o.Size ?? 0,
                    LastModified = o.LastModified ?? DateTime.MinValue
                }).ToList();
                _logger.LogInformation("Successfully listed {Count} objects in bucket: {Bucket}", objects.Count, bucket);
                return objects;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing objects in bucket: {Bucket}", bucket);
                throw;
            }
        }
    }
}
