using System;
using System.IO;
using System.IO.Pipes;

class Program
{
    static void Main()
    {
        var pipe = new NamedPipeClientStream(".", "mypipe", PipeDirection.Out);
        pipe.Connect();
        var writer = new StreamWriter(pipe);
        writer.WriteLine("CreateEvent(\"Test\", \"2026-12-31\", \"Done\")");
        writer.Flush();
        writer.Close();
        pipe.Close();
    }
}