using System;
using UnityEngine;

namespace StreetsReign.Core
{
    public enum PlayableCharacterId
    {
        Memphis,
        JohnJacksonDuran,
        CharleneCampos,
        JordyJackson,
        DayaneCristiny,
        MarlonGrayson,
        JackelineJoara,
        BaronDort,
        AnastasiaSvetlana
    }

    public enum GameModeType
    {
        SinglePlayerStory,
        MultiplayerTeamfight,
        MultiplayerFreeForAll
    }

    [Serializable]
    public class CharacterProfile
    {
        public PlayableCharacterId id;
        public string displayName;
        public string heightLabel;
        public float targetHeight;
        public string fightingStyle;
        [TextArea(4, 10)]
        public string biography;
        public float baseHp = 120f;
        public float moveSpeedMultiplier = 1f;
        public float damageMultiplier = 1f;
        public string modelFolder;
        public string materialPath;
    }

    /// <summary>
    /// Armazena as escolhas do Menu Principal entre cenas e o catálogo completo de personagens jogáveis.
    /// </summary>
    public static class GameMatchConfig
    {
        public static PlayableCharacterId SelectedCharacter { get; set; } = PlayableCharacterId.Memphis;
        public static GameModeType SelectedMode { get; set; } = GameModeType.SinglePlayerStory;
        public static int TeamSize { get; set; } = 1;
        public static bool HasCustomSelection { get; set; } = false;

        public static readonly CharacterProfile[] Profiles =
        {
            new CharacterProfile
            {
                id = PlayableCharacterId.Memphis,
                displayName = "Memphis",
                heightLabel = "1,85 m",
                targetHeight = 1.85f,
                fightingStyle = "Street Brawler / Kickboxing",
                baseHp = 120f,
                moveSpeedMultiplier = 1.0f,
                damageMultiplier = 1.0f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/Memphiscouro2",
                materialPath = "Assets/_Project/Art/Materials/Memphiscouro2_Mat.mat",
                biography = "Ex-lutador de rua criado nos becos da Zona Sul. Após a prisão do antigo chefão da cidade, Memphis decidiu enfrentar as gangues locais para proteger seu bairro e conquistar respeito no soco."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.JohnJacksonDuran,
                displayName = "John Jackson Duran",
                heightLabel = "1,95 m",
                targetHeight = 1.95f,
                fightingStyle = "Powerhouse / Heavy Grappling",
                baseHp = 140f,
                moveSpeedMultiplier = 0.96f,
                damageMultiplier = 1.12f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/JohnJacksonDuran",
                materialPath = "Assets/_Project/Art/Materials/JohnJacksonDuran_Mat.mat",
                biography = "Conhecido nas batalhas de rap e nos ringues clandestinos. Com força bruta e presença imponente, John Jackson Duran entrou na disputa pelo controle das ruas ao lado de seu parceiro Memphis."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.CharleneCampos,
                displayName = "Charlene Campos",
                heightLabel = "1,68 m",
                targetHeight = 1.68f,
                fightingStyle = "Acrobatic Kick Combo",
                baseHp = 110f,
                moveSpeedMultiplier = 1.10f,
                damageMultiplier = 0.98f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/CharleneCampos",
                materialPath = "Assets/_Project/Art/Materials/CharleneCampos_Mat.mat",
                biography = "Por trás do visual hippie e tranquilo, Charlene esconde reflexos rápidos e chutes precisos. Ela luta para impedir que os cartéis transformem a cidade em terra sem lei."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.JordyJackson,
                displayName = "Jordy Jackson",
                heightLabel = "2,05 m",
                targetHeight = 2.05f,
                fightingStyle = "Streetball Striker / Long Reach",
                baseHp = 115f,
                moveSpeedMultiplier = 1.12f,
                damageMultiplier = 1.02f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/JordyJackson",
                materialPath = "Assets/_Project/Art/Materials/JordyJackson_Mat.mat",
                biography = "Astro das quadras de rua que trocou as enterradas pelos combates noturnos após sua quadra ser tomada por uma gangue. Usa sua envergadura absurda e agilidade para dominar à distância."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.DayaneCristiny,
                displayName = "Dayane Cristiny",
                heightLabel = "1,65 m",
                targetHeight = 1.65f,
                fightingStyle = "Glam Brawler / Heavy Impact",
                baseHp = 135f,
                moveSpeedMultiplier = 0.95f,
                damageMultiplier = 1.10f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/DayaneCristiny",
                materialPath = "Assets/_Project/Art/Materials/DayaneCristiny_Mat.mat",
                biography = "Rainha das festas do centro que nunca recusa uma confusão. Apesar do visual glamouroso e brilhante, seus golpes carregam um peso surpreendente capaz de derrubar qualquer oponente."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.MarlonGrayson,
                displayName = "Marlon Grayson",
                heightLabel = "1,95 m",
                targetHeight = 1.95f,
                fightingStyle = "Rival Street Brawler / Heavy Uppercut",
                baseHp = 138f,
                moveSpeedMultiplier = 1.0f,
                damageMultiplier = 1.14f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/MarlonGrayson",
                materialPath = "Assets/_Project/Art/Materials/MarlonGrayson_Mat.mat",
                biography = "Irmão mais forte e eterno rival de Memphis. Enquanto Memphis luta para proteger o bairro, Marlon acredita que apenas o mais forte merece assumir o trono deixado pelo antigo chefão."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.JackelineJoara,
                displayName = "Jackeline Joara",
                heightLabel = "1,80 m",
                targetHeight = 1.80f,
                fightingStyle = "Rapid Precision / Counter Fighter",
                baseHp = 108f,
                moveSpeedMultiplier = 1.14f,
                damageMultiplier = 0.96f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/JackelineJoara",
                materialPath = "Assets/_Project/Art/Materials/JackelineJoara_Mat.mat",
                biography = "Moradora respeitada do quarteirão que cansou de ver sua rua destruída por brigas de gangues. Rápida e implacável, ela entrou na arena para botar ordem na vizinhança."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.BaronDort,
                displayName = "Baron Dort",
                heightLabel = "2,10 m",
                targetHeight = 2.10f,
                fightingStyle = "Colossus Grappler / Mechanic Slam",
                baseHp = 165f,
                moveSpeedMultiplier = 0.86f,
                damageMultiplier = 1.25f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/BaronDort",
                materialPath = "Assets/_Project/Art/Materials/BaronDort_Mat.mat",
                biography = "Mecânico gigante da oficina portuária conhecido pela força descomunal. Depois que tentaram cobrar proteção de sua garagem, Baron decidiu esmagar os líderes rivais com as próprias mãos."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.AnastasiaSvetlana,
                displayName = "Anastasia Svetlana",
                heightLabel = "1,96 m",
                targetHeight = 1.96f,
                fightingStyle = "Sambo & High Kick Specialist",
                baseHp = 122f,
                moveSpeedMultiplier = 1.08f,
                damageMultiplier = 1.08f,
                modelFolder = "Assets/_Project/Art/Models/Personagens/AnastasiaSvetlana",
                materialPath = "Assets/_Project/Art/Materials/AnastasiaSvetlana_Mat.mat",
                biography = "Ex-competidora russa de combate corpo a corpo que chegou à cidade em busca de adversários à altura. Combina altura imponente, chutes devastadores e frieza em arena."
            }
        };

        public static CharacterProfile GetProfile(PlayableCharacterId id)
        {
            foreach (CharacterProfile profile in Profiles)
            {
                if (profile.id == id) return profile;
            }
            return Profiles[0];
        }
    }
}
