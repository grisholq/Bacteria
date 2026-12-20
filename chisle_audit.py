import os
import re

def walk(dir, exts=('.cs', '.md')):
    files = []
    for root, dirs, filenames in os.walk(dir):
        dirs[:] = [d for d in dirs if d not in ['node_modules', 'dist', 'build', 'Library', 'Logs', 'Temp', 'obj', 'Builds', 'UserSettings', '.git', '.opencode', 'Packages']]
        for f in filenames:
            if f.endswith(exts):
                files.append(os.path.join(root, f))
    return files

files = walk('C:/Game')
print(f'Found {len(files)} files to audit')

findings = []

for file in files:
    try:
        with open(file, 'r', encoding='utf-8') as f:
            content = f.read()
    except:
        continue
    lines = content.split('\n')
    rel = os.path.relpath(file, 'C:/Game')
    
    for i, line in enumerate(lines):
        lineNum = i + 1
        if not line.strip():
            continue
        commentMatch = re.match(r'^\s*//\s*(.+)$', line)
        if commentMatch:
            comment = commentMatch.group(1).strip()
            if re.match(r'^(increment|decrement|set|assign|initialize|create|add|remove|delete|check|validate|calculate|compute|get|return|if|else|for|while|switch|case|break|continue)', comment, re.I):
                findings.append(f'{rel}:{lineNum}  [prose]  Comment restates code: "{comment}" -> delete. (~1 line)')
            if len(comment) > 80 and re.search(r'(basically|actually|really|just|simply|obviously|clearly|note that|please note|it is important to|in order to)', comment, re.I):
                findings.append(f'{rel}:{lineNum}  [prose]  Verbose/filler comment: "{comment[:60]}..." -> tighten. (~1 line)')
        if not commentMatch:
            nums = re.findall(r'\b\d+\.\d+f?\b', line)
            if nums and any(1 < float(n.rstrip('f')) < 1000 for n in nums):
                findings.append(f'{rel}:{lineNum}  [code]  Magic number(s): {", ".join(nums)} -> extract to const. (~1 line)')
    
    if len(lines) > 500:
        findings.append(f'{rel}  [code]  File too long ({len(lines)} lines) -> decompose into focused modules. (~{len(lines) - 300} lines)')
    elif len(lines) > 300:
        findings.append(f'{rel}  [code]  File long ({len(lines)} lines) -> consider splitting. (~{len(lines) - 200} lines)')
    
    methodNames = []
    for line in lines:
        m = re.match(r'^\s*(private|public|internal)\s+\w+\s+(\w+)\s*\(', line)
        if m:
            methodNames.append(m.group(2))
    dupes = [n for n in set(methodNames) if methodNames.count(n) > 1]
    if dupes:
        findings.append(f'{rel}  [code]  Duplicate method names: {", ".join(dupes)} -> consolidate. (~{len(dupes) * 5} lines)')

def extract_lines(f):
    m = re.search(r'~(\d+)', f)
    return int(m.group(1)) if m else 1

findings.sort(key=extract_lines, reverse=True)

print('\n=== CHISLE AUDIT FINDINGS ===\n')
for f in findings[:60]:
    print(f)

codeFindings = sum(1 for f in findings if '[code]' in f)
proseFindings = sum(1 for f in findings if '[prose]' in f)
totalLines = sum(extract_lines(f) for f in findings)

print(f'\n{len(findings)} findings: {codeFindings} code, {proseFindings} prose. Est. removable: ~{totalLines} lines.')
if findings:
    print(f'Biggest win: {findings[0]}')