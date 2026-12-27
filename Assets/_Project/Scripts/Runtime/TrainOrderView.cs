using Game.Collections;
using Game.Simulation;
using TMPro;
using UnityEngine;

namespace Game.Runtime
{
    public sealed class TrainOrderView : MonoBehaviour
    {
        [SerializeField] private WagonRowView[] rows;
        [SerializeField] private TMP_Text total;
        [SerializeField] private TMP_Text noWagons;

        public void Show(TrainFollowView train)
        {
            noWagons.enabled = train.WagonCount == 0;
            total.enabled = train.WagonCount > rows.Length;
            total.SetText("{0} WAGONS", train.WagonCount);

            DLNode<WagonState> node = train.FirstWagon;
            foreach (WagonRowView row in rows)
            {
                if (node == null)
                {
                    row.Hide();
                    continue;
                }
                row.Show(train.DefinitionOf(node.Value).Kind, node.Value.Weight);
                node = node.Next;
            }
        }
    }
}
