using YoutubeDLSharp;
using YoutubeDLSharp.Options;

namespace Video_Transcriber
{
    public class AudioDownloader
    {
        private readonly YoutubeDL _youtubeDL;
        public AudioDownloader()
        {
            _youtubeDL = new();
            var binPath = AppContext.BaseDirectory;
            var pathToYtdlp = Path.Combine(binPath, "yt-dlp.exe");
            if (!File.Exists(pathToYtdlp))
            {
                Utils.DownloadYtDlp().GetAwaiter().GetResult();
            }
            _youtubeDL.YoutubeDLPath = pathToYtdlp;
            _youtubeDL.FFmpegPath = Path.Combine(binPath, "ffmpeg", "ffmpeg.exe");
        }

        public async Task<string?> DownloadAudioAsMp3Async(string url)
        {
            string domain = new Uri(url).Host.ToLower();
            if (!(domain.Contains("youtube.com") || domain.Contains("youtu.be") || domain.Contains("drive.google.com")))
            {
                throw new NotSupportedException("Only Youtube or Google Drive Public Media");
            }
            var options = new OptionSet
            {
                Format = "bestaudio/best",
                ExtractAudio = true,
                Output = $"Audio_{DateTime.Now:yyyyMMdd_HHmmss}.%(ext)s"
            };
            var result = await _youtubeDL.RunAudioDownload(
                url: url,
                format: AudioConversionFormat.Mp3,
                ct: default,
                progress: null,
                output: null,
                overrideOptions: options
            );
            if (result.Success)
            {
                //Console.WriteLine("download success");
                return result.Data;
            }
            else
            {
                Console.WriteLine("download failed");
                Console.WriteLine(result.ErrorOutput);
                return null;
            }
        }
    }
}