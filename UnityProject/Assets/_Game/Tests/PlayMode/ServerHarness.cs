using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Net.Sockets;
using UnityEngine;

namespace Game.Client.Tests
{
    /// <summary>
    /// Builds and runs the real GameProto.Server (dotnet) on a free local port with a throw-away
    /// SQLite file, for client↔server tests run inside the Unity Editor.
    /// </summary>
    public sealed class ServerHarness : IDisposable
    {
        public int Port { get; private set; }
        public string WsUrl => $"ws://127.0.0.1:{Port}/ws";
        public string Log { get { lock (_log) return string.Join("\n", _log); } }
        public bool HasExited => _process == null || _process.HasExited;

        private Process _process;
        private string _dbPath;
        private readonly List<string> _log = new List<string>();

        public static string RepoRoot => Path.GetFullPath(Path.Combine(Application.dataPath, "..", ".."));
        public static string ServerProject => Path.Combine(RepoRoot, "Server", "src", "GameProto.Server");

        /// <summary>
        /// Separate build output (git-ignored Server/bin/), so a dev server started with `dotnet run` — which locks
        /// Server/src/*/bin — does not make these tests fail to build.
        /// </summary>
        public static string ArtifactsDir => Path.Combine(RepoRoot, "Server", "bin", "_unity_harness");

        /// <summary>Builds and starts the server. Returns false (with a reason) when dotnet or the build is unavailable.</summary>
        public bool TryStart(out string error)
        {
            if (!RunDotnet($"build \"{ServerProject}\" -c Debug -nologo -v q --artifacts-path \"{ArtifactsDir}\"", 300_000, out var buildOutput))
            {
                error = "dotnet build of GameProto.Server failed or dotnet is missing:\n" + buildOutput;
                return false;
            }
            var dll = Path.Combine(ArtifactsDir, "bin", "GameProto.Server", "debug", "GameProto.Server.dll");
            if (!File.Exists(dll)) { error = "missing " + dll; return false; }

            Port = FreePort();
            _dbPath = Path.Combine(Path.GetTempPath(), $"gp_unity_test_{Guid.NewGuid():N}.db");
            var psi = new ProcessStartInfo("dotnet", $"\"{dll}\" --urls http://127.0.0.1:{Port} --Game:DbPath=\"{_dbPath}\"")
            {
                WorkingDirectory = ServerProject,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true,
            };
            _process = Process.Start(psi);
            _process.OutputDataReceived += (_, e) => { if (e.Data != null) lock (_log) _log.Add(e.Data); };
            _process.ErrorDataReceived += (_, e) => { if (e.Data != null) lock (_log) _log.Add(e.Data); };
            _process.BeginOutputReadLine();
            _process.BeginErrorReadLine();
            error = null;
            return true;
        }

        /// <summary>True once Kestrel accepts TCP connections.</summary>
        public bool IsListening()
        {
            try
            {
                using (var c = new TcpClient())
                {
                    var t = c.ConnectAsync(IPAddress.Loopback, Port);
                    return t.Wait(200) && c.Connected;
                }
            }
            catch (Exception)
            {
                return false;
            }
        }

        public void Dispose()
        {
            try { if (_process != null && !_process.HasExited) _process.Kill(); } catch (Exception) { /* already gone */ }
            _process?.Dispose();
            _process = null;
            foreach (var suffix in new[] { "", "-wal", "-shm" })
                try { if (_dbPath != null) File.Delete(_dbPath + suffix); } catch (IOException) { /* still locked right after kill */ }
        }

        private static bool RunDotnet(string args, int timeoutMs, out string output)
        {
            try
            {
                var psi = new ProcessStartInfo("dotnet", args)
                {
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                };
                using (var p = Process.Start(psi))
                {
                    var stdout = p.StandardOutput.ReadToEndAsync();
                    var stderr = p.StandardError.ReadToEndAsync();
                    if (!p.WaitForExit(timeoutMs)) { p.Kill(); output = "timeout"; return false; }
                    output = stdout.Result + stderr.Result;
                    return p.ExitCode == 0;
                }
            }
            catch (Exception ex)
            {
                output = ex.Message;
                return false;
            }
        }

        private static int FreePort()
        {
            var l = new TcpListener(IPAddress.Loopback, 0);
            l.Start();
            int port = ((IPEndPoint)l.LocalEndpoint).Port;
            l.Stop();
            return port;
        }
    }
}
