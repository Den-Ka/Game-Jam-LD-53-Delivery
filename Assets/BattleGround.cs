using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BattleGround : MonoBehaviour
{
    public Squad enemy;
    public Squad player;
    public SquadPresets EnemyPresets;
    public SquadPresets PlayerPresets;

    public void StartBattle(Squad enemy, Squad player)
    {
        StartCoroutine(Battle(enemy, player));
    }

    IEnumerator Battle(Squad enemy, Squad player)
    {
        GameManager.Instance.BlockControl(this);
        GameManager.Instance.EnemySquadUI.SetSquad(enemy);
        int maxUnits = Mathf.Max(enemy.Size, player.Size);
        float scaleModifier = EnemyPresets.GetPresetByCount(maxUnits).Scale;

        StartCoroutine(enemy.SetPositions(EnemyPresets));
        StartCoroutine(player.SetPositions(PlayerPresets));
        yield return new WaitForSeconds(Squad.MoveToSpotsTime);

        bool battleEnd = false;

        while(!battleEnd)
        {
            StartCoroutine(player.AttackSquad(enemy));
            yield return new WaitForSeconds(Squad.AttackSquadTime);
            StartCoroutine(enemy.AttackSquad(player));
            yield return new WaitForSeconds(Squad.AttackSquadTime);

            if (enemy.Size == 0)
            {
                enemy.Destroyed();
                battleEnd = true;
            }
            if(player.Size == 0)
            {
                battleEnd = true;
                string textRu = "Ваша борьба была необыкновенно мужественной, однако недостаточно сильной, чтобы одолеть противника.\nЭто конец...";
                string textEn = "Your fight was incredibly brave, but not strong enough to defeat the enemy.\nIt's over...";
                GameManager.Instance.GameOver(textEn, textRu);
            }
        }
        GameManager.Instance.ReleaseControl(this);
        player.SetDefaultPositions();
        Destroy(gameObject);
    }
}
