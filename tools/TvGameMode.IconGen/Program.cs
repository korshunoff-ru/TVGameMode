using TvGameMode.IconGen;

internal static class Program
{
    private static readonly int[] Sizes = [16, 24, 32, 48, 64, 128, 256];

    [STAThread]
    private static int Main(string[] arguments)
    {
        if (arguments is not [var outputPath])
        {
            Console.Error.WriteLine("usage: IconGen <output.ico>");
            return 1;
        }

        var frames = Sizes.Select(size => (size, AppIconRenderer.RenderPng(size))).ToList();
        IcoWriter.Write(outputPath, frames);
        Console.WriteLine($"{outputPath}: {frames.Count} sizes");
        return 0;
    }
}
