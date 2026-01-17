using Amazon.S3;
using Amazon.S3.Model;
using Core.Application.Abstractions;
using Core.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace Core.Application.Services
{
    public class S3QueryService
    {
        private readonly IFileStorageService _storage;
        private readonly IAmazonS3 _s3Client;
        private readonly ILogger<S3QueryService> _logger;

        public S3QueryService(IFileStorageService storage, IAmazonS3 s3Client, ILogger<S3QueryService> logger)
        {
            _storage = storage;
            _s3Client = s3Client;
            _logger = logger;
        }

        public async Task<IReadOnlyList<string>> ListBucketsAsync()
        {
            _logger.LogInformation("Listing S3 buckets");
            try
            {
                var buckets = await _storage.ListBucketsAsync();
                _logger.LogInformation("Successfully retrieved {Count} buckets", buckets.Count);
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
                var objects = await _storage.ListObjectsAsync(bucket);
                _logger.LogInformation("Successfully retrieved {Count} objects from bucket: {Bucket}", objects.Count, bucket);
                return objects;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error listing objects in bucket: {Bucket}", bucket);
                throw;
            }
        }

        public async Task<string> GetObjectContentAsync(string bucket, string key)
        {
            _logger.LogInformation("Getting object content - Bucket: {Bucket}, Key: {Key}", bucket, key);
            try
            {
                var content = await _storage.GetObjectContentAsync(bucket, key);
                _logger.LogInformation("Successfully retrieved object content - Bucket: {Bucket}, Key: {Key}", bucket, key);
                return content;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting object content - Bucket: {Bucket}, Key: {Key}", bucket, key);
                throw;
            }
        }

        public string GetPresignedUrl(string bucketName, string objectKey, double durationMinutes = 15)
        {
            _logger.LogInformation("Generating presigned URL - Bucket: {Bucket}, Key: {Key}, Duration: {Duration}min", bucketName, objectKey, durationMinutes);
            try
            {
                var url = _s3Client.GetPreSignedURL(new GetPreSignedUrlRequest
                {
                    BucketName = bucketName,
                    Key = objectKey,
                    Expires = DateTime.UtcNow.AddMinutes(durationMinutes)
                });
                _logger.LogInformation("Successfully generated presigned URL for Key: {Key}", objectKey);
                return url;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating presigned URL - Bucket: {Bucket}, Key: {Key}", bucketName, objectKey);
                throw;
            }
        }
    }
}
