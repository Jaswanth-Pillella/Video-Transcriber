using Spectre.Console;

namespace Video_Transcriber
{
    internal class Program
    {
        private static async Task Main(string[] args)
        {
            AnsiConsole.Write(new Rule("[underline green]Video Transcriber![/]").Centered());
            var videoLink = AnsiConsole.Prompt(new TextPrompt<string>("Enter the path to your local video or a public url from youtube or google drive: "));
            //currently works for smaller videos only
            AudioProcessor.Initialize();
            var binPath = AppContext.BaseDirectory;
            if (File.Exists(videoLink))
            {
                AnsiConsole.MarkupLine("[red]Detected Local File[/]");
                var AudioProcessorLocal = new AudioProcessor();
                string audioPath = Path.Combine(binPath, "Extractedaudio.mp3");
                await AudioProcessorLocal.ExtractAudioFromVideoAsync(videoLink, audioPath);
                AnsiConsole.MarkupLine($"[green]Audio extracted successfully! at {audioPath}[/]");
                string outputPath = Path.Combine(binPath, "processedAudioLocal.mp3");
                await AudioProcessorLocal.EnhanceAudioQualityAsync(audioPath, outputPath);
                if (File.Exists(outputPath))
                {
                    string? result = await TranscriptionService.TranscribeAudio(outputPath);
                    if (result != null)
                    {
                        AnsiConsole.WriteLine(result);
                    }
                    else
                    {
                        AnsiConsole.MarkupLine("[red]result was null[/]");
                    }
                    File.Delete(outputPath);
                }
                else
                {
                    Console.WriteLine($"File not found: {outputPath}");
                }
            }
            else if (Uri.TryCreate(videoLink, UriKind.Absolute, out var uriResult) && uriResult.Scheme == Uri.UriSchemeHttps)
            {
                //AnsiConsole.WriteLine(videoLink);
                //furthur for youtube or drive
                var downloader = new AudioDownloader();
                string? mp3Path = await downloader.DownloadAudioAsMp3Async(videoLink);
                if (mp3Path != null) AnsiConsole.MarkupLine($"[green]Audio extracted successfully! at:[/] {mp3Path}");
                if (mp3Path != null)
                {
                    var AudioProcessor = new AudioProcessor();
                    string outputPath = Path.Combine(binPath, "processedAudio.mp3");
                    await AudioProcessor.EnhanceAudioQualityAsync(mp3Path, outputPath);
                    if (File.Exists(outputPath))
                    {
                        //var TranscriptionService = new TranscriptionService();
                        //Console.WriteLine(TranscriptionService);
                        string? result = await TranscriptionService.TranscribeAudio(outputPath);
                        if (result != null)
                        {
                            string transcriptPath = Path.Combine(Directory.GetCurrentDirectory(), $"transcription_{DateTime.Now:yyyyMMdd_HHmmss}.txt");
                            File.WriteAllText(transcriptPath, result);
                            AnsiConsole.MarkupLine($"[green]Transcription saved to:[/] {transcriptPath}");
                        }
                        else
                        {
                            AnsiConsole.MarkupLine("[red]result was null[/]");
                        }
                        File.Delete(outputPath);
                    }
                    else
                    {
                        Console.WriteLine($"File not found: {outputPath}");
                    }
                }
            }
            else
            {
                AnsiConsole.MarkupLine("[red]Enter a valid url without quotations![/]");
            }
        }
    }
}