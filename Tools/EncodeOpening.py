"""Run with Blender in background mode after capturing Unity with -museumFilm."""
from pathlib import Path
import bpy

out = Path(__file__).resolve().parent.parent / 'Builds'
source = out / 'FirstShiftFrames'
files = [source / f'Frame-{n:04d}.jpg' for n in range(960)]
assert all(f.is_file() for f in files) and (source / 'Opening.wav').is_file()
scene = bpy.context.scene
scene.frame_start, scene.frame_end = 1, len(files)
scene.render.fps = 24
scene.render.fps_base = 1.0
scene.render.resolution_percentage = 100
scene.render.resolution_x, scene.render.resolution_y = 1280, 720
scene.view_settings.view_transform = 'Standard'
scene.render.use_sequencer = True
scene.render.use_compositing = False
editor = scene.sequence_editor_create()
strips = editor.strips
film = strips.new_image('Museum opening', str(files[0]), channel=1, frame_start=1)
for path in files[1:]:
    film.elements.append(path.name)
film.frame_final_duration = len(files)
strips.new_sound('The first shift', str(source / 'Opening.wav'), channel=2, frame_start=1)
render = scene.render
render.image_settings.media_type = 'VIDEO'
render.image_settings.file_format = 'FFMPEG'
render.ffmpeg.format = 'MPEG4'
render.ffmpeg.codec = 'H264'
render.ffmpeg.constant_rate_factor = 'HIGH'
render.ffmpeg.ffmpeg_preset = 'GOOD'
render.ffmpeg.audio_codec = 'AAC'
render.ffmpeg.audio_bitrate = 192
render.ffmpeg.audio_mixrate = 48000
render.filepath = str(out / 'Museum-FirstShift.mp4')
scene.frame_set(1)
bpy.ops.render.render(animation=True)
print("OPENING_MP4_OK")
