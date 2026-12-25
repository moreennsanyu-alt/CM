using System;
using System.IO;
using System.Diagnostics;
using DevExpress.Persistent.Base;

namespace ClinicManager.Win;

public class Initialization {
    public static void KillServerProcess() {
        Process existProc = Process.GetProcessesByName("ClinicMgrSvr").FirstOrDefault();
        if (existProc != null) {
            existProc.Kill();
            existProc.WaitForExit();
        }
    }
    public static Process RunSecurityServer(IEnumerable<string> args) {
        KillServerProcess();
        string arguments = null;
        if(args.Any()) {
            arguments = string.Concat(string.Join(" ", args.Select(a => "\"" + a + "\"")));
        }
        
        var workingDirectory = Path.Combine(AppDomain.CurrentDomain.SetupInformation.ApplicationBase, @$"..\..\ClinicManager.Server\debug");
            
        string fileName = Path.Combine(workingDirectory, "ClinicMgrSvr.exe");
        if(!File.Exists(fileName)) {
            throw new FileNotFoundException("Could not start a server process. The ClinicMgrSvr.exe file is missing.\r\nPlease ensure that you have built the ClinicManager.Win project.");
        }
        Process proc = DevExpress.Data.Utils.SafeProcess.Start(fileName, arguments, (info) => {
            info.WindowStyle = ProcessWindowStyle.Minimized;
            info.WorkingDirectory = workingDirectory;
        });
        if(proc == null) {
            throw new InvalidOperationException("Could not start the ClinicManager.Win process.");
        }
        return proc;
    }
}
