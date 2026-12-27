"""Compare PC Unity bundles with AssetRipper output and the imported lesson data.

Run with Python 3.10 and UnityPy 1.25.4. No files are written. By default this
reads ~/Desktop/VRKanojo-VisionPro. Pass another project root as argument 1.
"""
from pathlib import Path
from collections import Counter
import re
import struct
import sys
import zlib
import UnityPy

ROOT = Path(sys.argv[1]) if len(sys.argv) > 1 else Path.home() / 'Desktop/VRKanojo-VisionPro'
BUNDLES = ROOT / 'game/abdata'
ASSETS = ROOT / 'UnityProject/Assets/Bundles'
RAW = ROOT / 'extracted-abdata/ExportedProject/Assets'
FEMALE = Path('assetbundle/prefabs/chara/female')
HEAD = 'cf_base/p_cf_head_bone.prefab'
BODY = 'cf_base/p_cf_body_00.prefab'
TOP = 'cf_top_00/p_cf_body_top_05_00.prefab'
BOTTOM = 'cf_bot_00/p_cf_body_bot_05_00.prefab'
SOCKS = 'cf_socks_00/low/p_cf_socks_00_00.prefab'
LESSON = {
    TOP: ['O_body_a', 'cf_o_top_pajama_d_00', 'cf_o_top_pajama_d_00_U',
          'cf_o_top_pajama_d_botan', 'cf_o_top_pajama_d_eri', 'cf_o_top_pajama_d_eri1'],
    BOTTOM: ['cf_o_bot_pajama_d_01'],
    SOCKS: ['cf_O_socks03'],
}

def component(c):
    return c[1] if isinstance(c, tuple) else c.component

def lookup_go(text):
    return int(re.search(r'm_GameObject: {fileID: (\d+)', text)[1])

def nums(text):
    return [int(n) for n in re.findall(r'fileID: (\d+)', text)]

class Export:
    def __init__(self, path):
        blocks = [(int(t), int(i), s) for t, i, s in re.findall(
            r'^--- !u!(\d+) &(\d+)\n(.*?)(?=^--- |\Z)', path.read_text(), re.M | re.S)]
        gos = {i: re.search('m_Name: (.+)', s)[1] for t, i, s in blocks if t == 1}
        self.byid = {0: [None]}
        self.data, self.parents, self.skin, self.queues = {}, {}, {}, {}
        self.dynamic = {}
        components = {i: gos[lookup_go(s)] for t, i, s in blocks if t == 114 and lookup_go(s) in gos}
        for t, i, s in blocks:
            if t not in (4, 137, 114) or lookup_go(s) not in gos:
                continue
            name = gos[lookup_go(s)]
            if t == 4:
                self.byid.setdefault(i, []).append(name)
                self.data[name] = s
                self.parents[name] = int(re.search(r'm_Father: {fileID: (\d+)', s)[1])
            if t == 137:
                self.skin[name] = s
            if t == 114 and 'm_queues: ' in s:
                self.queues[name] = int.from_bytes(bytes.fromhex(re.search(r'm_queues: (\w+)', s)[1]), 'little')
            if t == 114 and 'm_Root: ' in s and 'm_Colliders:' in s:
                root_id = int(re.search(r'm_Root: {fileID: (\d+)', s)[1])
                ids = nums(re.search(r'm_Colliders:((?:\n  - .*)*)', s)[1])
                self.dynamic[root_id] = [components[i] for i in ids]
        self.duplicates = {i: names for i, names in self.byid.items() if len(names) > 1}

    def bones(self, name):
        ids = nums(self.skin[name].split('m_Bones:')[1].split('m_BlendShapeWeights')[0])
        return [self.byid[i] for i in ids]

    def bone_paths(self):
        def path(n):
            p, = self.byid[self.parents[n]]
            if not p:
                return ''
            return (path(p) + '/' + n).lstrip('/')
        return {zlib.crc32(path(n).encode()): n for n in self.parents}

class PC:
    def __init__(self, bundle, rel):
        self.skin, self.ts, self.render = {}, {}, {}
        self.names = {0: None}
        def walk(ref):
            t = ref.read()
            go = t.m_GameObject.read()
            name = go.m_Name
            self.names[ref.path_id] = name
            self.ts[name] = t
            for c in go.m_Component:
                comp = component(c)
                if comp.type.name == 'SkinnedMeshRenderer':
                    self.skin[name] = comp.read()
                    self.render[name] = self.skin[name]
                if comp.type.name == 'MeshRenderer':
                    self.render[name] = comp.read()
            for child in t.m_Children:
                walk(child)
        root = bundle.container[str(Path('assets') / FEMALE / rel).lower()].read()
        walk(component(root.m_Component[0]))
        assert len(self.names) == len(self.ts) + 1, 'Non-unique node name'
    def bones(self, n):
        return [self.names[t.path_id] for t in self.skin[n].m_Bones]

def verify(rel, bundle, body_nodes):
    pc = PC(bundle, rel)
    out = Export(ASSETS / FEMALE / rel)
    print('\n' + rel)
    raw_path = RAW / FEMALE / rel
    if raw_path.exists():
        print('Raw AssetRipper duplicate transform IDs', Export(raw_path).duplicates)
    print('Imported duplicate transform IDs', out.duplicates)
    print('PC counts', len(pc.ts), 'transforms', len(pc.skin), 'skinned renderers')
    assert pc.ts.keys() == out.data.keys()
    assert pc.skin.keys() == out.skin.keys()
    parents, tr_errors, bad_bones = [], [], []
    for n, t in pc.ts.items():
        p = pc.names[t.m_Father.path_id]
        if [p] != out.byid[out.parents[n]]:
            parents.append((n, p, out.byid[out.parents[n]]))
        for attr, keys in [('m_LocalPosition','xyz'), ('m_LocalRotation','xyzw'), ('m_LocalScale','xyz')]:
            val = getattr(t, attr)
            txt = re.search(attr+r': {([^}]+)}', out.data[n])[1]
            for k in keys:
                if abs(getattr(val, k) - float(re.search(k+': ([^,]+)', txt)[1])) > 1e-5:
                    tr_errors.append((n, attr, k))
    print('Transform value discrepancies at tolerance 1e-5', tr_errors)
    print('Ambiguous or incorrect parents (child, PC, import)', parents)
    total, matched = 0, 0
    for n, smr in pc.skin.items():
        bones, imported = pc.bones(n), out.bones(n)
        assert len(bones) == len(imported)
        total += len(bones)
        for i, (expected, observed) in enumerate(zip(bones, imported)):
            if [expected] != observed:
                bad_bones.append((n, i, expected, observed))
        root_id = int(re.search(r'm_RootBone: {fileID: (\d+)', out.skin[n])[1])
        assert out.byid[root_id] == [pc.names[smr.m_RootBone.path_id]]
        if n in ('P_face', 'p_eyes', 'P_ponite_07', 'P_ponite_010'):
            print('PC', n, list(zip(bones, [p.path_id for p in smr.m_Bones])))
        if n in LESSON.get(rel, []):
            mesh = smr.m_Mesh.read()
            path = ASSETS / 'Mesh' / (mesh.m_Name + '.asset')
            data = bytes.fromhex(re.search(r'm_BoneNameHashes: *([a-f0-9]*)', path.read_text())[1])
            hashes = list(struct.unpack('<%dI' % (len(data)//4), data))
            assert hashes == list(mesh.m_BoneNameHashes), (n, 'mesh hash mismatch')
            assert bones == [body_nodes[i] for i in hashes], (n, 'body rebind mismatch')
            matched += len(bones)
            print('  PC -> imported body path hashes', mesh.m_Name, len(bones), 'matched')
    print('Imported prefab bone IDs', total, 'entries,', len(bad_bones), 'ambiguous or incorrect')
    for label, count in Counter(str(row[1:]) for row in bad_bones).items():
        print('  (slot, PC, import)', label, 'x', count)
    if rel == HEAD:
        queues, dynamics = {}, {}
        components = {o.path_id: o for o in bundle.objects if o.type.name == 'MonoBehaviour'}
        for obj in components.values():
            mb = obj.read()
            if not mb.m_GameObject.path_id or not mb.m_Script.path_id:
                continue
            name = mb.m_GameObject.read().m_Name
            if name not in pc.ts:
                continue
            script = mb.m_Script.read().m_ClassName
            if script == 'SetRenderQueue':
                queues[name] = obj.read_typetree()['m_queues'][0]
            if script == 'DynamicBone_VRKanojo':
                tree = obj.read_typetree()
                assert tree['m_Enabled']
                root = pc.names[tree['m_Root']['m_PathID']]
                dynamics[root] = [components[c['m_PathID']].read().m_GameObject.read().m_Name
                                  for c in tree['m_Colliders']]
        print('PC per-renderer render queues', queues)
        assert queues == out.queues
        print('PC DynamicBone_VRKanojo', len(dynamics), 'enabled, colliders',
              Counter(tuple(names) for names in dynamics.values()))
        assert {out.byid[i][0]: names for i, names in out.dynamic.items()} == dynamics
        print('PC parent of A00_J_ponite_I_02', pc.names[pc.ts['A00_J_ponite_I_02'].m_Father.path_id])
        for n in ['P_eye_hi_L', 'P_eye_hi_R', 'p_eyesshadow', 'p_eyes', 'P_mae_L_00',
                  'P_mae_L_00_u', 'P_ponite_07', 'P_usirogami_A', 'P_usirogami_B', 'P_usirogami_B_u']:
            print('PC renderer', n, 'enabled', pc.render[n].m_Enabled, 'material IDs',
                  [p.path_id for p in pc.render[n].m_Materials])
    return matched

def verify_materials():
    print('\nPC material data, before runtime renderer overrides')
    mats = UnityPy.load(str(BUNDLES / 'mat/chara_00.unity3d'))
    for ob in mats.objects:
        if ob.type.name != 'Material':
            continue
        m = ob.read()
        if not m.m_Name.startswith(('sakura_m_hair', 'sakura_m_face_eye', 'sakura_m_face_matuge')):
            continue
        sh = m.m_Shader.read()
        fields = {getattr(k, 'name', k): round(v, 4) for k, v in m.m_SavedProperties.m_Floats}
        print(m.m_Name, ob.path_id, sh.m_Name, m.m_ShaderKeywords, m.m_CustomRenderQueue,
              {k: fields.get(k) for k in ('_Cutoff', '_Mode', '_ZWrite', '_SrcBlend', '_DstBlend')})

def verify_sources():
    body_nodes = Export(ASSETS / FEMALE / BODY).bone_paths()
    total = 0
    for rel in [HEAD, BODY, TOP, BOTTOM, SOCKS]:
        bundle = UnityPy.load(str(BUNDLES / 'chara' / (rel.split('/')[0] + '.unity3d')))
        total += verify(rel, bundle, body_nodes)
    verify_materials()
    assert total == 832
    print('\nMatched all', total, 'lesson outfit bindings across 8 meshes.')


def verify_scene(scene):
    # Compare the saved scene, after all repairs, with the original Unity 5
    # bundles. Do not rely on the source prefab having correct references.
    generated = Export(scene)
    counts = [0, 0]
    for rel in [HEAD, TOP, BOTTOM, SOCKS]:
        bundle = UnityPy.load(str(BUNDLES / 'chara' / (rel.split('/')[0] + '.unity3d')))
        pc = PC(bundle, rel)
        if rel == HEAD:
            for name, t in pc.ts.items():
                parent = generated.byid[generated.parents[name]]
                # CharReference resolves HeadParent at runtime in the PC game.
                expected = pc.names[t.m_Father.path_id] if t.m_Father.path_id else 'cf_J_Head_s'
                assert parent == [expected], (name, parent, expected)
                for attr, axes in [('m_LocalPosition', 'xyz'), ('m_LocalRotation', 'xyzw'), ('m_LocalScale', 'xyz')]:
                    val = getattr(t, attr)
                    saved = re.search(attr + r': {([^}]+)}', generated.data[name])[1]
                    for axis in axes:
                        actual = float(re.search(axis + ': ([^,]+)', saved)[1])
                        assert abs(getattr(val, axis) - actual) <= 1e-5, (name, attr, axis, actual)
            print('PC head tree matches', len(pc.ts), 'local transforms and parents, including cf_J_Head_s.')
        for name in (pc.skin if rel == HEAD else LESSON[rel]):
            part = 'cf_O_body_pajama_d' if name == 'O_body_a' else name
            expected = pc.bones(name)
            actual = generated.bones(part)
            assert [[n] for n in expected] == actual, (part, expected, actual)
            counts[0 if rel == HEAD else 1] += len(actual)
    print('PC head, hair and outfit bone references matched in', scene.name, counts)
    assert counts == [221, 832]

if __name__ == '__main__':
    verify_sources()
    verify_scene(ASSETS.parent / 'Scene/VisionLesson.unity')
