using System;
using System.Collections.Generic;
using ScriptKiddieShield;

internal static class PolicyChecks
{
    private static void Check(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    public static int Main()
    {
        List<RegOp> ops = Policy.Build(@"C:\Program Files\ScriptKiddieShield\ScriptKiddieShield.exe");
        bool scope = false, types = false;
        foreach (RegOp op in ops)
        {
            if (op.Path != Policy.Safer) continue;
            if (op.Name == "PolicyScope") scope = (int)op.Value == 0;
            if (op.Name == "ExecutableTypes")
            {
                var list = new List<string>((string[])op.Value);
                types = list.Contains("CJS") && list.Contains("MJS") && list.Contains("PS1");
            }
        }
        Check(scope && types, "Machine-wide scope and script types must be present");
        foreach (string script in new[] {
            @"D:\Gorstak\example.cjs", @"C:\Program Files\Tools\example.mjs",
            @"C:\Windows\example.ps1"
        })
        {
            string command = "node.exe \"" + script + "\"";
            Check(Rules.Evaluate("node.exe", command, null) != null, "Missed " + script);
#if BUNDLED
            Check(Rules.Evaluate("node.exe", command, null, true) != null, "Missed elevated " + script);
#endif
        }
        Console.WriteLine("Policy checks passed");
        return 0;
    }
}
