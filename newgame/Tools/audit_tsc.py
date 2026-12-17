"""Count native commands, Unity dispatch cases and uses in imported English TSC."""
from collections import Counter
from pathlib import Path
import re
import json

root = Path(__file__).resolve().parents[2]
assets = root / 'newgame/Assets'
resources = assets / 'Resources/CaveStory'
native = (root / 'CSE2/src/TextScr.cpp').read_text()
unity = (assets / 'Scripts/CaveStory/Gameplay/StageScript.cs').read_text()
commands = {''.join(t) for t in re.findall(r"IS_COMMAND\('(.)','(.)','(.)'\)", native)}
handlers = set(re.findall(r'case "(.{3})":', unity))
uses = Counter()
files = sorted((resources / 'Maps').glob('*_tsc.bytes')) + [resources/'Head.bytes', resources/'ArmsItem.bytes']
for file in files:
    raw = file.read_bytes()
    mid = len(raw)//2
    key = raw[mid] or 7
    text = bytes((x-key)%256 if i != mid else x for i,x in enumerate(raw)).decode('ascii','replace')
    uses.update(re.findall(r'<([A-Z0-9+\-]{3})', text))
localized = Counter()
for entry in json.loads((resources/'Chinese.json').read_text())['scripts']:
    localized.update(re.findall(r'<([A-Z0-9+\-]{3})', entry['value']))
out = root/'Doc/验证报告/第十阶段第四批'
out.mkdir(parents=True,exist_ok=True)
with (out/'TSC指令.tsv').open('w') as report:
    print('指令','CSE2定义','英文出现次数','中文出现次数','Unity处理情况',sep='\t',file=report)
    for cmd in sorted(commands | handlers | set(uses) | set(localized)):
        status = '已有分支，语义待逐项核对'
        if cmd not in handlers:
            status = '缺失'
        elif cmd in ('FAI','FAO','FLA'):
            status = '已接入逐帧转场与闪光'
        elif cmd == 'MNA':
            status = '已接入地名及持续时间'
        elif cmd in 'ECJ INP MP+ MPJ SK- SNP UNJ KEY PRI'.split():
            status = '已接入专项检查'
        elif cmd in 'SSS SPS CSS CPS CMU RMU SOU FMU'.split():
            status = '已接入音频混音器'
        elif cmd in 'XX1 CRE SIL CIL'.split():
            status = '已接入岛屿与片尾演出'
        elif cmd == 'FRE':
            status = '部分实现'
        print(cmd,'是' if cmd in commands else '否', uses[cmd],localized[cmd],status,sep='\t',file=report)
missing = commands - handlers
unknown = (set(uses) | set(localized)) - handlers
print(f"native={len(commands)} covered={len(commands & handlers)} extra={sorted(handlers-commands)} missing={sorted(missing)} unknown={sorted(unknown)}")
if missing or unknown:
    raise SystemExit(1)
