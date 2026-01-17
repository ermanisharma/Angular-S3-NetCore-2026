using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Application.Abstractions
{
    public interface IMcpAgentService
    {
        Task<object> ExecuteAsync(string tool, Dictionary<string, object> input);

    }
}
