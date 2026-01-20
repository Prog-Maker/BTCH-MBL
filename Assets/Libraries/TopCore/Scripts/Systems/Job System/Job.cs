using System.Threading;
using Cysharp.Threading.Tasks;

namespace TopCore
{
    public abstract class Job : IJob
    {
        public int executionOrder { get; }

        protected Job(int aExecutionOrder)
        {
            executionOrder = aExecutionOrder;
        }

        public abstract UniTask ExecuteAsync(CancellationToken cancellationToken = default);
    }
}