"""Blender 5.2 background export of Unity's Room 10 gameplay capture."""
from pathlib import Path
import wave

import bpy


out = Path(__file__).resolve().parent.parent / 'Builds'
source = out / 'OceanFrames'
audio = source / 'Ocean.wav'
movie = out / 'Museum-Ocean.mp4'
fps = 24

# The audio is generated from the same frame clock as the gameplay. A previous
# longer capture may leave trailing images in this folder, so never glob them.
with wave.open(str(audio), 'rb') as clip:
    if (clip.getnchannels(), clip.getsampwidth(), clip.getframerate()) != (1, 2, 24000):
        raise ValueError(f'Expected mono 16-bit 24 kHz PCM: {audio}')
    frame_count, remainder = divmod(clip.getnframes(), clip.getframerate() // fps)
    if frame_count == 0 or remainder != 0:
        raise ValueError(f'Audio length does not align with {fps} fps: {audio}')

files = [source / f'Frame-{n:04d}.jpg' for n in range(frame_count)]
for image in files:
    if not image.is_file() or image.stat().st_size == 0:
        raise FileNotFoundError(f'Missing or empty Unity frame: {image}')

scene = bpy.context.scene
scene.frame_start, scene.frame_end = 1, frame_count
render = scene.render
render.fps, render.fps_base = fps, 1.0
render.resolution_percentage = 100
render.resolution_x, render.resolution_y = 1280, 720
scene.view_settings.view_transform = 'Standard'
render.use_sequencer = True
render.use_compositing = False
strips = scene.sequence_editor_create().strips
film = strips.new_image('Whale and sea', str(files[0]), channel=1, frame_start=1)
for image in files[1:]:
    film.elements.append(image.name)
film.frame_final_duration = frame_count
strips.new_sound('Room 10 live foley', str(audio), channel=2, frame_start=1)

render.image_settings.media_type = 'VIDEO'
render.image_settings.file_format = 'FFMPEG'
render.ffmpeg.format = 'MPEG4'
render.ffmpeg.codec = 'H264'
render.ffmpeg.constant_rate_factor = 'HIGH'
render.ffmpeg.ffmpeg_preset = 'GOOD'
render.ffmpeg.audio_codec = 'AAC'
render.ffmpeg.audio_bitrate = 192
render.ffmpeg.audio_mixrate = 48000
render.filepath = str(movie)
scene.frame_set(1)
result = bpy.ops.render.render(animation=True)
if 'FINISHED' not in result or not movie.is_file() or movie.stat().st_size == 0:
    raise RuntimeError(f'Could not export {movie}')
print(f'OCEAN_MP4_OK {frame_count} frames, {frame_count / fps:.2f} s: {movie}')
