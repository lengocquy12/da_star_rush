"""Check all indexed LFS pointers against their actual files without editing Git data."""
from pathlib import Path
import hashlib
import subprocess

ROOT = Path(__file__).resolve().parents[1]


def git(*args, data=None):
    return subprocess.run(['git', *args], cwd=ROOT, input=data, stdout=subprocess.PIPE, check=True).stdout


def check():
    names = git('ls-files', '-z')
    attrs = git('check-attr', '--cached', '-z', '--stdin', 'filter', data=names).split(b'\0')
    paths = [p for p, attr, val in zip(attrs[::3], attrs[1::3], attrs[2::3]) if val == b'lfs']
    if not paths:
        raise ValueError('LFS rules missing')
    batch = git('cat-file', '--batch', data=b''.join(b':'+p+b'\n' for p in paths))
    offset = 0
    unique = set()
    for name in paths:
        path = ROOT / name.decode()
        hdr = batch.index(b'\n', offset)
        size = int(batch[offset:hdr].rsplit(b' ', 1)[1])
        ptr = batch[hdr+1:hdr+size+1]
        offset = hdr+size+2
        with path.open('rb') as stream:
            digest = hashlib.file_digest(stream, 'sha256').hexdigest()
        expected = f'version https://git-lfs.github.com/spec/v1\noid sha256:{digest}\nsize {path.stat().st_size}\n'
        if ptr != expected.encode():
            raise ValueError(f'{path} differs from index or LFS content is missing')
        unique.add(digest)
    for probe in ('sample.PSD', 'sample.FBX', 'sample.BLEND', 'sample.wav', 'sample.png', 'sample.mp4'):
        if b'filter: lfs' not in git('check-attr','filter','--',probe):
            raise ValueError(probe)
    print(f'OK | LFS {len(paths)} paths, {len(unique)} unique objects, SHA-256 and size verified')


if __name__ == '__main__':
    check()
