using System;
using System.ComponentModel;
using System.IO.Pipes;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace MiniTodo.Services
{
    public class SingleInstanceService : IDisposable
    {
        private const string MutexName = "MiniTodo.Singleton";
        private const string PipeName = "MiniTodo.CommandPipe";
        public const string ShowInputCommand = "show-input";

        private Mutex _mutex;
        private bool _ownsMutex;
        private CancellationTokenSource _cancellationTokenSource;

        public event EventHandler<string> CommandReceived;

        public bool TryAcquire()
        {
            _mutex = new Mutex(true, MutexName, out _ownsMutex);
            if (_ownsMutex)
            {
                _cancellationTokenSource = new CancellationTokenSource();
                StartServer(_cancellationTokenSource.Token);
                return true;
            }

            TrySendCommand(ShowInputCommand);
            return false;
        }

        public void Dispose()
        {
            if (_cancellationTokenSource != null)
            {
                _cancellationTokenSource.Cancel();
                _cancellationTokenSource.Dispose();
                _cancellationTokenSource = null;
            }

            if (_ownsMutex && _mutex != null)
            {
                _mutex.ReleaseMutex();
            }

            if (_mutex != null)
            {
                _mutex.Dispose();
                _mutex = null;
            }
        }

        private void StartServer(CancellationToken cancellationToken)
        {
            Task.Factory.StartNew(() =>
            {
                while (!cancellationToken.IsCancellationRequested)
                {
                    try
                    {
                        using (var server = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Message, PipeOptions.Asynchronous))
                        {
                            IAsyncResult result = server.BeginWaitForConnection(null, null);
                            WaitHandle[] waitHandles = new WaitHandle[] { cancellationToken.WaitHandle, result.AsyncWaitHandle };
                            int signaled = WaitHandle.WaitAny(waitHandles);

                            if (signaled == 0)
                            {
                                return;
                            }

                            server.EndWaitForConnection(result);
                            using (var reader = new StreamReader(server))
                            {
                                string command = reader.ReadLine();
                                if (!string.IsNullOrWhiteSpace(command))
                                {
                                    var handler = CommandReceived;
                                    if (handler != null)
                                    {
                                        handler(this, command);
                                    }
                                }
                            }
                        }
                    }
                    catch
                    {
                    }
                }
            }, cancellationToken, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        }

        private static void TrySendCommand(string command)
        {
            try
            {
                using (var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out))
                {
                    client.Connect(300);
                    using (var writer = new StreamWriter(client))
                    {
                        writer.AutoFlush = true;
                        writer.WriteLine(command);
                    }
                }
            }
            catch
            {
            }
        }
    }
}
