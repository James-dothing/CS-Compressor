using System.IO;
using System.Diagnostics;

public class ProcessAPI()
{
    public static Process? currentRunningAsyncProcess;
    public static string[] Start(string fileName, string argument, bool noWindow=true)
    {
        try
        {
            Process? p = new Process();
            p.StartInfo.FileName = fileName;
            p.StartInfo.Arguments = " " + argument; // " " + because incase idk lol
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.RedirectStandardError = true;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.CreateNoWindow = noWindow;
            p.Start();
            if (p==null) {return new string[] {"", "1", "process is null"};} // {output, exit status, error message}
            string err = p.StandardError.ReadToEnd();
            string output = p.StandardOutput.ReadToEnd();
            p.WaitForExit();
            int exitCode = p.ExitCode;
            return new string[] {output, exitCode.ToString(), err};
        } catch (Exception e)
        {
            return new string[] {"", "1", "An error has occur:\n" + e.ToString()};
        }
    }

    public static async Task<string[]> StartAsync(string fileName, string argument, bool noWindow=true)
    {
        try
        {
            Process? p = new Process();
            p.StartInfo.FileName = fileName;
            p.StartInfo.Arguments = " " + argument; // " " + because incase idk lol
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.RedirectStandardError = true;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.CreateNoWindow = noWindow;
            currentRunningAsyncProcess = p;
            p.Start();
            if (p==null) {return new string[] {"", "1", "process is null"};} // {output, exit status, error message}
            string err = await p.StandardError.ReadToEndAsync();
            string output = await p.StandardOutput.ReadToEndAsync();
            await p.WaitForExitAsync();
            int exitCode = p.ExitCode;
            currentRunningAsyncProcess = null;
            return new string[] {output, exitCode.ToString(), err};
        } catch (Exception e)
        {
            return new string[] {"", "1", "An error has occur:\n" + e.ToString()};
        }
    }
    public static void AbortCurrentAsyncProcess()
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
}