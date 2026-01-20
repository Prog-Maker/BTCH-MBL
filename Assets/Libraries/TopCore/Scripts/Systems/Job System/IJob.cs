using Cysharp.Threading.Tasks;
using System.Threading;

namespace TopCore
{
    public interface IJob
    {
        int executionOrder { get; }

        UniTask ExecuteAsync(CancellationToken cancellationToken = default);
    }
}