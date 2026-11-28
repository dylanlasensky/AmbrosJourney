"""Restore the complete video-production folder from its checked archive parts."""
from pathlib import Path
import hashlib,json,tempfile,zipfile
root=Path(__file__).resolve().parent
archive=root/'Archive'
m=json.loads((archive/'manifest.json').read_text())
with tempfile.TemporaryFile() as stream:
 digest=hashlib.sha256()
 for item in m['parts']:
  data=(archive/item['file']).read_bytes()
  if len(data)!=item['bytes'] or hashlib.sha256(data).hexdigest()!=item['sha256']:
   raise ValueError('Archive part failed verification: '+item['file'])
  stream.write(data);digest.update(data)
 if digest.hexdigest()!=m['archive_sha256']:raise ValueError('Archive checksum mismatch')
 stream.seek(0)
 with zipfile.ZipFile(stream) as z:
  for entry in z.infolist():
   if not (root/entry.filename).resolve().is_relative_to(root.resolve()):raise ValueError('Unsafe archive path')
  z.extractall(root)
print('Restored the complete demo, including both full-length videos, into',root)
