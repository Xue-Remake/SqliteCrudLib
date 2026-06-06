using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SqliteCrudLib.Infrastructure
{
    /// <summary>
    /// 基于 SemaphoreSlim 的异步锁
    /// </summary>
    public sealed class AsyncLock : IDisposable
    {
        private readonly SemaphoreSlim _semaphore = new(1, 1);

        public async Task<IDisposable> LockAsync()
        {
            await _semaphore.WaitAsync();
            return new ReleaseWrapper(_semaphore);
        }
        public void Dispose()
        {
            _semaphore?.Dispose();
        }
        private sealed class ReleaseWrapper : IDisposable
        {
            private readonly SemaphoreSlim _semaphore;
            private bool _disposed;
            public ReleaseWrapper(SemaphoreSlim semaphore) => _semaphore = semaphore;
            public void Dispose()
            {
                if (!_disposed)
                {
                    _semaphore.Release();
                    _disposed = true;
                }
            }
        }
    }
}
