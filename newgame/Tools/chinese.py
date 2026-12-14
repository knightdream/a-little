from pathlib import Path
import re
r=Path('newgame/Assets/Resources/CaveStory')
d=Path('CSE2/game_chinese/data')
def read(p,enc):
 b=p.read_bytes();m=len(b)//2;return bytes((x-(b[m] or 7))%256 if i!=m else x for i,x in enumerate(b)).decode(enc,'replace').replace('\r','')
cmd=r'<[A-Z0-9+\-]{3}(?:\d{4}(?::\d{4})*)?'
def parts(s):return [i.strip() for i in re.split(cmd,s) if i.strip()]
def pairs():
 for p in sorted((r/'Maps').glob('*_tsc.bytes'))+[r/(n+'.bytes') for n in ['ArmsItem','Head','StageSelect','Credit']]:
  q=d/'Stage'/(p.stem[:-4]+'.tsc') if p.parent!=r else d/(p.stem+'.tsc')
  yield p,read(p,'ascii'),read(q,'gbk')

# Run from repository root. Preserve Unity's event order, gameplay commands and credit timings.
import json
def commands(s):
    return [op for op in re.findall(cmd,s) if op[1:4] not in ('CLR','TUR','NOD','CAT','SAT')]

def translate(name,k,a,b):
    if not parts(a):
        return a
    if (name,k)==('EggX','0105'):
        b=a.replace('Do you want to save?','要记录吗？').replace('Game saved.','游戏已记录。')
    if (name,k)==('EggX','0106'):
        b=a.replace('Energy restored.','体力已恢复。')
    if (name,k)==('Eggs','0504'):
        b=a.replace('What...?','什么……？').replace('Where am I...?','这里是哪里……？').replace('What did I...?','我刚才……？').replace('Who are you?','你是谁？')
    if (name,k)==('Ballo1','0500'):
        b=b.replace('我将杀了你！<NOD<CLR','我将杀了你！<NOD<CLO')
    if (name,k)==('River','0110'):
        b=a.replace("Something's coming!!","有什么东西过来了！！")
    if (name,k)==('Fall','0120'):
        start='<ANP0230:0020:0002'
        b=b[:b.rindex(start)]+start+'<WAI0010'.join('好－好－抓－紧－了－啊－！！')+b[b.rindex('<NOD'):]
    if (name,k)==('Oside','0401'):
        b=b.replace('深山中，\n战战兢兢','深山中，<WAI0200<CLR战战兢兢')
    if (name,k)==('Blcny2','0199'):
        b=a.replace(parts(a)[0],'感谢测试！接下来的区域还在施工。')
    assert commands(a)==commands(b),(name,k,commands(a),commands(b))
    return b

def credits(e,c):
    # Match cast IDs and preceding captions, keeping original extra acknowledgments.
    result=[]
    captions=[]
    translated=iter(re.findall(r'\[([^\]]*)\](\d{4})',c))
    for text,cast in re.findall(r'\[([^\]]*)\](\d{4})',e):
        if cast=='0000':
            captions.append(text)
            continue
        if cast in ('0123','0124'):
            result.append(text)
            continue
        labels=[]
        for line,number in translated:
            if number!='0000': break
            labels.append(line.rstrip())
        assert number==cast and len(captions)>=len(labels)
        result.extend(labels+['']*(len(captions)-len(labels)))
        result.append(line.rstrip())
        captions=[]
    result.extend(t.rstrip() for t,i in translated)
    assert len(result)==len(re.findall(r"\]\d{4}",e))
    return result

def build():
    entries=[]
    for p,e,c in pairs():
        if p.stem=='Credit':
            lines=credits(e,c)
            continue
        name=p.stem.removesuffix('_tsc')
        table={}
        for number,body in re.findall(r'(?ms)^#(\d{4})(.*?)(?=^#\d{4}|\Z)',c):
            table.setdefault(number,[]).append(body)
        def event(m):
            k=m[1]
            body=table[k].pop(0) if table.get(k) else ""
            return '#'+k+translate(name,k,m[2],body)
        s=re.sub(r'(?ms)^#(\d{4})(.*?)(?=^#\d{4}|\Z)',event,e)
        assert '�' not in s,p
        entries.append(dict(key=str(p.relative_to(r).with_suffix('')),value=s))
    stages=[]
    for row in Path('CSE2/src/StageChinese.inc').read_text().splitlines():
        if row.startswith('{'):
            fields=re.findall(r'"([^"]*)"',row)
            stages.append(dict(key=fields[1],value=bytes.fromhex(fields[-1].replace('\\x','')).decode('gbk')))
    (r/'Chinese.json').write_text(json.dumps(dict(scripts=entries,credits=lines,stages=stages),ensure_ascii=False,indent=1)+'\n')
    print(len(entries),len(lines),len(stages))
if __name__=='__main__': build()
