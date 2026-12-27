#nullable enable

using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using ClassicUO.Utility.Logging;

namespace ClassicUO.Configuration;

/// <summary>Keeps two open clients from writing the same file at once.</summary>
internal sealed class CrossProcessLock : IDisposable
{
    private static readonly TimeSpan Timeout = TimeSpan.FromSeconds(10);

    private readonly Mutex _mutex;
    private readonly bool _acquired;

    public CrossProcessLock(string key)
    {
        _mutex = new Mutex(false, BuildMutexName(key));

        try
        {
            _acquired = _mutex.WaitOne(Timeout);

            if (!_acquired)
                Log.Warn($"Timed out acquiring cross-process lock for '{key}'; proceeding anyway.");
        }
        catch (AbandonedMutexException)
        {
            // A previous owner crashed without releasing; we now own the mutex.
            _acquired = true;
        }
    }

    public void Dispose()
    {
        if (_acquired)
            try { _mutex.ReleaseMutex(); }
            catch
            {
                /* best effort */
            }

        _mutex.Dispose();
    }

    private static string BuildMutexName(string key)
    {
        // Named mutexes can't contain path separators, so hash the path into a stable, valid name.
        string hash = Convert.ToHexString(SHA1.HashData(Encoding.UTF8.GetBytes(key)));

        // The Global\ prefix makes the mutex machine-wide on Windows; it isn't used on Unix.
        string prefix = CUOEnviroment.IsUnix ? string.Empty : "Global\\";

        return $"{prefix}TazUO_JsonSave_{hash}";
    }
}
