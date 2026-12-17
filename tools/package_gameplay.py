"""Encode actual 24 fps Unity frames with the game's own offline mixer capture."""
import argparse
import math
import re
import subprocess
import shutil
from pathlib import Path
from array import array

root=Path(__file__).resolve().parents[1]
arg=argparse.ArgumentParser()
arg.add_argument('folder',type=Path)
arg.add_argument('--ffmpeg',default=shutil.which('ffmpeg'))
arg.add_argument('--version',help='Override build version, for example 0.5.7')
args=arg.parse_args()
ffmpeg=args.ffmpeg or next((root/'local/phase2deps/imageio_ffmpeg/binaries').glob('ffmpeg*.exe'))
run=args.folder.resolve(strict=True)
log=(run/'Player.log').read_text(encoding='utf8',errors='replace')
audio=re.search(r'FEEL AUDIO capture=True rate=(\d+) channels=(\d+)',log)
if not audio or 'FEEL REEL complete' not in log:
    raise SystemExit('Incomplete run or mixer capture unavailable')
rate,channels=map(int,audio.groups())
if channels!=2:
    raise SystemExit(f'Assess audio configuration ({channels} channels) before encoding')
count=len(list(run.glob('*.jpg')))
for i in range(count):
    if (run/f'{i:04d}.jpg').stat().st_size<2048:raise ValueError(i)
sound=run/'SkyPark.f32'
duration=count/24
pcm=sound.stat().st_size/(rate*channels*4)
if abs(duration-pcm)>.12: raise ValueError(f'AV time mismatch {duration}s and {pcm}s')
with sound.open('rb') as source:
    power=0
    peak=0
    for i in range(int(pcm)):
        data=array('f')
        data.fromfile(source,rate*channels)
        sq=sum(v*v for v in data)/len(data)
        if not math.isfinite(sq) or sq<1e-10: raise ValueError(f'Silent mixer at {i}s')
        power+=sq
        peak=max(peak,max(data),-min(data))
print('source',count,'frames',duration,'seconds, audio',pcm,'seconds',rate,'Hz, peak',peak,'RMS',math.sqrt(power/int(pcm)))
target=run.parent/('StarRush_v0.4.6_Gameplay.mp4' if run.name=='classFilm' else f'StarRush_v0.4_{run.name}.mp4' if run.name in ('showcase','continuous') else 'StarRush_v0.3_SkyPark.mp4')
if args.version:
    if not re.fullmatch(r'\d+\.\d+\.\d+',args.version): raise ValueError('version')
    target=run.parent/f"StarRush_v{args.version}_{'TDM' if run.name=='matchFilm' else 'Gameplay'}.mp4"
subprocess.run([str(ffmpeg),'-hide_banner','-loglevel','error','-n','-framerate','24','-i',str(run/'%04d.jpg'),
    '-f','f32le','-ar',str(rate),'-ac',str(channels),'-i',str(sound),
    '-vcodec','libx264','-threads','4','-crf','17','-preset','veryfast','-pix_fmt','yuv420p',
    '-acodec','aac','-b:a','192k','-af','alimiter=limit=0.96:level=0','-movflags','+faststart',str(target)],check=True)
subprocess.run([str(ffmpeg),'-loglevel','error','-xerror','-i',str(target),'-map','0:v','-map','0:a','-f','null','-'],check=True)
print('Decoded video + audio',target, target.stat().st_size)
