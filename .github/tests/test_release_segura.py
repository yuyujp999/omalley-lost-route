import importlib.util, pathlib, tempfile, unittest, zipfile, hashlib, sys, os
from unittest.mock import patch
p=pathlib.Path(__file__).with_name('release_segura_candidata.py')
if not p.exists(): p=pathlib.Path(__file__).resolve().parents[1]/'scripts'/'release_segura_candidata.py'
spec=importlib.util.spec_from_file_location('release_candidate',p); m=importlib.util.module_from_spec(spec); spec.loader.exec_module(m)
class Pruebas(unittest.TestCase):
 def setUp(self):
  self.tmp=tempfile.TemporaryDirectory(); self.path=pathlib.Path(self.tmp.name)/'game.zip'; self.notes=pathlib.Path(self.tmp.name)/'notes.txt'; self.notes.write_text('Notas verificables',encoding='utf-8')
  with zipfile.ZipFile(self.path,'w') as z:
   z.writestr('game.exe',b'game'); z.writestr('UnityPlayer.dll',b'dll'); z.writestr('game_Data/globalgamemanagers',b'data')
  self.digest=hashlib.sha256(self.path.read_bytes()).hexdigest(); self.commit='a'*40
 def tearDown(self): self.tmp.cleanup()
 def args(self):return ['script','--zip',str(self.path),'--sha256',self.digest,'--commit',self.commit,'--tag','v1.2.3','--build','6','--notes',str(self.notes),'--publish']
 def test_zip_validado(self): self.assertEqual(m.inspect(self.path,self.digest),self.digest)
 def test_hash_incorrecto(self):
  with self.assertRaises(ValueError):m.inspect(self.path,'0'*64)
 def test_sin_archivos_unity(self):
  with zipfile.ZipFile(self.path,'w') as z:z.writestr('game.exe',b'x')
  with self.assertRaises(ValueError):m.inspect(self.path,hashlib.sha256(self.path.read_bytes()).hexdigest())
 def test_sin_autorizacion(self):
  with patch.object(sys,'argv',self.args()),patch.dict(os.environ,{'RELEASE_AUTHORIZED':'false'},clear=True),self.assertRaisesRegex(ValueError,'autorización'):m.main()
 def test_no_sobrescribe_release_existente(self):
  def api(method,path,token,**kw):
   if path.startswith('/git/ref/'):return {'object':{'type':'commit','sha':self.commit}}
   return {'id':123}
  with patch.object(sys,'argv',self.args()),patch.dict(os.environ,{'RELEASE_AUTHORIZED':'true','GH_TOKEN':'fake'},clear=True),patch.object(m,'verify_unity'),patch.object(m,'api',side_effect=api),patch.object(m,'upload') as upload,self.assertRaisesRegex(ValueError,'ya existe'):
   m.main()
  upload.assert_not_called()
 def test_publicacion_simulada_en_borrador(self):
  calls=[]
  def fake_api(method,path,token,data=None,allow_404=False):
   calls.append((method,path))
   if path.startswith('/git/ref/'): return {'object':{'type':'commit','sha':self.commit}}
   if path.startswith('/releases/tags/'): return None
   if method=='POST': return {'id':99,'html_url':'https://example.test/draft'}
   if method=='PATCH': return {'html_url':'https://example.test/release'}
   raise AssertionError(path)
  def fake_upload(rid,path,token,mime):
   return {'state':'uploaded','size':path.stat().st_size,'digest':'sha256:'+hashlib.sha256(path.read_bytes()).hexdigest()}
  with patch.object(sys,'argv',self.args()),patch.dict(os.environ,{'RELEASE_AUTHORIZED':'true','GH_TOKEN':'fake'},clear=True),patch.object(m,'verify_unity'),patch.object(m,'api',side_effect=fake_api),patch.object(m,'upload',side_effect=fake_upload): m.main()
  self.assertIn(('PATCH','/releases/99'),calls)
 def test_procedencia_revision_incorrecta(self):
  with patch.object(m,'unity_request',return_value={'buildStatus':'success','lastBuiltRevision':'b'*40}),self.assertRaisesRegex(ValueError,'revisión'):m.verify_unity(6,self.commit,self.digest)
if __name__=='__main__':unittest.main(verbosity=2)
