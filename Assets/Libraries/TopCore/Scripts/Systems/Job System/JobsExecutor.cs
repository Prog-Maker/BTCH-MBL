using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace TopCore
{
    internal class JobsExecutor
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public async UniTask ExecuteJobAsync(IJob job, CancellationToken cancellationToken = default)
        {
            await ExecuteJobsAsync(new[] { job }, cancellationToken);
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public async UniTask ExecuteJobsAsync(IEnumerable<IJob> jobs, CancellationToken cancellationToken = default)
        {
            var jobGroups = jobs.GroupBy(job => job.executionOrder).OrderBy(group => group.Key);

            foreach (var jobGroup in jobGroups)
            {
                await UniTask.WhenAll(jobGroup.Select(job => job.ExecuteAsync(cancellationToken)));
            }
        }
    }
}