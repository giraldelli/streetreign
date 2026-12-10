using UnityEngine;
using StreetsReign.Characters;
using StreetsReign.Combat;
using StreetsReign.Enemies;

namespace StreetsReign.Core
{
    /// <summary>
    /// Aplica na cena Arena_Prototype as escolhas feitas no MainMenu (personagem, modo e quantidade de lutadores).
    /// </summary>
    public class ArenaMatchLoader : MonoBehaviour
    {
        private void Start()
        {
            if (!GameMatchConfig.HasCustomSelection) return;

            GameObject player = GameObject.Find("Player");
            if (player != null && player.TryGetComponent(out CombatantHealth playerHealth))
            {
                CharacterProfile profile = GameMatchConfig.GetProfile(GameMatchConfig.SelectedCharacter);
                playerHealth.Configure(profile.displayName, profile.baseHp, 100f, 0);

                if (player.TryGetComponent(out FighterController fc))
                {
                    fc.ApplyProfileModifiers(profile.moveSpeedMultiplier, profile.damageMultiplier);
                }

                // Troca o modelo visual caso existam variantes pré-carregadas em Player
                Transform visualsRoot = player.transform.Find("VisualVariants");
                if (visualsRoot != null)
                {
                    string targetName = $"Visual_{profile.id}";
                    bool found = false;
                    foreach (Transform child in visualsRoot)
                    {
                        bool match = child.name == targetName;
                        child.gameObject.SetActive(match);
                        if (match) found = true;
                    }

                    Transform defaultVisual = player.transform.Find("Visual");
                    if (defaultVisual != null) defaultVisual.gameObject.SetActive(!found);
                    if (fc != null) fc.RefreshVisualReferences();
                }
            }

            if (GameMatchConfig.SelectedMode == GameModeType.SinglePlayerStory) return;

            int teamSize = Mathf.Clamp(GameMatchConfig.TeamSize, 1, 4);
            bool isFreeForAll = GameMatchConfig.SelectedMode == GameModeType.MultiplayerFreeForAll;

            // Ajusta aliados extras para 2x2 / 3x3 / 4x4 no modo Teamfight
            if (!isFreeForAll && teamSize > 1)
            {
                GameObject basePartner = GameObject.Find("JohnJacksonDuran");
                if (basePartner != null)
                {
                    for (int i = 2; i < teamSize; i++)
                    {
                        Vector3 offset = new Vector3(1.5f * i, 0f, -1.6f);
                        GameObject clone = Instantiate(basePartner, player.transform.position + offset, basePartner.transform.rotation);
                        clone.name = $"Ally_{i}";
                    }
                }
            }
            else if (isFreeForAll)
            {
                GameObject basePartner = GameObject.Find("JohnJacksonDuran");
                if (basePartner != null && basePartner.TryGetComponent(out CombatantHealth partnerHealth))
                {
                    partnerHealth.Configure("John Jackson Duran", partnerHealth.MaxHealth, partnerHealth.MaxEnergy, 2);
                }
            }

            // Ajusta inimigos conforme tamanho escolhido (1x1..4x4)
            EnemyAIController[] existingEnemies = FindObjectsByType<EnemyAIController>(FindObjectsSortMode.None);
            if (existingEnemies.Length > 0)
            {
                int nextTeamId = 1;
                for (int i = 0; i < existingEnemies.Length; i++)
                {
                    if (i >= teamSize && !isFreeForAll)
                    {
                        existingEnemies[i].gameObject.SetActive(false);
                        continue;
                    }

                    if (isFreeForAll && existingEnemies[i].TryGetComponent(out CombatantHealth eh))
                    {
                        eh.Configure(eh.DisplayName, eh.MaxHealth, eh.MaxEnergy, ++nextTeamId);
                    }
                }

                for (int i = existingEnemies.Length; i < teamSize; i++)
                {
                    Vector3 spawnPos = new Vector3(-3f + i * 2f, 0f, 4.5f);
                    GameObject extra = Instantiate(existingEnemies[0].gameObject, spawnPos, existingEnemies[0].transform.rotation);
                    extra.name = $"Enemy_{i + 1}";
                    if (isFreeForAll && extra.TryGetComponent(out CombatantHealth eh))
                    {
                        eh.Configure($"Fighter {i + 1}", eh.MaxHealth, eh.MaxEnergy, ++nextTeamId);
                    }
                }
            }
        }
    }
}
