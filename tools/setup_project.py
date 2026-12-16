"""Read-only preflight for the checked-in Unity project. Run before opening it."""
from pathlib import Path
import json
import re

ROOT = Path(__file__).resolve().parents[1]
PROJECT = ROOT / 'UnityProject'
ASSETS = PROJECT / 'Assets'
GAME = ASSETS / '_Project'


def validate():
    settings = PROJECT / 'ProjectSettings'
    version = (settings / 'ProjectVersion.txt').read_text().splitlines()[0].split()[-1]
    manifest = json.loads((PROJECT / 'Packages/manifest.json').read_text())['dependencies']
    lock = json.loads((PROJECT / 'Packages/packages-lock.json').read_text())['dependencies']
    for name in ('cinemachine', 'inputsystem', 'ugui', 'render-pipelines.universal'):
        key = 'com.unity.' + name
        if manifest[key] != lock[key]['version']:
            raise ValueError(f'Package lock differs: {key}')
    build = (settings / 'EditorBuildSettings.asset').read_text(encoding='utf8')
    scenes = re.findall(r'enabled: 1\s+path: (.+?)\s+guid: ([0-9a-f]{32})', build)
    expected = ['Assets/_Project/Scenes/' + name + '.unity' for name in ('Boot', 'MainLobby', 'GameplayTest')]
    if [p for p, guid in scenes] != expected:
        raise ValueError('Unexpected build scene order')
    for p, guid in scenes:
        if not (PROJECT / p).is_file() or 'guid: '+guid not in (PROJECT / (p+'.meta')).read_text():
            raise ValueError(f'Missing scene or GUID mismatch: {p}')
    for name, scale, msaa in [('Low', .88, 1), ('Medium', 1, 2), ('High', 1, 4)]:
        profile = (GAME / f'Settings/Rush{name}.asset').read_text()
        if float(re.search(r'm_RenderScale: (\S+)', profile)[1]) != scale or f'm_MSAA: {msaa}' not in profile:
            raise ValueError(f'Unexpected URP settings: {name}')
    print('OK | Unity', version, '| locked packages, three build scenes and URP profiles')


if __name__ == '__main__':
    validate()
