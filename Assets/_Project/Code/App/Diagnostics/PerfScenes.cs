#if MUSEUM_PERF && !UNITY_EDITOR
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

public sealed partial class MuseumGame
{
    void Awake()
    {
        var args = Environment.GetCommandLineArgs();
        int flag = Array.IndexOf(args, "-museumPerf");
        if (flag < 0) return;
        if (flag + 1 >= args.Length || Array.IndexOf(args, "-oceanPlay") < 0 || Debug.isDebugBuild)
        {
            Debug.LogError("Expected release player -oceanPlay -museumPerf <commit>");
            Application.Quit(1);
            return;
        }
        StartCoroutine(RunPerf(args[flag + 1]));
    }

    IEnumerator RunPerf(string commit)
    {
        var run = MeasureScenes(commit);
        while (true)
        {
            try { if (!run.MoveNext()) break; }
            catch (Exception error)
            {
                Debug.LogException(error);
                Application.Quit(1);
                yield break;
            }
            yield return run.Current;
        }
        Debug.Log("MUSEUM_PERF_OK");
        Application.Quit(0);
    }

    IEnumerator MeasureScenes(string commit)
    {
        // OceanWalk already runs the tutorial with the fixed smoke-test seed.
        double deadline = Time.realtimeSinceStartupAsDouble + 60;
        while (lesson != Lesson.Museum)
        {
            if (Time.realtimeSinceStartupAsDouble > deadline)
                throw new TimeoutException("Museum did not open");
            yield return null;
        }
        testing = true;
        Lock(false);
        if (CurrentRoom != OceanId || placed[OceanId] != 0 || sizes[OceanId] != 26)
            throw new InvalidOperationException("Expected the untouched 26-piece gallery");
        int medium = Array.IndexOf(QualitySettings.names, "Medium");
        if (medium < 0) throw new InvalidOperationException("Medium quality preset missing");
        QualitySettings.SetQualityLevel(medium, true);
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = -1;
        yield return null;

        var pieces = new List<RelicPiece>(26);
        foreach (var c in room.Exhibits)
            if (c.RoomId == OceanId) pieces.AddRange(c.Parts);
        string folder = Path.GetFullPath(Path.Combine(Application.dataPath, "..", "..", "Performance"));
        Directory.CreateDirectory(folder);
        if (File.Exists(Path.Combine(folder, "summary.csv")))
            throw new IOException("Use an empty measurement directory");

        using var recorder = new PerfRecorder(folder, commit);
        foreach (string scene in new[] { "B01", "B02", "B03" })
        {
            // Pass between the central stairs and south planter in B01. B03 uses the aligned west doors.
            bool assembly = scene == "B02", west = scene == "B03";
            int duration = assembly ? 180 : west ? 90 : 60;
            float x = west ? MuseumPlan.Center(2).x : 3.2f;
            float north = (west ? MuseumPlan.First : MuseumPlan.Entry) - 1.85f;
            float south = MuseumPlan.End + 2;
            if (assembly) TakeControl(MuseumPlan.Center(OceanId) + new Vector3(10.85f, .017f, 0), -90, 4);
            else TakeControl(new Vector3(x, .017f, north), 180, 4);

            Debug.Log($"MUSEUM_PERF_BEGIN {scene} {duration}s");
            double ready = Time.realtimeSinceStartupAsDouble + PerfRecorder.PerfWarmup;
            while (Time.realtimeSinceStartupAsDouble < ready)
            {
                Recover();
                Aim();
                yield return null;
            }

            int action = 0, rooms = 0;
            recorder.Begin();
            double start = Time.realtimeSinceStartupAsDouble, now = start;
            while (now - start < duration)
            {
                float fraction = (float)((now - start) / duration);
                moving = !assembly;
                Recover();
                if (assembly)
                {
                    // Leave time at the end of each slot for the real snap and reward animation.
                    if (action < pieces.Count * 4 && fraction * pieces.Count >= action / 4 + (action % 4) * .21f)
                    {
                        PerfAssemble(pieces[action / 4], action % 4);
                        action++;
                    }
                }
                else
                {
                    float z = Mathf.Lerp(north, south, fraction);
                    var p = controller.transform.position;
                    controller.Move(new Vector3(x - p.x, -1.8f * Time.deltaTime, z - p.z));
                    if (west && rooms < MuseumPlan.Rows && CurrentRoom == MuseumPlan.Id(-1, rooms, 0)) rooms++;
                }
                Aim();
                yield return null;

                double previous = now;
                now = Time.realtimeSinceStartupAsDouble;
                recorder.Capture(now - previous);
            }

            int done = assembly ? placed[OceanId] : west ? rooms : 1;
            if (assembly && (done != 26 || carried || CurrentRoom != OceanId))
                throw new InvalidOperationException("B02 incomplete");
            if (!assembly && (Mathf.Abs(controller.transform.position.z - south) > .5f ||
                              (west ? rooms != 8 : CurrentRoom != 0)))
                throw new InvalidOperationException($"{scene} incomplete at {controller.transform.position}, rooms={rooms}");
            recorder.Save(scene, now - start, done);
        }
    }

    void PerfAssemble(RelicPiece piece, int phase)
    {
        // Reuse the same ray, pickup, socket and payment checks as the walkthrough.
        switch (phase)
        {
            case 0: if (FindOnFloor(piece)) return; break;
            case 1:
                Interact();
                if (carried == piece) return;
                break;
            case 2: if (StudyExhibit(piece.Case, piece)) return; break;
            case 3:
                Interact();
                if (piece.Fitted && !carried) return;
                break;
        }
        throw new InvalidOperationException($"B02 {piece.name} part={piece.Order} phase={phase}");
    }
}
#endif
