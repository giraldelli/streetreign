using System;
using UnityEngine;

namespace StreetsReign.Core
{
    public enum PlayableCharacterId
    {
        Memphis,
        JohnJacksonDuran,
        CharleneCampos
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
        public string fightingStyle;
        [TextArea(4, 10)]
        public string biography;
        public float baseHp = 120f;
    }

    /// <summary>
    /// Armazena as escolhas do Menu Principal entre cenas (Single/Multiplayer, Modo, Time e Personagem).
    /// </summary>
    public static class GameMatchConfig
    {
        public static PlayableCharacterId SelectedCharacter { get; set; } = PlayableCharacterId.Memphis;
        public static GameModeType SelectedMode { get; set; } = GameModeType.SinglePlayerStory;
        public static int TeamSize { get; set; } = 1; // 1 = 1x1, 2 = 2x2, 3 = 3x3, 4 = 4x4
        public static bool HasCustomSelection { get; set; } = false;

        public static readonly CharacterProfile[] Profiles =
        {
            new CharacterProfile
            {
                id = PlayableCharacterId.Memphis,
                displayName = "Memphis",
                heightLabel = "1,85 m",
                fightingStyle = "Street Brawler / Kickboxing",
                baseHp = 120f,
                biography = "Ex-lutador de rua criado nos becos da Zona Sul. Após a prisão do antigo chefão da cidade, Memphis decidiu enfrentar as gangues locais para proteger seu bairro e conquistar respeito no soco."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.JohnJacksonDuran,
                displayName = "John Jackson Duran",
                heightLabel = "1,95 m",
                fightingStyle = "Powerhouse / Heavy Grappling",
                baseHp = 140f,
                biography = "Conhecido nas batalhas de rap e nos ringues clandestinos. Com força bruta e presença imponente, John Jackson Duran entrou na disputa pelo controle das ruas ao lado de seu parceiro Memphis."
            },
            new CharacterProfile
            {
                id = PlayableCharacterId.CharleneCampos,
                displayName = "Charlene Campos",
                heightLabel = "1,68 m",
                fightingStyle = "Acrobatic Martial Arts",
                baseHp = 110f,
                biography = "Por trás do visual hippie e tranquilo, Charlene esconde reflexos rápidos e chutes precisos. Ela luta para impedir que os cartéis transformem a cidade em terra sem lei."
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
