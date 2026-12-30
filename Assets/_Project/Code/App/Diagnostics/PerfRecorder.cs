#if MUSEUM_PERF && !UNITY_EDITOR
using System;
using System.Globalization;
using System.IO;
using Unity.Profiling;
using UnityEngine;

// Only the disposable benchmark build defines MUSEUM_PERF.
internal sealed class PerfRecorder : IDisposable
{
    struct Sample
    {
        public double ms;
        public long memory, draws, triangles;
    }

    // Reuse one buffer across the three scenes. No sorting or file I/O during sampling.
    readonly Sample[] samples = new Sample[180 * 1024];
    readonly ProfilerRecorder memory = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory");
    // Unity 6000.6 exposes the individual draw paths in the release player.
    // The profiler's total is calculated, and may have no recorder handle.
    static readonly string[] DrawNames = {
        "Standard Draw Calls Count", "Standard Indirect Draw Calls Count",
        "Standard Instanced Draw Calls Count", "SRP Batcher Draw Calls Count",
        "BRG Draw Calls Count", "BRG Indirect Draw Calls Count",
        "Null Geometry Draw Calls Count", "Null Geometry Indirect Draw Calls Count"
    };
    readonly ProfilerRecorder[] draws = Array.ConvertAll(DrawNames,
        name => ProfilerRecorder.StartNew(ProfilerCategory.Render, name));
    readonly long[] drawTotals = new long[DrawNames.Length];
    readonly ProfilerRecorder triangles = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count");
    readonly int width = Screen.width, height = Screen.height;
    readonly string quality = QualitySettings.names[QualitySettings.GetQualityLevel()];
    readonly string folder, commit;
    int count, background;

    public PerfRecorder(string folder, string commit)
    {
        this.folder = folder;
        this.commit = commit;
    }

    public void Dispose()
    {
        memory.Dispose();
        for (int i = 0; i < draws.Length; i++) draws[i].Dispose();
        triangles.Dispose();
    }

    public void Begin()
    {
        count = background = 0;
        if (!memory.Valid) throw new InvalidOperationException("Missing Total Used Memory");
        if (!triangles.Valid) throw new InvalidOperationException("Missing Triangles Count");
        for (int i = 0; i < draws.Length; i++)
        {
            if (!draws[i].Valid) throw new InvalidOperationException("Missing " + DrawNames[i]);
            drawTotals[i] = 0;
        }
    }

    public void Capture(double elapsed)
    {
        if (Screen.width != width || Screen.height != height || QualitySettings.vSyncCount != 0)
            throw new InvalidOperationException("Display settings changed during benchmark");
        if (count == samples.Length) throw new InvalidOperationException("Frame buffer full");
        if (!Application.isFocused) background++;
        var s = new Sample {
            ms = elapsed * 1000, memory = memory.LastValue,
            triangles = triangles.LastValue
        };
        for (int i = 0; i < draws.Length; i++)
        {
            long value = draws[i].LastValue;
            if (value < 0) throw new InvalidOperationException("Invalid " + DrawNames[i]);
            s.draws += value;
            drawTotals[i] += value;
        }
        if (!(s.ms > 0) || s.memory <= 0 || s.triangles < 0)
            throw new InvalidOperationException($"Invalid frame {count}: {s.ms}ms {s.memory}B {s.draws} draws {s.triangles} triangles");
        samples[count++] = s;
    }

    static string Csv(string s) => "\"" + s.Replace("\"", "\"\"") + "\"";

    public void Save(string scene, double seconds, int completed)
    {
        if (count == 0) throw new InvalidOperationException("No frames");
        var times = new double[count];
        int rendered = 0;
        long peakBytes = 0, maxDraws = 0, maxTriangles = 0, sumDraws = 0, sumTriangles = 0;
        using (var raw = new StreamWriter(Path.Combine(folder, scene + ".csv")))
        {
            raw.WriteLine("frame_ms,used_bytes,draw_calls,triangles");
            for (int i = 0; i < count; i++)
            {
                var s = samples[i];
                times[i] = s.ms;
                peakBytes = Math.Max(peakBytes, s.memory);
                // A player-loop tick can have no render samples. Keep it in raw data,
                // memory and timing, and publish the denominator for graphics separately.
                if (s.draws > 0 && s.triangles > 0)
                {
                    rendered++;
                    maxDraws = Math.Max(maxDraws, s.draws);
                    maxTriangles = Math.Max(maxTriangles, s.triangles);
                    sumDraws += s.draws;
                    sumTriangles += s.triangles;
                }
                raw.WriteLine(FormattableString.Invariant($"{s.ms:F6},{s.memory},{s.draws},{s.triangles}"));
            }
        }

        if (rendered == 0) throw new InvalidOperationException("No render samples in " + scene);
        Array.Sort(times);
        double P(int pct) => times[(count * pct + 99) / 100 - 1];
        string F(double value) => value.ToString("F3", CultureInfo.InvariantCulture);
        string path = Path.Combine(folder, "summary.csv");
        bool first = !File.Exists(path);
        using var output = new StreamWriter(path, true);
        if (first)
            output.WriteLine("commit,unity,os,cpu,ram_mb,gpu,vram_mb,api,width,height,quality,vsync,seed,warmup_s,scene,elapsed_s,frames,background_frames,render_frames,p50_ms,p95_ms,p99_ms,peak_used_mib,mean_draw_calls,max_draw_calls,mean_triangles,max_triangles,completed");
        output.WriteLine(string.Join(",", commit, Application.unityVersion, Csv(SystemInfo.operatingSystem),
            Csv(SystemInfo.processorType), SystemInfo.systemMemorySize, Csv(SystemInfo.graphicsDeviceName),
            SystemInfo.graphicsMemorySize, SystemInfo.graphicsDeviceType, width, height, Csv(quality),
            QualitySettings.vSyncCount, 20261218, PerfWarmup, scene, F(seconds), count, background, rendered,
            F(P(50)), F(P(95)), F(P(99)), F(peakBytes / 1048576.0), F((double)sumDraws / rendered),
            maxDraws, F((double)sumTriangles / rendered), maxTriangles, completed));
        for (int i = 0; i < draws.Length; i++)
            Debug.Log($"MUSEUM_DRAW_TOTAL {scene} {DrawNames[i]}={drawTotals[i]}");
        Debug.Log($"MUSEUM_PERF_SCENE {scene} frames={count} rendered={rendered} background={background} p95={F(P(95))}ms");
    }

    public const int PerfWarmup = 5;
}
#endif
