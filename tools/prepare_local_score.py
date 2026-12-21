"""Optional rebuild of the seven bundled tracks from source WAV files. Run with Python 3 and ffmpeg before opening Unity."""
import argparse
from pathlib import Path
import re
import subprocess

CUES = {
    'Cover': ['01_Intro.wav', 0, 73.999979],
    'Valley': ['03_Hoa.wav', 0, 255.500896],
    'Reef': ['07_Underwater.wav', 0, 341.999979],
    'Tree': ['09_Rescue.wav', 0, 183.179083],
    'End': ['14_Lullaby.wav', 0, 120.0],
    'Stamp': ['12_Remember.wav', 23.65, 0.58],
    'Win': ['03_Hoa.wav', 50.11, 3.8],
}

def main():
    parser=argparse.ArgumentParser()
    parser.add_argument("folder", type=Path, help="Local Hoa WAV soundtrack directory")
    args=parser.parse_args()
    out=Path(__file__).resolve().parents[1]/"Game/Assets/Resources/Sound"
    out.mkdir(parents=True,exist_ok=True)
    for cue,(file,at,duration) in CUES.items():
        source=args.folder/file
        if not source.is_file():
            raise FileNotFoundError(source)
        command=["ffmpeg","-nostdin","-y","-ss",str(at),"-i",str(source)]
        if duration<10:
            command+=["-t",str(duration)]
        check=subprocess.run(command+["-af","volumedetect","-f","null","-"],capture_output=True,check=True)
        peak=float(re.search(rb"max_volume: ([-0-9.]+) dB",check.stderr).group(1))
        fade=min(.95,duration*.53)
        attack=.006 if duration<10 else .18
        effect=f"volume={min(35,-1-peak)}dB,afade=t=in:d={attack},afade=t=out:st={duration-fade}:d={fade}"
        subprocess.run(command+["-v","error","-af",effect,"-ar","44100","-c:a","libvorbis","-q:a","5",str(out/(cue+".ogg"))],check=True)

if __name__=="__main__":
    main()
