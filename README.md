
# Video Transcriber

A .NET Console Application that can generate Video Transcriptions be it your local videos, YouTube or Google Drive Videos.

## Tech Stack

Video Transcriber CLI Tool uses:
* Spectre Console: UI for the Console App
* FFmpeg: To extract and process the Audio
* YouTubeDLSharp: To extract Audio from YouTube and Drive
* Google Gemini: To generate Transcription in the Audio Native Language and English.

## Features
* Supports all the popular Codecs and Container Formats
* Multi Language Transcriptions, Video Transcriber CLI tool prioritises the Native Language of the Audio and also provides its English translation.
* The extracted Audio is processed in different stages like Noise reduction, Normalisation, and Compression.
