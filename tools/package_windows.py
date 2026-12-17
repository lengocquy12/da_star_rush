"""Package and verify the local Win64 release. Exclude Unity debug symbols."""
import hashlib
from pathlib import Path
from zipfile import ZipFile, ZIP_DEFLATED

import sys

builds = Path(__file__).resolve().parents[1] / 'Builds/Windows'
folder = (builds / (sys.argv[1] if len(sys.argv)>1 else 'StarRush_v0.4.6')).resolve()
if folder.parent != builds.resolve() or not folder.name.startswith(('StarRush_v', 'StarRush_Polish_v')):
    raise ValueError('Specify the name of a Windows release directory')
target = folder.parent / (folder.name + '.zip')
assert (folder / 'StarRush.exe').exists()
files = sorted(p for p in folder.rglob('*') if p.is_file() and 'DoNotShip' not in str(p))
if not target.exists():
    with ZipFile(target, 'x', compression=ZIP_DEFLATED, compresslevel=5) as archive:
        for f in files:
            archive.write(f, f.relative_to(folder).as_posix())
with ZipFile(target) as archive:
    assert set(archive.namelist()) == {p.relative_to(folder).as_posix() for p in files}
    for f in files:
        name = f.relative_to(folder).as_posix()
        if archive.read(name) != f.read_bytes():
            raise ValueError('Archive differs at ' + name)
print('Verified', len(files), 'files,', sum(f.stat().st_size for f in files), 'bytes')
print('ZIP', target.stat().st_size, 'bytes, SHA256', hashlib.sha256(target.read_bytes()).hexdigest())
