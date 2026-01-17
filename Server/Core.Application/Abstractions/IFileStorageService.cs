using Core.Domain.Entities;

namespace Core.Application.Abstractions
{
    public interface IFileStorageService
    {
        Task<IReadOnlyList<string>> ListBucketsAsync();
        Task<IReadOnlyList<S3ObjectInfo>> ListObjectsAsync(string bucket);
        Task<string> GetObjectContentAsync(string bucket, string key);
        Task<Stream> GetFileStreamAsync(string key);
    }
}
