using Xabe.FFmpeg;
using Xabe.FFmpeg.Downloader;

namespace Video_Transcriber
{
    public class AudioProcessor
    {
        public static async void Initialize()
        {
            var binPath = AppContext.BaseDirectory;
            var ffmpeg = Path.Combine(binPath, "ffmpeg");
            Directory.CreateDirectory(ffmpeg);
            await FFmpegDownloader.GetLatestVersion(FFmpegVersion.Official, ffmpeg);
            FFmpeg.SetExecutablesPath("ffmpeg");
        }
        public async Task NormalizeAudioAsync(string inputPath, string outputPath)
        {
            await FFmpeg.Conversions.New().AddParameter($"-i \"{inputPath}\" -af loudnorm  -acodec mp3 \"{outputPath}\"", ParameterPosition.PreInput).Start();
        }
        public async Task ExtractAudioFromVideoAsync(string videoPath, string audioPath)
        {
            await FFmpeg.Conversions.New().AddParameter($"-i \"{videoPath}\" -vn -acodec mp3 \"{audioPath}\"", ParameterPosition.PreInput).Start();
        }
        public async Task<List<string>> SplitAudioIntoChunksAsync(string audioPath, int chunkDuration = 30)
        {
            var mediaInfo = await FFmpeg.GetMediaInfo(audioPath);
            double totalSeconds = mediaInfo.Duration.TotalSeconds;
            int chunkCount = (int)Math.Ceiling(totalSeconds / chunkDuration);
            List<string> chunkPaths = [];
            for (int i = 0; i < chunkCount; i++)
            {
                double start = i * chunkDuration;
                double remaining = totalSeconds - start;
                double duration = Math.Min(chunkDuration, remaining);
                if (duration < 0.1) continue;
                string chunkPath = Path.Combine("Assets", $"chunk_{i + 1}.wav");
                await FFmpeg.Conversions.New().AddParameter($"-ss {start} -t {chunkDuration} -i \"{audioPath}\" -acodec copy \"{chunkPath}\"", ParameterPosition.PreInput).Start();
                chunkPaths.Add(chunkPath);
            }
            return chunkPaths;
        }
        public async Task ReduceNoiseAsync(string inputPath, string outputPath, double noiseReduction = 0.21)
        {
            await FFmpeg.Conversions.New().AddParameter($"-i \"{inputPath}\" -af \"afftdn=nr={noiseReduction}:nf=-25\" \"{outputPath}\"", ParameterPosition.PreInput).Start();
        }

        public async Task CompressAudioAsync(string inputPath, string outputPath, int bitrate = 64)
        {
            await FFmpeg.Conversions.New().AddParameter($"-i \"{inputPath}\" -b:a {bitrate}k -ar 16000 -ac 1 \"{outputPath}\"", ParameterPosition.PreInput).Start();
        }
        public async Task EnhanceAudioQualityAsync(string inputPath, string outputPath)
        {
            var binPath = AppContext.BaseDirectory;
            string tempPath1 = Path.Combine(binPath, "temp_noise_reduced.mp3");
            string tempPath2 = Path.Combine(binPath, "temp_audio_normalized.mp3");
            await ReduceNoiseAsync(inputPath, tempPath1);
            await NormalizeAudioAsync(tempPath1, tempPath2);
            await CompressAudioAsync(tempPath1, outputPath);
            if (File.Exists(tempPath1)) File.Delete(tempPath1);
            if (File.Exists(tempPath2)) File.Delete(tempPath2);
        }
    }
}