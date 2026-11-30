// most of the ffmpeg trickery are in /FFmpegArgumentMaker.cs
using System.IO;
using System.Diagnostics;
using CsCompressor;
using System.Windows;

public class FFmpegAPI
{
    public static String? ffmpegPath;
    public static String? ffprobePath;
    public static String[] availableVideoEncoders = {"libx264", "libx265", "libaom_av1", "libvpx", "libvpx_vp9","gif"};
    public static Process? currentRunningAsyncProcess;
    public static VideoProcessingWindow? currentVIdeoProcessingWindow;
    public static ProgressWindow? currentProgressWindow;
    public static async Task Start(string argument, bool noWindow, double dur)
    {
        CheckFFmpeg();
        FFmpegAPI.AbortFFmpeg();
        try
        {
            Process? p = new Process();
            p.StartInfo.FileName = ffmpegPath;
            p.StartInfo.Arguments = " " + argument;
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.RedirectStandardError = true;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.CreateNoWindow = !noWindow;
            p.Start();
            if (p==null) {return;}
            currentRunningAsyncProcess = (Process)p;
            if (currentProgressWindow != null)
            {
                try
                {

                    currentProgressWindow.Close();
                }
                catch (InvalidOperationException) {}
            }
            ProgressWindow progressWindow = new ProgressWindow() {};
            progressWindow.Show();
            currentProgressWindow = progressWindow;
            while (true)
            {
                string? line = await p.StandardOutput.ReadLineAsync();
                if (line == null) {break;}
                line = line.Trim();
                if (line.Split("=").Length > 1)
                {
                    if (line.Split("=")[0] == "out_time_us")
                    {
                        double progressDur = (double)QOL.StringToDouble(line.Split("=")[1])! / 1000000.0d;
                        double percent = (progressDur/dur) * 100.0d;
                        _ = progressWindow.SetPercentageAsync(percent);
                    }
                }
            }
            _ = progressWindow.SetPercentageAsync(100.0d);
            string err = await p.StandardError.ReadToEndAsync();
            await p.WaitForExitAsync();
            int exitCode = p.ExitCode;
            if (exitCode != 0)
            {
                MessageBoxAPI.Error($"the process did not exit correctly\nthis can either be the program aborted or some issue with the program\n{err}", false);
            }
            currentRunningAsyncProcess = null;
            return;
        } catch (Exception e)
        {
            MessageBoxAPI.Error(e.ToString());
            return;
        }
    }
    public static void AbortFFmpeg()
    {
        if (currentRunningAsyncProcess != null && !currentRunningAsyncProcess.HasExited)
        {
            try
            {
                currentRunningAsyncProcess.Kill();
            }
            catch (Exception e) {e.ToString();}
        }
    }
    public static void CheckFFmpeg()
    {
        if (ffmpegPath != null)
        {if (!File.Exists(ffmpegPath)) {MessageBoxAPI.Error("FFmpeg not found");}}
        else // ffmpegPath is null
        {MessageBoxAPI.Error("FFmpeg path is NULL");}
    }

    private static async Task<bool> TestEncoder(string encoder)
    {
        if (Enum.TryParse<FFmpegArg.supportedVideoEncoders>(encoder, out FFmpegArg.supportedVideoEncoders a))
        {
            FFmpegArg arg = new FFmpegArg() 
            {
                ffprobePath=ffprobePath, inputPath="testsrc=d=0.1", isTestFile=true, loggingMode="quiet",
                videoEncoder=a, outputFormat=FFmpegArg.supportedOutputFormats.MKV, outputPath=OperatingSystem.IsWindows() ? "NUL" : "/dev/null"
            };
            string? argString = arg.ToString();
            if (argString==null) {return false;}
            string[] p = await ProcessAPI.StartAsync(ffmpegPath!, argString);
            if (p[1] == "0")
            {
                availableVideoEncoders = [..availableVideoEncoders, encoder];
                return true;
            } else
            {
                return false;
            }
        } else
        {
            MessageBoxAPI.Error("Something went wrong!\nT.E+" + encoder);
        }
        return false;
    }
    async public static Task CheckAllEncoders(VideoProcessingWindow aa)
    {
        string[] result = await ProcessAPI.StartAsync(ffmpegPath!, "-version");
        if (result[1] != "0")
        {
            File.Delete(ffmpegPath!);
            MessageBoxAPI.Error("something went REALLY WRONG\nplease try relaunching the program");   
        }
        result = await ProcessAPI.StartAsync(ffprobePath!, "-version");
        if (result[1] != "0")
        {
            File.Delete(ffprobePath!);
            MessageBoxAPI.Error("something went REALLY WRONG\nplease try relaunching the program");   
        }
        await TestEncoder("h264_nvenc"); await TestEncoder("hevc_nvenc"); await TestEncoder("av1_nvenc");
        await TestEncoder("h264_amf"); await TestEncoder("hevc_amf"); await TestEncoder("av1_amf");
        await TestEncoder("h264_qsv"); await TestEncoder("hevc_qsv"); await TestEncoder("av1_qsv");
        await aa.UpdateVideoEncoders(availableVideoEncoders);
    }

    public static void Init()
    {
        Extract.GetPath("7za.exe");
        ffmpegPath = Extract.GetPath("ffmpeg.7z", "ffmpeg.exe");
        ffprobePath= Extract.GetPath("ffprobe.7z", "ffprobe.exe");
        CheckFFmpeg();

    }
    //
}
