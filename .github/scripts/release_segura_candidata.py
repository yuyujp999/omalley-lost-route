"""Candidato aislado: valida un ZIP Unity y, solo con autorización, publica su original.
No se ha integrado en el workflow. La simulación nunca accede a Unity ni publica.
"""
import argparse, hashlib, http.client, json, os, pathlib, re, sys, tempfile, urllib.error, urllib.parse, urllib.request, zipfile
ROOT=next((p for p in pathlib.Path(__file__).resolve().parents if (p/'.github'/'scripts'/'unity_api.py').is_file()),None)
if ROOT is None: raise RuntimeError('No se encontr? el repositorio Unity')
sys.path.insert(0,str(ROOT/'.github'/'scripts'))
from unity_api import PATH, request as unity_request, download_artifact
TAG=re.compile(r'^v(0|[1-9]\d*)\.(0|[1-9]\d*)\.(0|[1-9]\d*)(?:-beta\.(0|[1-9]\d*))?$')
SHA=re.compile(r'^[0-9a-f]{40}$'); DIGEST=re.compile(r'^[0-9a-f]{64}$')
API='https://api.github.com/repos/yuyujp999/omalley-lost-route'

def inspect(path,expected):
 if not DIGEST.fullmatch(expected): raise ValueError('SHA-256 inválido')
 with path.open('rb') as f: actual=hashlib.file_digest(f,'sha256').hexdigest()
 if actual!=expected: raise ValueError('SHA-256 no coincide')
 with zipfile.ZipFile(path) as z:
  names=z.namelist()
  if len(names)!=len(set(names)): raise ValueError('Entradas duplicadas')
  if any(n.startswith(('/', '\\')) or '..' in n.replace('\\','/').split('/') for n in names): raise ValueError('Ruta insegura')
  if not any(n.lower().endswith('.exe') and '/' not in n for n in names) or 'UnityPlayer.dll' not in names or not any(n.endswith('_Data/globalgamemanagers') for n in names): raise ValueError('Archivos Unity requeridos ausentes')
  if z.testzip() is not None: raise ValueError('CRC inválido')
 return actual

def api(method,path,token,data=None,allow_404=False):
 headers={'Authorization':'Bearer '+token,'User-Agent':'OMalley-release','Accept':'application/vnd.github+json','Content-Type':'application/json'}
 q=urllib.request.Request(API+path,data=json.dumps(data).encode() if data is not None else None,method=method,headers=headers)
 try:
  with urllib.request.urlopen(q,timeout=90) as f:return json.load(f)
 except urllib.error.HTTPError as e:
  if allow_404 and e.code==404:return None
  raise RuntimeError(f'GitHub HTTP {e.code}') from None

def verify_unity(build,commit,expected):
 info=unity_request(PATH+f'/builds/{build}')
 if str(info.get('buildStatus','')).lower() not in ('success','succeeded') or str(info.get('lastBuiltRevision','')).lower()!=commit: raise ValueError('Unity: compilación o revisión no verificable')
 tests=(info.get('testResults') or {}).get('unit_test_editmode') or {}
 if type(tests.get('passed')) is not int or tests['passed']<1 or tests.get('failed')!=0: raise ValueError('Unity: EditMode no acreditado')
 play=(info.get('testResults') or {}).get('unit_test_playmode') or {}
 if play.get('failed') not in (None,0): raise ValueError('Unity: PlayMode falló')
 href=((info.get('links') or {}).get('download_primary') or {}).get('href')
 if not href: raise ValueError('Unity: artefacto no disponible')
 if hashlib.sha256(download_artifact(href)).hexdigest()!=expected: raise ValueError('El ZIP no coincide con el original de Unity')

def upload(release_id,path,token,mime):
 endpoint='/repos/yuyujp999/omalley-lost-route/releases/'+str(release_id)+'/assets?'+urllib.parse.urlencode({'name':path.name})
 conn=http.client.HTTPSConnection('uploads.github.com',timeout=300); conn.putrequest('POST',endpoint)
 for key,val in {'Authorization':'Bearer '+token,'User-Agent':'OMalley-release','Accept':'application/vnd.github+json','Content-Type':mime,'Content-Length':str(path.stat().st_size)}.items(): conn.putheader(key,val)
 conn.endheaders()
 with path.open('rb') as f:
  while chunk:=f.read(1024*1024):conn.send(chunk)
 response=conn.getresponse(); raw=response.read(); conn.close()
 if response.status!=201:raise RuntimeError(f'Fallo de carga: HTTP {response.status}; se conserva el borrador')
 return json.loads(raw)

def main():
 p=argparse.ArgumentParser(); p.add_argument('--zip',required=True,type=pathlib.Path); p.add_argument('--sha256',required=True); p.add_argument('--commit',required=True); p.add_argument('--tag',required=True); p.add_argument('--build',required=True,type=int); p.add_argument('--notes',required=True,type=pathlib.Path); p.add_argument('--publish',action='store_true'); a=p.parse_args()
 if not TAG.fullmatch(a.tag) or not SHA.fullmatch(a.commit) or a.build<1: raise ValueError('Tag, commit o build inválido')
 digest=inspect(a.zip,a.sha256); notes=a.notes.read_text(encoding='utf-8-sig').strip()
 if not notes: raise ValueError('Notas vacías')
 if not a.publish: print('SIMULACIÓN: ZIP y parámetros válidos; procedencia Unity y publicación no comprobadas'); return
 if os.environ.get('RELEASE_AUTHORIZED')!='true': raise ValueError('Falta autorización explícita RELEASE_AUTHORIZED=true')
 token=os.environ.get('GH_TOKEN');
 if not token: raise ValueError('Falta GH_TOKEN')
 ref=api('GET','/git/ref/tags/'+a.tag,token)
 if ref['object']['type']!='commit' or ref['object']['sha']!=a.commit: raise ValueError('El tag remoto no apunta al commit verificado')
 if api('GET','/releases/tags/'+a.tag,token,allow_404=True) is not None: raise ValueError('La Release ya existe; no se sobrescribe')
 verify_unity(a.build,a.commit,digest)
 draft=api('POST','/releases',token,{'tag_name':a.tag,'name':"O'Malley Lost Route "+a.tag,'body':notes,'draft':True,'prerelease':'-beta.' in a.tag})
 print('Borrador creado:',draft['html_url'],flush=True)
 asset=upload(draft['id'],a.zip,token,'application/zip')
 if asset['state']!='uploaded' or asset['size']!=a.zip.stat().st_size or asset.get('digest')!='sha256:'+digest: raise ValueError('GitHub no confirmó la integridad del archivo; borrador conservado')
 with tempfile.TemporaryDirectory() as temp:
  checksum=pathlib.Path(temp)/(a.zip.name+'.sha256'); checksum.write_text(digest+'  '+a.zip.name+'\n',encoding='ascii')
  checksum_hash=hashlib.sha256(checksum.read_bytes()).hexdigest(); uploaded=upload(draft['id'],checksum,token,'text/plain')
  if uploaded['state']!='uploaded' or uploaded.get('digest')!='sha256:'+checksum_hash: raise ValueError('GitHub no confirm? el checksum; borrador conservado')
 ref=api('GET','/git/ref/tags/'+a.tag,token)
 if ref['object']['type']!='commit' or ref['object']['sha']!=a.commit: raise ValueError('El tag cambi?; borrador conservado')
 published=api('PATCH','/releases/'+str(draft['id']),token,{'draft':False}); print('Publicado:',published['html_url'])
if __name__=='__main__':
 try:main()
 except (ValueError,RuntimeError,OSError,zipfile.BadZipFile) as e: print('Error:',e,file=sys.stderr); sys.exit(1)
