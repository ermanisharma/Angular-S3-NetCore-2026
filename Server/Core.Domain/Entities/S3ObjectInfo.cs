using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Domain.Entities
{
    public class S3ObjectInfo
    {
        public string Key { get; set; } = string.Empty;
        public long Size { get; set; }
        public DateTime LastModified { get; set; }
    }
}
