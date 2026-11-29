using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using System.Runtime.InteropServices;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.Profiling;
using UnityEngine.SceneManagement;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
using Debug = UnityEngine.Debug;

namespace OMalley.Monitoring
{
    // Local-only, best-effort diagnostics. No changes to scenes or gameplay.
    public sealed class RuntimeMonitor : MonoBehaviour
    {
        const int MaxEvents = 5000;
        const int MaxSamples = 17280; // 24 hours at the normal sampling rate
        const int MaxText = 4096;
        const float SampleSeconds = 5f;
        static RuntimeMonitor instance;
        string id, directory, sceneName, version;
        StreamWriter events, samples;
        readonly Dictionary<string, DiagnosticGroup> groups = new Dictionary<string, DiagnosticGroup>();
        int droppedGroups;
        [Serializable] class DiagnosticGroup {
            public string event_type, severity, message, scene, stack_trace, first_utc, last_utc;
            public long count;
        }
        [Serializable] class DiagnosticSummary { public DiagnosticGroup[] groups; public int discarded_occurrences; }
        int eventCount, droppedEvents, sampleCount;
        bool closed, overlay, ioFailed;
        double started, lastSample, sampleFramesSeconds, sample60, sample30, lastTick;
        double activeSeconds, unfocusedSeconds, pausedSeconds, loadingSeconds;
        bool focused, loading;
        float maximumFps;
        static double Now() { return (double)Stopwatch.GetTimestamp() / Stopwatch.Frequency; }
        void AdvanceClock(double now) {
            double elapsed = Math.Max(0, now - lastTick);
            if (!focused) unfocusedSeconds += elapsed;
            else if (Time.timeScale == 0f) pausedSeconds += elapsed;
            else if (loading) loadingSeconds += elapsed;
            else activeSeconds += elapsed;
            lastTick = now;
        }
        double totalFrameSeconds, total60, total30;
        long frames, sampleFrames, framesBelow60, sampleFramesBelow60;
        float minimumFps = float.PositiveInfinity, currentFps;
        Process process;
        TimeSpan previousCpu;
        double previousCpuAt;
        ProfilerRecorder systemMemory;
        readonly Dictionary<string, SceneStats> scenes = new Dictionary<string, SceneStats>();

        [Serializable] class SceneStats
        {
            public string scene;
            public long frames, frames_below_60;
            public double observed_seconds, seconds_at_60_or_more, seconds_at_30_or_more;
            public float minimum_fps;
            public int load_notifications;
            public string load_duration_seconds = "unavailable: load-start event not instrumented";
        }
        [Serializable] class EventRecord
        {
            public string timestamp_utc, session_id, game_version, scene, event_type, severity, message, component, stack_trace;
        }
        [Serializable] class SampleRecord
        {
            public string timestamp_utc, session_id, scene;
            public float instantaneous_fps;
            public double fps_average, minimum_fps, seconds_observed, percent_time_60, percent_time_30, percent_frames_below_60;
            public string system_cpu_percent;
            public string process_working_set_bytes, unity_used_bytes, unity_reserved_bytes, graphics_driver_allocated_bytes;
            public string system_used_memory_bytes, process_cpu_percent_normalized;
            public string dedicated_vram_bytes = "unavailable", gpu_utilization_percent = "unavailable";
        }
        [Serializable] class SessionRecord
        {
            public string session_id, game_version, start_utc, end_utc, status, platform;
            public string unity_version, graphics_api, gpu_name, gpu_memory_capacity_mb, cpu_model;
            public int cpu_logical_cores, system_memory_capacity_mb, dropped_events, process_id;
            public double duration_seconds, observed_frame_seconds, average_fps, minimum_fps, maximum_fps, percent_time_60, percent_time_30, percent_frames_below_60;
            public double active_seconds, unfocused_seconds, paused_seconds, loading_seconds;
            public string fps_scope = "focused, not paused, outside instrumented scene loads";
            public string closure_classification = "clean quit callback observed; crash-free not inferred";
            public string crash_free_percent = "unavailable: unclean exits are not confirmed crashes";
            public SceneStats[] scenes;
        }
        string startUtc;
        string lastProcessRam = "unavailable", lastProcessCpu = "unavailable", lastSystemCpu = "unavailable";

        static class WindowsCpu
        {
#if UNITY_STANDALONE_WIN || UNITY_EDITOR_WIN
            [StructLayout(LayoutKind.Sequential)]
            struct FileTime { public uint low, high; public ulong Value { get { return ((ulong)high << 32) | low; } } }
            [DllImport("kernel32.dll", SetLastError = true)]
            static extern bool GetSystemTimes(out FileTime idle, out FileTime kernel, out FileTime user);
            [StructLayout(LayoutKind.Sequential)]
            struct ProcessMemoryCounters
            {
                public uint size, pageFaultCount;
                public UIntPtr peakWorkingSetSize, workingSetSize, quotaPeakPagedPoolUsage, quotaPagedPoolUsage;
                public UIntPtr quotaPeakNonPagedPoolUsage, quotaNonPagedPoolUsage, pagefileUsage, peakPagefileUsage;
            }
            [DllImport("kernel32.dll")]
            static extern IntPtr GetCurrentProcess();
            [DllImport("psapi.dll", SetLastError = true)]
            static extern bool GetProcessMemoryInfo(IntPtr process, out ProcessMemoryCounters counters, uint size);
            public static string ProcessRam()
            {
                try
                {
                    ProcessMemoryCounters counters;
                    uint size = (uint)Marshal.SizeOf(typeof(ProcessMemoryCounters));
                    if (!GetProcessMemoryInfo(GetCurrentProcess(), out counters, size)) return "unavailable";
                    ulong bytes = counters.workingSetSize.ToUInt64();
                    return bytes > 0 ? bytes.ToString(CultureInfo.InvariantCulture) : "unavailable_or_zero";
                }
                catch (Exception) { return "unavailable"; }
            }
            static ulong oldIdle, oldTotal;
            public static string Read()
            {
                try
                {
                    FileTime idle, kernel, user;
                    if (!GetSystemTimes(out idle, out kernel, out user)) return "unavailable";
                    ulong total = kernel.Value + user.Value;
                    ulong previousTotal = oldTotal, previousIdle = oldIdle;
                    oldTotal = total; oldIdle = idle.Value;
                    if (previousTotal == 0 || total <= previousTotal || idle.Value < previousIdle) return "unavailable";
                    ulong delta = total - previousTotal, idleDelta = idle.Value - previousIdle;
                    if (idleDelta > delta) return "unavailable";
                    return N(100.0 * (delta - idleDelta) / delta);
                }
                catch (Exception) { return "unavailable"; }
            }
#else
            public static string Read() { return "unavailable"; }
            public static string ProcessRam() { return "unavailable"; }
#endif
        }

        readonly Dictionary<string, Queue<double>> loads = new Dictionary<string, Queue<double>>();
        static string LoadKey(string value) { return Path.GetFileNameWithoutExtension(value ?? ""); }
        static void BeginLoad(string scene)
        {
            try
            {
                if (instance == null) return;
                string key = LoadKey(scene);
                Queue<double> queue;
                if (!instance.loads.TryGetValue(key, out queue))
                    instance.loads[key] = queue = new Queue<double>();
                double now = Now();
                instance.AdvanceClock(now);
                instance.loading = true;
                queue.Enqueue(now);
                instance.Log("scene_load_started", "info", key, "SceneManager", "");
            }
            catch (Exception) { }
        }
        public static void Record(string kind, string message, string component)
        {
            try { if (instance != null) instance.Log(kind, "info", message, component, ""); }
            catch (Exception) { }
        }
        public static void LoadScene(string scene, LoadSceneMode mode = LoadSceneMode.Single)
        {
            BeginLoad(scene);
            SceneManager.LoadScene(scene, mode);
        }
        public static void LoadScene(int index, LoadSceneMode mode = LoadSceneMode.Single)
        {
            BeginLoad(SceneUtility.GetScenePathByBuildIndex(index));
            SceneManager.LoadScene(index, mode);
        }
        public static AsyncOperation LoadSceneAsync(string scene, LoadSceneMode mode = LoadSceneMode.Single)
        {
            BeginLoad(scene);
            return SceneManager.LoadSceneAsync(scene, mode);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Initialize()
        {
            if (instance != null) return;
            var obj = new GameObject("OMalley Runtime Monitor");
            DontDestroyOnLoad(obj);
            instance = obj.AddComponent<RuntimeMonitor>();
        }

        void Awake()
        {
            if (instance != null && instance != this) { Destroy(gameObject); return; }
            instance = this;
            id = Guid.NewGuid().ToString("N");
            version = Application.version;
            sceneName = SceneManager.GetActiveScene().name;
            started = lastSample = lastTick = Now();
            focused = Application.isFocused;
            Application.SetStackTraceLogType(LogType.Warning, StackTraceLogType.ScriptOnly);
            Application.SetStackTraceLogType(LogType.Error, StackTraceLogType.ScriptOnly);
            Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.ScriptOnly);
            startUtc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            overlay = Array.IndexOf(Environment.GetCommandLineArgs(), "-omalley-monitor-overlay") >= 0;
            try
            {
                directory = Path.Combine(Application.persistentDataPath, "Monitoring", Application.isEditor ? "Editor" : "Player");
                Directory.CreateDirectory(directory);
                // Stop creating sessions rather than deleting user data.
                if (Directory.GetFiles(directory, "*.session.json").Length >= 200) { ioFailed = true; return; }
                events = new StreamWriter(Path.Combine(directory, id + ".events.jsonl"), false, Encoding.UTF8);
                samples = new StreamWriter(Path.Combine(directory, id + ".samples.jsonl"), false, Encoding.UTF8);
                process = Process.GetCurrentProcess();
                previousCpu = process.TotalProcessorTime;
                previousCpuAt = started;
                systemMemory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "System Used Memory");
                WriteSession("started");
                Log("session_start", "info", "Session started", "RuntimeMonitor", "");
                Flush();
            }
            catch (Exception) { ioFailed = true; }
            Application.logMessageReceived += UnityLog;
            SceneManager.sceneLoaded += SceneLoaded;
            SceneManager.activeSceneChanged += ActiveSceneChanged;
        }

        void Update()
        {
#if ENABLE_INPUT_SYSTEM
            if (Keyboard.current != null && Keyboard.current.f10Key.wasPressedThisFrame) overlay = !overlay;
#endif
            double now = Now();
            double dt = now - lastTick;
            bool eligible = focused && Time.timeScale != 0f && !loading;
            AdvanceClock(now);
            if (eligible && dt > 0 && !double.IsNaN(dt) && !double.IsInfinity(dt))
            {
                currentFps = (float)(1.0 / dt);
                minimumFps = Math.Min(minimumFps, currentFps);
                maximumFps = Math.Max(maximumFps, currentFps);
                if (dt >= 1.0) Log("slow_frame", "warning", "duration_seconds=" + N(dt), "RuntimeMonitor", "");
                frames++; sampleFrames++; totalFrameSeconds += dt; sampleFramesSeconds += dt;
                if (dt > 1.0 / 60.0) { framesBelow60++; sampleFramesBelow60++; }
                if (dt <= 1.0 / 60.0) { total60 += dt; sample60 += dt; }
                if (dt <= 1.0 / 30.0) { total30 += dt; sample30 += dt; }
                var stat = GetScene(sceneName);
                stat.frames++; stat.observed_seconds += dt;
                if (dt > 1.0 / 60.0) stat.frames_below_60++;
                stat.minimum_fps = stat.frames == 1 ? currentFps : Math.Min(stat.minimum_fps, currentFps);
                if (dt <= 1.0 / 60.0) stat.seconds_at_60_or_more += dt;
                if (dt <= 1.0 / 30.0) stat.seconds_at_30_or_more += dt;
            }
            if (now - lastSample >= SampleSeconds)
            {
                WriteSample(now);
                lastSample = now;
                sampleFrames = sampleFramesBelow60 = 0; sampleFramesSeconds = sample60 = sample30 = 0;
                WriteSession("running");
                WriteDiagnostics();
                Flush();
            }
        }

        SceneStats GetScene(string name)
        {
            name = string.IsNullOrEmpty(name) ? "unknown" : name;
            SceneStats value;
            if (!scenes.TryGetValue(name, out value)) { value = new SceneStats { scene = name }; scenes.Add(name, value); }
            return value;
        }
        void SceneLoaded(Scene scene, LoadSceneMode mode)
        {
            var stat = GetScene(scene.name);
            stat.load_notifications++;
            Queue<double> queue;
            string duration = "unavailable: no instrumented start";
            if (loads.TryGetValue(LoadKey(scene.name), out queue) && queue.Count > 0)
            {
                double now = Now();
                duration = N(now - queue.Dequeue());
                AdvanceClock(now);
                loading = false;
            }
            stat.load_duration_seconds = duration;
            Log("scene_loaded", "info", scene.name + " (" + mode + "); duration_seconds=" + duration, "SceneManager", "");
        }
        void OnApplicationFocus(bool focus) {
            if (lastTick <= 0) return;
            double now = Now();
            AdvanceClock(now);
            focused = focus;
            Log("focus_changed", "info", focus ? "focused" : "unfocused", "RuntimeMonitor", "");
        }
        void ActiveSceneChanged(Scene before, Scene after)
        {
            sceneName = after.name;
            Log("active_scene_changed", "info", before.name + " -> " + after.name, "SceneManager", "");
        }
        void UnityLog(string message, string stack, LogType type)
        {
            string severity = type == LogType.Warning ? "warning" :
                (type == LogType.Error || type == LogType.Exception || type == LogType.Assert ? "error" : "info");
            if (ioFailed) return;
            string kind = "unity_log_" + type.ToString().ToLowerInvariant();
            string key = kind + "|" + sceneName + "|" + message;
            DiagnosticGroup group;
            string utc = DateTime.UtcNow.ToString("o", CultureInfo.InvariantCulture);
            if (!groups.TryGetValue(key, out group)) {
                if (groups.Count >= 512) { droppedGroups++; return; }
                group = new DiagnosticGroup { event_type = kind, severity = severity, message = Limit(message),
                    scene = sceneName, stack_trace = Limit(stack), first_utc = utc };
                groups.Add(key, group);
            }
            if (string.IsNullOrEmpty(group.stack_trace) && !string.IsNullOrEmpty(stack))
                group.stack_trace = Limit(stack);
            group.count++;
            group.last_utc = utc;
        }
        void WriteDiagnostics() {
            if (string.IsNullOrEmpty(directory) || ioFailed) return;
            try { File.WriteAllText(Path.Combine(directory, id + ".diagnostics.json"), JsonUtility.ToJson(
                new DiagnosticSummary { groups = new List<DiagnosticGroup>(groups.Values).ToArray(),
                    discarded_occurrences = droppedGroups }, true)); }
            catch (Exception) { ioFailed = true; }
        }
        void Log(string kind, string severity, string message, string component, string stack)
        {
            if (events == null || ioFailed) return;
            if (eventCount >= MaxEvents && kind != "session_end") { droppedEvents++; return; }
            var record = new EventRecord { timestamp_utc = DateTime.UtcNow.ToString("o"), session_id = id,
                game_version = version, scene = sceneName, event_type = kind, severity = severity,
                message = Limit(message), component = component, stack_trace = Limit(stack) };
            try { events.WriteLine(JsonUtility.ToJson(record)); eventCount++; }
            catch (Exception) { ioFailed = true; }
        }
        static string Limit(string value)
        {
            if (string.IsNullOrEmpty(value)) return "";
            string home = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
            if (!string.IsNullOrEmpty(home)) value = value.Replace(home, "<user-home>");
            return value.Length <= MaxText ? value : value.Substring(0, MaxText) + " [truncated]";
        }
        static string N(double value) { return value.ToString("F2", CultureInfo.InvariantCulture); }
        static double Percent(double numerator, double denominator) { return denominator > 0 ? 100 * numerator / denominator : -1; }
        void WriteSample(double now)
        {
            if (samples == null || ioFailed || sampleFramesSeconds <= 0 || sampleCount >= MaxSamples) return;
            string cpu = "unavailable", ram = "unavailable";
            try
            {
                process.Refresh();
                long workingSet = process.WorkingSet64;
                ram = workingSet > 0 ? workingSet.ToString(CultureInfo.InvariantCulture) : WindowsCpu.ProcessRam();
                double elapsed = now - previousCpuAt;
                TimeSpan cpuNow = process.TotalProcessorTime;
                if (elapsed > 0) cpu = N((cpuNow - previousCpu).TotalSeconds / elapsed * 100 / Math.Max(1, SystemInfo.processorCount));
                previousCpu = cpuNow; previousCpuAt = now;
            }
            catch (Exception) { }
            lastProcessRam = ram; lastProcessCpu = cpu; lastSystemCpu = WindowsCpu.Read();
            var s = new SampleRecord { timestamp_utc = DateTime.UtcNow.ToString("o"), session_id = id, scene = sceneName,
                instantaneous_fps = currentFps, fps_average = sampleFrames / sampleFramesSeconds, minimum_fps = minimumFps,
                seconds_observed = sampleFramesSeconds, percent_time_60 = Percent(sample60, sampleFramesSeconds),
                percent_time_30 = Percent(sample30, sampleFramesSeconds), percent_frames_below_60 = Percent(sampleFramesBelow60, sampleFrames),
                system_cpu_percent = lastSystemCpu, process_working_set_bytes = ram,
                unity_used_bytes = Profiler.GetTotalAllocatedMemoryLong().ToString(CultureInfo.InvariantCulture),
                unity_reserved_bytes = Profiler.GetTotalReservedMemoryLong().ToString(CultureInfo.InvariantCulture),
                graphics_driver_allocated_bytes = Profiler.GetAllocatedMemoryForGraphicsDriver() > 0 ? Profiler.GetAllocatedMemoryForGraphicsDriver().ToString(CultureInfo.InvariantCulture) : "unavailable_or_zero",
                system_used_memory_bytes = systemMemory.Valid && systemMemory.LastValue > 0 ? systemMemory.LastValue.ToString(CultureInfo.InvariantCulture) : "unavailable_or_zero",
                process_cpu_percent_normalized = cpu };
            try { samples.WriteLine(JsonUtility.ToJson(s)); sampleCount++; } catch (Exception) { ioFailed = true; }
        }
        void WriteSession(string state)
        {
            if (string.IsNullOrEmpty(directory) || ioFailed) return;
            var record = new SessionRecord { session_id = id, game_version = version, start_utc = startUtc,
                end_utc = closed ? DateTime.UtcNow.ToString("o") : "", status = state, platform = Application.platform.ToString(),
                unity_version = Application.unityVersion, graphics_api = SystemInfo.graphicsDeviceType.ToString(),
                gpu_name = SystemInfo.graphicsDeviceName, gpu_memory_capacity_mb = SystemInfo.graphicsMemorySize.ToString(CultureInfo.InvariantCulture),
                cpu_model = SystemInfo.processorType, cpu_logical_cores = SystemInfo.processorCount, system_memory_capacity_mb = SystemInfo.systemMemorySize,
                process_id = process != null ? process.Id : -1,
                duration_seconds = Now() - started, observed_frame_seconds = totalFrameSeconds,
                active_seconds = activeSeconds, unfocused_seconds = unfocusedSeconds, paused_seconds = pausedSeconds, loading_seconds = loadingSeconds,
                average_fps = totalFrameSeconds > 0 ? frames / totalFrameSeconds : -1,
                minimum_fps = frames > 0 ? minimumFps : -1, maximum_fps = frames > 0 ? maximumFps : -1, percent_time_60 = Percent(total60, totalFrameSeconds),
                percent_time_30 = Percent(total30, totalFrameSeconds), percent_frames_below_60 = Percent(framesBelow60, frames), scenes = new List<SceneStats>(scenes.Values).ToArray(), dropped_events = droppedEvents };
            try { File.WriteAllText(Path.Combine(directory, id + ".session.json"), JsonUtility.ToJson(record, true)); }
            catch (Exception) { ioFailed = true; }
        }
        void Flush()
        {
            try { if (events != null) events.Flush(); if (samples != null) samples.Flush(); }
            catch (Exception) { ioFailed = true; }
        }
        void OnApplicationQuit()
        {
            if (closed) return;
            closed = true;
            Log("session_end", "info", "Unity quit callback observed", "RuntimeMonitor", "");
            double now = Now();
            AdvanceClock(now);
            WriteSample(now); WriteSession("closed_cleanly"); WriteDiagnostics(); Flush();
        }
        void OnDestroy()
        {
            Application.logMessageReceived -= UnityLog;
            SceneManager.sceneLoaded -= SceneLoaded;
            SceneManager.activeSceneChanged -= ActiveSceneChanged;
            if (systemMemory.Valid) systemMemory.Dispose();
            if (events != null) events.Dispose();
            if (samples != null) samples.Dispose();
            if (process != null) process.Dispose();
            if (instance == this) instance = null;
        }
        void OnGUI()
        {
            if (!overlay) return;
            GUI.Box(new Rect(12, 12, 520, 200), "Local monitoring (F10 to close)");
            GUI.Label(new Rect(22, 37, 410, 24), "FPS: " + N(currentFps) + " | avg: " + (totalFrameSeconds > 0 ? N(frames / totalFrameSeconds) : "unavailable"));
            GUI.Label(new Rect(22, 61, 410, 24), "Time >= 60 FPS: " + (totalFrameSeconds > 0 ? N(Percent(total60, totalFrameSeconds)) + "%" : "unavailable"));
            GUI.Label(new Rect(22, 85, 500, 24), "Frames below 60: " + (frames > 0 ? N(Percent(framesBelow60, frames)) + "%" : "unavailable"));
            GUI.Label(new Rect(22, 109, 500, 24), "CPU system: " + lastSystemCpu + "% | process: " + lastProcessCpu + "%");
            GUI.Label(new Rect(22, 133, 500, 24), "Process RAM bytes: " + lastProcessRam);
            GUI.Label(new Rect(22, 157, 500, 24), "GPU utilization and dedicated VRAM: unavailable");
        }
    }
}
