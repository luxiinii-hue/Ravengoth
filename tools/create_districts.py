"""Create DistrictData ScriptableObject assets for Unity."""
import uuid
import os

SCRIPT_GUID = 'f884954ccce94dd5b20419cd13fc9341'

TILES = {
    'CatacombFloor': '9adb3ed9c8f74ef89243064d5fd99db7',
    'CatacombWall':  '1bc1c79d76024163a10bfa84ca00c5e5',
    'CathedralFloor':'ebd426ff9f5249a1b4216c60a756e139',
    'CathedralWall': '4d0b2493a4844177951c733bbdcc9267',
    'MarketFloor':   '80269feec10c4b8bbbf17d3c8d48aa8e',
    'MarketWall':    'ef5d68f14df34e60aedf73da5df1f2c3',
    'SewerFloor':    '71ec24d002af456788108ca90371595a',
    'SewerWall':     '95ac7ac6d5e04a8c8dca3caed7da7a07',
}

ENEMIES = {
    'VampireStanding': '7638f3075e6745a896512899519b3301',
    'VampireCrawling': '900ebc0c09934750a67986f0d01806ac',
    'VampireGhoul':    '15fd21eff41d458794dfe4623ced5eb2',
    'FatFly':          'e0e041c3b45b462eab0a6a32ee42fa22',
}

def make_enemy_array(enemy_keys):
    entries = []
    for key in enemy_keys:
        entries.append(f'  - {{fileID: 11400000, guid: {ENEMIES[key]}, type: 2}}')
    return '\n'.join(entries)

DISTRICTS = [
    {
        'name': 'Catacombs',
        'asset_name': 'Catacombs',
        'description': 'Ancient burial chambers beneath the city. Tight corridors, many undead.',
        'floor': 'CatacombFloor',
        'wall': 'CatacombWall',
        'ambient': (0.15, 0.08, 0.2, 1),
        'fog': (0.1, 0.05, 0.15, 1),
        'minRooms': 6, 'maxRooms': 10,
        'roomMin': (6, 6), 'roomMax': (12, 12),
        'corridorWidth': 2,
        'enemies': ['VampireCrawling', 'VampireGhoul'],
        'budget': 6,
        'propDensity': 0.04,
    },
    {
        'name': 'Market Ruin',
        'asset_name': 'MarketRuin',
        'description': 'The destroyed market district. Open plazas amidst rubble.',
        'floor': 'MarketFloor',
        'wall': 'MarketWall',
        'ambient': (0.18, 0.14, 0.1, 1),
        'fog': (0.12, 0.08, 0.06, 1),
        'minRooms': 5, 'maxRooms': 8,
        'roomMin': (10, 10), 'roomMax': (20, 20),
        'corridorWidth': 4,
        'enemies': ['VampireStanding', 'VampireCrawling', 'FatFly'],
        'budget': 8,
        'propDensity': 0.03,
    },
    {
        'name': 'Sewers',
        'asset_name': 'Sewers',
        'description': 'Flooded tunnels beneath the streets. Narrow paths, swarm enemies.',
        'floor': 'SewerFloor',
        'wall': 'SewerWall',
        'ambient': (0.08, 0.15, 0.1, 1),
        'fog': (0.05, 0.1, 0.07, 1),
        'minRooms': 8, 'maxRooms': 14,
        'roomMin': (5, 5), 'roomMax': (10, 10),
        'corridorWidth': 2,
        'enemies': ['VampireCrawling', 'FatFly'],
        'budget': 10,
        'propDensity': 0.02,
    },
    {
        'name': 'Cathedral Approach',
        'asset_name': 'CathedralApproach',
        'description': 'The grand avenue leading to the central cathedral. Elite enemies guard the path.',
        'floor': 'CathedralFloor',
        'wall': 'CathedralWall',
        'ambient': (0.12, 0.1, 0.18, 1),
        'fog': (0.08, 0.06, 0.12, 1),
        'minRooms': 4, 'maxRooms': 7,
        'roomMin': (12, 12), 'roomMax': (24, 24),
        'corridorWidth': 3,
        'enemies': ['VampireStanding', 'VampireGhoul', 'FatFly'],
        'budget': 12,
        'propDensity': 0.03,
    },
]

DISTRICT_ASSET = """%YAML 1.1
%TAG !u! tag:unity3d.com,2011:
--- !u!114 &11400000
MonoBehaviour:
  m_ObjectHideFlags: 0
  m_CorrespondingSourceObject: {{fileID: 0}}
  m_PrefabInstance: {{fileID: 0}}
  m_PrefabAsset: {{fileID: 0}}
  m_GameObject: {{fileID: 0}}
  m_Enabled: 1
  m_EditorHideFlags: 0
  m_Script: {{fileID: 11500000, guid: {script_guid}, type: 3}}
  m_Name: {asset_name}
  m_EditorClassIdentifier: Assembly-CSharp::DistrictData
  districtName: {district_name}
  description: {description}
  floorTile: {{fileID: 11400000, guid: {floor_guid}, type: 2}}
  wallTile: {{fileID: 11400000, guid: {wall_guid}, type: 2}}
  decorTile: {{fileID: 0}}
  ambientColor: {{r: {ar}, g: {ag}, b: {ab}, a: {aa}}}
  fogColor: {{r: {fr}, g: {fg}, b: {fb}, a: {fa}}}
  minRooms: {min_rooms}
  maxRooms: {max_rooms}
  roomSizeMin: {{x: {rminx}, y: {rminy}}}
  roomSizeMax: {{x: {rmaxx}, y: {rmaxy}}}
  corridorWidth: {corridor_width}
  districtEnemies:
{enemies}
  baseBudgetPerRoom: {budget}
  propPrefabs: []
  propDensity: {prop_density}
"""

META = """fileFormatVersion: 2
guid: {guid}
NativeFormatImporter:
  externalObjects: {{}}
  mainObjectFileID: 11400000
  userData:
  assetBundleName:
  assetBundleVariant:
"""

DIR_META = """fileFormatVersion: 2
guid: {guid}
folderAsset: yes
DefaultImporter:
  externalObjects: {{}}
  userData:
  assetBundleName:
  assetBundleVariant:
"""

if __name__ == '__main__':
    out_dir = os.path.join(os.path.dirname(__file__), '..',
                           'RavenGoth', 'Assets', 'ScriptableObjects', 'Districts')
    os.makedirs(out_dir, exist_ok=True)

    # Dir meta
    meta = out_dir + '.meta'
    if not os.path.exists(meta):
        with open(meta, 'w', newline='\n') as f:
            f.write(DIR_META.format(guid=uuid.uuid4().hex))

    for d in DISTRICTS:
        a = d['ambient']
        fo = d['fog']
        content = DISTRICT_ASSET.format(
            script_guid=SCRIPT_GUID,
            asset_name=d['asset_name'],
            district_name=d['name'],
            description=d['description'],
            floor_guid=TILES[d['floor']],
            wall_guid=TILES[d['wall']],
            ar=a[0], ag=a[1], ab=a[2], aa=a[3],
            fr=fo[0], fg=fo[1], fb=fo[2], fa=fo[3],
            min_rooms=d['minRooms'], max_rooms=d['maxRooms'],
            rminx=d['roomMin'][0], rminy=d['roomMin'][1],
            rmaxx=d['roomMax'][0], rmaxy=d['roomMax'][1],
            corridor_width=d['corridorWidth'],
            enemies=make_enemy_array(d['enemies']),
            budget=d['budget'],
            prop_density=d['propDensity'],
        )

        path = os.path.join(out_dir, f"{d['asset_name']}.asset")
        with open(path, 'w', newline='\n') as f:
            f.write(content)

        guid = uuid.uuid4().hex
        with open(path + '.meta', 'w', newline='\n') as f:
            f.write(META.format(guid=guid))

        print(f"Created: {d['asset_name']}.asset (guid={guid})")
